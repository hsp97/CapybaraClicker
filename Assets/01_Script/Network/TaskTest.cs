using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class TaskTest : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("1. 주문 받기");
        // MakeCoffee();
        StartCoroutine(MakeCoffee_Coroutine());

        // 코루틴은 유니티에서 지원하는 비동기 함수 실행 방식
        // 1. 여러 프레임에 걸쳐서 뭔가 연출할때 
        // 2. 시간이 오래 걸리는 작업이 끝날 때까지 게임을 멈추지 않기위해
        //     - 시간 복잡도가 높은 연산(반복문이 많다)
        //     - 씬 전환같은 리소스 로딩 
        //     - IO 작업 (파일 입출력)
        //     - 네트워크 통신 (인증, 데이터, 로직 등등)

        // 그러나 코루틴의 한계
        // 1. 함수의 결과값을 반환 받을 수 없다.(대안으로 콜백을 사용)
        // 2. 콜백 지옥이 생긴다 -> 실행이 복잡해진다
        // 3. 코루틴은 MonoBehaviour 상속받는 클래스 내부에서만 사용 가능하다.
        Debug.Log("3. 다음 손님 받기");
    }

    private void MakeCoffee()
    {
        long sum = 0;
        for (long i = 0; i < 1000000000; i++)
        {
            sum += i;
        }

        Debug.Log("2. 커피가 완성되었습니다.");

    }

    private IEnumerator MakeCoffee_Coroutine()
    {
        long sum = 0;
        for (long i = 0; i < 1000000000; i++)
        {
            sum += i;
            yield return null;
        }
        Debug.Log("2. 커피가 완성되었습니다.");
        yield return new WaitForSeconds(2f);
    }

    public Transform Cube;

    private void Update()
    {
        Cube.Rotate(new Vector3(0, 0, 90f * Time.deltaTime));

        if (Pointer.current.press.wasPressedThisFrame)
        {
            MakeCoffee();
        }
    }
}
