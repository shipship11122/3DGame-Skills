using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TimeSet : MonoBehaviour
{
    public Text timeText;

    public float times;
    // Start is called before the first frame update
    void Start()
    {
        times = 120f;
    }

    // Update is called once per frame
    void Update()
    {
        times -= Time.deltaTime;

        timeText.text = Mathf.Ceil(times).ToString();
        if (times < 30f && GameObject.Find("Boss").GetComponent<BossStateManager>().moveSpeed<30f)
        {
            GameObject.Find("Boss").GetComponent<BossStateManager>().moveSpeed += 35f;

         
        }

        if (times < 1)
        {
            Application.Quit();
        }
    }
}
