using System;
using UnityEditor;
using UnityEngine;

public class MyFirstComponent : MonoBehaviour
{
    private bool m_isFixedUpdateCall = false;
    private bool m_isUpdateCall = false;
    private bool m_isLateUpdateCall = false;


    private void Awake()
    {
        Debug.Log("Awake 나와라 1번과제");

        PureCSharp pureCode = new PureCSharp(); // PureCSharp 클래스코드 실체화 생성
        pureCode.Yelp();
    }

    private void OnEnable()
    {
        Debug.Log("OnEnable 나와라 여기서부터3번과제");
    }

    private void Start()
    {
        Debug.Log("Start 나와라");
    }

    private void FixedUpdate()
    {
        if (m_isFixedUpdateCall == true)
        {
            return;
        }
        m_isFixedUpdateCall = true;

        Debug.LogWarning("FixedUpdate 나와라");
    }

    private void Update()
    {
        if (m_isUpdateCall == true)
        {
            return;
        }
        m_isUpdateCall = true;


        Debug.LogWarning("Update 나와라");
    }

    private void LateUpdate()
    {
        if (m_isLateUpdateCall == true)
        {
            return;
        }
        m_isLateUpdateCall = true;

        Debug.LogWarning("LateUpdate 나와라");

        Destroy(this.gameObject);
    }

    private void OnDisable()
    {
        Debug.Log("OnDisable 나와라");
    }

    private void OnDestroy()
    {
        Debug.Log("OnDestroy 나와라");
    }
}