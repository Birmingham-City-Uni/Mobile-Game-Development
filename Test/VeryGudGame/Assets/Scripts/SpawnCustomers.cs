using UnityEngine;
using System.Collections;
using System;

public class SpawnCustomers : MonoBehaviour
{

    public GameObject CustomerType;
    Vector3 SpawnPos = Vector3.zero;
    public float CustomerAmount = 1;
    public float SpawnTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnPos.y = 6.6f;
        SpawnPos.x = 4.2f;
    }

    // Update is called once per frame
    void Update()
    {
        if (CustomerAmount < 1)
        {
            StartCoroutine(SpawningCustomers());
        }
        if (CustomerAmount > 1)
        {
            StopCoroutine(SpawningCustomers());
        }
    }   

    IEnumerator SpawningCustomers()
    {
        CustomerAmount = CustomerAmount + 1;
        Debug.Log("New Customer Is Coming");
        SpawnTime = UnityEngine.Random.Range(2, 5);
        yield return new WaitForSeconds(SpawnTime);
        Instantiate(CustomerType, SpawnPos, Quaternion.identity);
        Debug.Log("New Customer Has Entered");
    }

}

