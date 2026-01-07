using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

public class Object : MonoBehaviour
{
    private ISpawn objectSpawner;
    Renderer rendererr;
    ObjectSpawner spawner;
    Currency currency;
    Timer timer;
    void Start()
    {
        objectSpawner = FindObjectOfType<ObjectSpawner>();
        rendererr = GetComponent<Renderer>();
        spawner = FindObjectOfType<ObjectSpawner>();
        currency = FindObjectOfType<Currency>();
        timer = FindObjectOfType<Timer>();
    }
    public void Update()
    {
        if (timer.timerValue <= 0)
        {
            SpawnObject();
            currency.amount = currency.amount - 7.50f;
            timer.timerValue = timer.timer;
        }

        switch (spawner.randRoll)
        {
            case 0:
                rendererr.material.color = new Color32(0, 255, 0, 255);
            break;
            case 1:
                rendererr.material.color = new Color32(255, 0, 0, 255);
            break;
            case 2:
                rendererr.material.color = new Color32(0, 0, 255, 255); 
            break;
            case 3:
                rendererr.material.color = new Color32(255, 255, 0, 255);
            break;
        }
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("hole1"))
        {
            switch (spawner.randRoll)
            {
                case 0:
                    Debug.Log("Correct");
                    currency.amount = currency.amount + 5f;
                    break;
                case 1:
                    Debug.Log("Incorrect " + spawner.randRoll);
                    currency.amount = currency.amount - 7.50f;
                    break;
                case 2:
                    Debug.Log("Incorrect " + spawner.randRoll);
                    currency.amount = currency.amount - 7.50f;
                    break;
                case 3:
                    Debug.Log("Incorrect " + spawner.randRoll);
                    currency.amount = currency.amount - 7.50f;
                    break;
            }
            SpawnObject();
        }
        if (other.gameObject.CompareTag("hole2"))
        {
            switch (spawner.randRoll)
            {
                case 0:
                    Debug.Log("Incorrect " + spawner.randRoll);
                    currency.amount = currency.amount - 7.50f;
                    break;
                case 1:
                    Debug.Log("Correct");
                    currency.amount = currency.amount + 5f;
                    break;
                case 2:
                    Debug.Log("Incorrect " + spawner.randRoll);
                    currency.amount = currency.amount - 7.50f;
                    break;
                case 3:
                    Debug.Log("Incorrect " + spawner.randRoll);
                    currency.amount = currency.amount - 7.50f;
                    break;
            }
            SpawnObject();
        }
        if (other.gameObject.CompareTag("hole3"))
        {
            switch (spawner.randRoll)
            {
                case 0:
                    Debug.Log("Incorrect " + spawner.randRoll);
                    currency.amount = currency.amount - 7.50f;
                    break;
                case 1:
                    Debug.Log("Incorrect " + spawner.randRoll);
                    currency.amount = currency.amount - 7.50f;
                    break;
                case 2:
                    Debug.Log("Correct");
                    currency.amount = currency.amount + 5f;
                    break;
                case 3:
                    Debug.Log("Incorrect " + spawner.randRoll);
                    currency.amount = currency.amount - 7.50f;
                    break;
            }
            SpawnObject();
        }
        if (other.gameObject.CompareTag("hole4"))
        {
            switch (spawner.randRoll)
            {
                case 0:
                    Debug.Log("Incorrect " + spawner.randRoll);
                    currency.amount = currency.amount - 7.50f;
                    break;
                case 1:
                    Debug.Log("Incorrect " + spawner.randRoll);
                    currency.amount = currency.amount - 7.50f;
                    break;
                case 2:
                    Debug.Log("Incorrect " + spawner.randRoll);
                    currency.amount = currency.amount - 7.50f;
                    break;
                case 3:
                    Debug.Log("Correct");
                    currency.amount = currency.amount + 5;
                    break;
            }
            SpawnObject();
        }
    }

    void SpawnObject()
    {
        spawner.lastRoll = spawner.randRoll;
        objectSpawner.Spawn(gameObject);
        timer.startTimer = false;
        Destroy(gameObject);
    }
}