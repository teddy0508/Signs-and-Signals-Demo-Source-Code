using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Currency : MonoBehaviour
{
    TextMeshProUGUI currencyText;
    public float amount = 0f;
    void Start()
    {
        currencyText = GetComponent<TextMeshProUGUI>();
    }


    void FixedUpdate()
    {
        currencyText.text = "$" + amount;

        if (amount < 0)
        {
            amount = 0;
        }
    }
}
