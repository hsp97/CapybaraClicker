using System;

// 서버가 {"count": N, "items": [...]}로 감싸 주는 응답 (JsonUtility가 읽으려면 필드 이름이 JSON 키와 같아야 한다)
[Serializable]
public class TableResponse<T>
{
    public int count;
    public T[] items;
}
