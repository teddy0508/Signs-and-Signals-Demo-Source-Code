using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{

    public float timer = 5;
    public float timerValue;
    public bool startTimer = false;
    Image timerImage;
    void Start()
    {
        timerImage = GetComponentInChildren<Image>();
        timerValue = timer;
    }

    
    void Update()
    {
        if(startTimer)
        {
            timerValue -= Time.deltaTime;
        }
        else 
        { 
            timerValue = timer; 
        }
        timerImage.fillAmount = timerValue / timer;
    }
}
