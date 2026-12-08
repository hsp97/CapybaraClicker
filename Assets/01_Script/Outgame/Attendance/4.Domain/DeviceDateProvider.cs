using System;

// 기기 시계의 오늘 날짜(DateTime.Today)를 돌려주는 구현
public class DeviceDateProvider : IDateProvider
{
    // 읽을 때마다 DateTime.Today를 돌려준다
    public DateTime Today => DateTime.Today;
}
