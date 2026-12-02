using UnityEngine;

// 씬에 하나만 존재하도록 보장하고 Instance로 접근하게 해주는 MonoBehaviour 기반 싱글톤
public abstract class SingletonBehaviour<T> : MonoBehaviour where T : SingletonBehaviour<T>
{
    private static T _instance;
    public static T Instance => _instance;

    protected virtual void Awake()
    {
        // 이미 다른 인스턴스가 있으면 중복된 오브젝트를 파괴한다
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 자기 자신을 인스턴스로 등록한다
        _instance = (T)this;
    }
}
