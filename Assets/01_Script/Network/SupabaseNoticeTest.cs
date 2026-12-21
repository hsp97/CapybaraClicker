using System;
using System.Collections.Generic;
using UnityEngine;

public class SupabaseNoticeTest : MonoBehaviour
{
    private async void Start()
    {
        List<NoticeDTO> notices = await SupabaseApi.GetAllAsync<NoticeDTO>();

        foreach (var notice in notices)
        {
            Debug.Log($"{notice.Description}, {notice.Title}, {notice.Type}");
        }
    }
}