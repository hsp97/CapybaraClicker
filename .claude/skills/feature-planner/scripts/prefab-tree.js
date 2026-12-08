// 프리팹(.prefab)이나 씬(.unity) YAML을 읽어 오브젝트 계층, 꺼진 오브젝트, 붙은 컴포넌트를 출력한다.
// 사용: node .claude/skills/feature-planner/scripts/prefab-tree.js <파일 경로>
// 표기: [OFF]는 꺼진 오브젝트, (a: 0.5)는 Image 투명도, <중첩 프리팹>은 다른 프리팹 인스턴스다.
const fs = require('fs');

const text = fs.readFileSync(process.argv[2], 'utf8');
const parts = text.split(/^--- !u!(\d+) &(-?\d+)( stripped)?.*$/m);

// 문서 조각을 fileID별로 모은다
const objs = {};
for (let i = 1; i < parts.length; i += 4) {
  objs[parts[i + 1]] = { cls: parts[i], stripped: !!parts[i + 2], body: parts[i + 3] };
}

const match = (body, re) => {
  const m = body.match(re);
  return m ? m[1] : null;
};

// 게임오브젝트, 트랜스폼, 중첩 프리팹을 나눈다
const gameObjects = {};
const transforms = {};
const prefabInstances = {};
for (const [fid, o] of Object.entries(objs)) {
  if (o.cls === '1' && !o.stripped) {
    gameObjects[fid] = {
      name: match(o.body, /m_Name: (.*)/),
      active: match(o.body, /m_IsActive: (\d)/),
      comps: [...o.body.matchAll(/component: \{fileID: (-?\d+)\}/g)].map(m => m[1]),
    };
  } else if ((o.cls === '4' || o.cls === '224') && !o.stripped) {
    const childPart = (o.body.split('m_Children:')[1] || '').split('m_Father')[0];
    transforms[fid] = {
      go: match(o.body, /m_GameObject: \{fileID: (-?\d+)\}/),
      father: match(o.body, /m_Father: \{fileID: (-?\d+)\}/),
      children: [...childPart.matchAll(/- \{fileID: (-?\d+)\}/g)].map(m => m[1]),
    };
  } else if (o.cls === '1001') {
    const nameOverride = o.body.match(/propertyPath: m_Name\s+value: (.*)/);
    prefabInstances[fid] = {
      parent: match(o.body, /m_TransformParent: \{fileID: (-?\d+)\}/),
      source: match(o.body, /m_SourcePrefab: \{fileID: \d+, guid: (\w+)/),
      name: nameOverride ? nameOverride[1] : null,
    };
  }
}

// 컴포넌트 이름을 짧게 만든다
const builtin = { '95': 'Animator', '111': 'Animation', '198': 'ParticleSystem', '199': 'ParticleSystemRenderer', '225': 'CanvasGroup', '223': 'Canvas', '212': 'SpriteRenderer', '61': 'BoxCollider2D', '82': 'AudioSource' };
function componentName(cid) {
  const o = objs[cid];
  if (!o) return '?';
  if (o.cls !== '114') return builtin[o.cls] || 'class' + o.cls;
  const id = match(o.body, /m_EditorClassIdentifier: (.+)/);
  let name = id && id.trim() ? id.split('::').pop().split('.').pop() : 'Script(guid ' + match(o.body, /m_Script: \{fileID: \d+, guid: (\w+)/) + ')';
  if (name === 'Image') {
    const alpha = match(o.body, /m_Color: \{r: [\d.]+, g: [\d.]+, b: [\d.]+, a: ([\d.]+)\}/);
    if (alpha && alpha !== '1') name += `(a: ${alpha})`;
  }
  if (match(o.body, /m_Enabled: (\d)/) === '0') name += '(disabled)';
  return name;
}

// 부모 트랜스폼별 중첩 프리팹을 모은다
const nestedByParent = {};
for (const [fid, p] of Object.entries(prefabInstances)) {
  (nestedByParent[p.parent] = nestedByParent[p.parent] || []).push(p);
}

function walk(tid, depth) {
  const t = transforms[tid];
  if (!t) return;
  const go = gameObjects[t.go];
  if (go) {
    const comps = go.comps.filter(c => objs[c] && !['4', '224', '222'].includes(objs[c].cls)).map(componentName);
    console.log('  '.repeat(depth) + go.name + (go.active === '1' ? '' : ' [OFF]') + (comps.length ? '  ' + comps.join(', ') : ''));
  }
  for (const child of t.children) walk(child, depth + 1);
  for (const p of nestedByParent[tid] || []) {
    console.log('  '.repeat(depth + 1) + (p.name || '(이름 없음)') + `  <중첩 프리팹 guid ${p.source}>`);
  }
}

// 부모가 없는 트랜스폼부터 내려간다
for (const [tid, t] of Object.entries(transforms)) {
  if (!t.father || t.father === '0') walk(tid, 0);
}
