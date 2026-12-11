using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

public class TaskTest2 : MonoBehaviour
{
    public Transform Cube;

    private void Start()
    {
        Debug.Log("1. 주문 받기");
        // MakeCoffee();

        Debug.Log("3. 다음 손님 받기");
    }

    private long MakeCoffee()
    {
        long sum = 0;
        for (long i = 0; i < 1000000000; i++)
        {
            sum += i;
        }

        Debug.Log("2. 커피가 완성되었습니다.");

        // 쓰레드 내부에서 unity의 오브젝트 건드리지말것
        // Cube.gameObject.SetActive(false);

        return sum;
    }

    private async void Update()
    {
        Cube.Rotate(new Vector3(0, 0, 90f * Time.deltaTime));

        if (Pointer.current.press.wasPressedThisFrame)
        {
            // Task    : "비동기로 실행 할 작업 작업(함수)" 을 나타내는 클래스
            // Task    - 반환값이 없는 작업
            // Task<T> - T를 반환하는 작업

            // 테스트 실행 방식 1
            // Task<long> task1 = new Task<long>(MakeCoffee);
            // task1.Start();  // 실행을 비동기로 한다. -> 미래에 완료될 내용 

            // 테스트 실행 방식 2
            // 테스크의 장점은 비동기 함수를 동기 함수처럼 쓸 수 있다.

            // Task의 장점
            //  - 비동기를 동기처럼 실행 할 수 있다.
            //  - 결과값을 받을 수 있다.
            // 단점
            //  - Task 실행 내부에서 MonoBehaviour 를 건들면 안된다.
            //  - 이유 : MonoBehaviour 는 유니티의 메인 쓰레드에서 실행되는 이벤트 루프 안에서만
            //          안전하게 조작되도록 설계 되었기 때문에
            long result = await Task.Run(MakeCoffee);
            Debug.Log("-----------------");
            Debug.Log(result);

            // 콜백 방식을 이용해 데이터를 받을 수 도 잇다.
            /**
            task1.ContinueWith((Task<long> t) =>
            {
                Debug.Log($"결과값 : {t.Result.ToString()}");
            });
            */
        }
    }
}

