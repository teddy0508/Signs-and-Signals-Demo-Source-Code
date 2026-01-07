using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using Random = UnityEngine.Random;

public interface ISpawn
{
    public GameObject Spawn(GameObject caller);
}
public class ObjectSpawner : MonoBehaviour, ISpawn
{
    public int randRoll;
    public int lastRoll;
    public GameObject objectPrefab;

    public GameObject Spawn(GameObject caller)
    {
        GameObject objects = Instantiate(objectPrefab);
        randRoll = Random.Range(0, 4);
        objects.transform.position = gameObject.transform.position;
        return objects;
    }

    void Start()
    {
        Spawn(gameObject);
    }

    void Update()
    {
        while (randRoll == lastRoll)
        {
            randRoll = Random.Range(0, 4);
        }            
    }
}
