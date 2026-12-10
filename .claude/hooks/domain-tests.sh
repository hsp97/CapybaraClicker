#!/usr/bin/env bash
# Stop 훅: 커밋하지 않은 4.Domain, 5.Repository 변경이 있으면 컴파일하고 EditMode 테스트를 돌린다.
# 컴파일 오류나 실패한 테스트가 있으면 종료 코드 2로 끝내 Claude가 멈추지 않고 결과를 알리게 한다.

FOOTER="테스트를 고치지 말고 어떤 테스트가 왜 실패했는지 알린다."
COMPILE_FOOTER="컴파일 오류는 테스트 실패가 아니다. 테스트는 실행되지 않았다. 어느 파일 몇 번째 줄이 왜 오류인지 알리고, 테스트를 고치지 않는다."

# 훅 입력(JSON)을 읽는다.
input=$(cat)

# 이미 Stop 훅 때문에 이어서 응답하는 중이면 같은 실패로 계속 막히지 않게 바로 끝낸다.
if printf '%s' "$input" | grep -Eq '"stop_hook_active"[[:space:]]*:[[:space:]]*true'; then
    exit 0
fi

# 프로젝트 루트로 옮긴다.
cd "${CLAUDE_PROJECT_DIR:-$(dirname "$0")/../..}" || exit 0

# 커밋하지 않은 변경(스테이징·수정·새 파일) 중 Assets/01_Script 아래 4.Domain, 5.Repository 파일이 없으면 끝낸다.
if ! git status --porcelain --untracked-files=all -- Assets/01_Script \
    | grep -Eq '/(4\.Domain|5\.Repository)/'; then
    exit 0
fi

# Unity 명령을 실행한다. Editor가 도메인 리로드 중이면 연결이 잠깐 끊기므로 몇 번 다시 시도한다.
run_unity() {
    local out code i
    for i in 1 2 3 4 5 6; do
        out=$(unity "$@" 2>&1)
        code=$?
        # 연결 끊김만 다시 시도한다. 테스트 실패(400 Command Execution Failed)는 그대로 돌려준다.
        if ! printf '%s' "$out" | grep -Eq '연결할 수 없습니다|PIPELINE_UNREACHABLE|ECONNREFUSED|HTTP 400: Bad Request'; then
            printf '%s' "$out"
            return $code
        fi
        sleep 5
    done
    printf '%s' "$out"
    return 1
}

# 스크립트를 다시 컴파일하고 오류 줄을 모은다.
compile_out=$(run_unity recompile --timeout 300)
compile_code=$?
compile_errors=$(printf '%s\n' "$compile_out" | awk -F'\t' 'NR > 1 && tolower($1) == "error"')

if [ -n "$compile_errors" ] || [ $compile_code -ne 0 ]; then
    # Console에 남은 컴파일 오류(파일, 줄, 이유)를 모은다. 이미 고친 오래된 오류가 섞일 수 있다.
    console_errors=$(unity command console get --level error 2>&1 \
        | grep -o 'Assets[^"]*error CS[0-9]*:[^"]*' \
        | tr -s '\134' '/' \
        | awk '!seen[$0]++' \
        | tail -10)
    {
        echo "4.Domain, 5.Repository 변경 후 컴파일에 실패했습니다."
        if [ -n "$compile_errors" ]; then
            printf '%s\n' "$compile_errors"
        else
            printf '%s\n' "$compile_out"
        fi
        if [ -n "$console_errors" ]; then
            echo "Console의 컴파일 오류(오래된 기록이 섞일 수 있음):"
            printf '%s\n' "$console_errors"
        fi
        echo "$COMPILE_FOOTER"
    } >&2
    exit 2
fi

# 결과 JSON에서 통과(Passed)·건너뜀(Skipped)이 아닌 테스트의 이름과 메시지를 뽑는다.
extract_failures() {
    awk '
        function value(line) {
            sub(/^[^:]*:[[:space:]]*/, "", line)
            sub(/,[[:space:]]*$/, "", line)
            gsub(/^"|"$/, "", line)
            return line
        }
        /"fullName"[[:space:]]*:/ { name = value($0) }
        /"status"[[:space:]]*:/   { status = value($0) }
        /"message"[[:space:]]*:/  {
            message = value($0)
            # JSON 글자 속 \r, \n 이스케이프를 공백으로 바꾼다.
            gsub(/\\[rn]/, " ", message)
            gsub(/[[:space:]]+/, " ", message)
            if (name != "" && status != "Passed" && status != "Skipped") {
                printf "- %s [%s]: %s\n", name, status, message
            }
        }
    '
}

# 비동기 테스트가 진행 상황과 결과를 쓰는 Unity 파일. 실패가 있어도 이름과 메시지가 모두 담긴다.
status_file="Temp/pipeline_test_status.json"
marker=$(mktemp)

# EditMode 테스트를 비동기로 시작한다.
start_out=$(run_unity command test run --mode editor --async-tests true --result-only)
start_code=$?

# 이번 실행이 쓴 결과 파일이 completed가 될 때까지 최대 300초 기다린다.
completed=false
if [ $start_code -eq 0 ]; then
    for i in $(seq 1 300); do
        if [ "$status_file" -nt "$marker" ] && grep -q '"status": "completed"' "$status_file" 2>/dev/null; then
            completed=true
            break
        fi
        sleep 1
    done
fi
rm -f "$marker"

# 결과를 받지 못했으면 원래 출력을 그대로 알린다.
if [ "$completed" != true ]; then
    {
        echo "4.Domain 변경 후 EditMode 테스트를 돌리지 못했습니다 (종료 코드 $start_code)."
        printf '%s\n' "$start_out"
        echo "$FOOTER"
    } >&2
    exit 2
fi

# 결과 파일에서 실패한 테스트를 뽑는다.
failures=$(extract_failures < "$status_file")

# 실패한 테스트가 있으면 이름과 메시지를 적고 막는다.
if [ -n "$failures" ]; then
    {
        echo "4.Domain 변경 후 EditMode 테스트가 실패했습니다."
        printf '%s\n' "$failures"
        echo "$FOOTER"
    } >&2
    exit 2
fi

exit 0
