using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUp : MonoBehaviour
{
    [SerializeField] protected GameObject player;
    [SerializeField] protected Transform holdPos;
    [SerializeField] protected float pickUpRange = 7f;
    [SerializeField] protected GameObject pickedUpObject;
    [SerializeField] protected float throwForce;
    [SerializeField] bool throwObject = false;

    Currency currency;
    Rigidbody pickedUpObjectRB;
    PlayerMovement movement;
    Timer timer;
    GameObject[] objectsWithTag;
    public GameObject moveButton;
    public GameObject throwButton;

    void Start()
    {
        currency = FindObjectOfType<Currency>();
        movement = FindObjectOfType<PlayerMovement>();
        objectsWithTag = GameObject.FindGameObjectsWithTag("Sign");
        timer = FindObjectOfType<Timer>();
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (pickedUpObject == null)
            {
                if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out RaycastHit hit, pickUpRange))
                {
                    if (hit.transform.gameObject.CompareTag("canPickUp"))
                    {
                        PickUpObject(hit.transform.gameObject);
                    }
                    if(hit.transform.gameObject.CompareTag("MoveSpeedUpgrade"))
                    {
                        if(currency.amount >= 50)
                        {
                            movement.moveSpeed = 20;
                            currency.amount = currency.amount - 50;
                            moveButton.SetActive(false);
                            Debug.Log("speed upgraded");
                        }

                    }
                    if(hit.transform.gameObject.CompareTag("ThrowUpgrade"))
                    {
                        if (currency.amount >= 100)
                        {
                            currency.amount = currency.amount - 100;
                            Debug.Log("throw upgrade");
                            throwButton.SetActive(false);
                            throwObject = true;
                        }
                    }
                }
            }
            else
            {
                DropObject();
            }
        }

        if (Input.GetMouseButtonDown(0))
            {
            if (pickedUpObject != null)
            {
                if(throwObject)
                {
                    ThrowObject();
                }
            }
        }

        if (!timer.startTimer)
        {
            ActivateTaggedObjects(true);
        }

        if (pickedUpObject != null)
        {
            pickedUpObject.transform.position = holdPos.transform.position;
        }
    }

    void PickUpObject(GameObject pickUp)
    {
        if(pickUp.GetComponent<Rigidbody>())
        {
            pickedUpObject = pickUp;
            pickedUpObjectRB = pickUp.GetComponent<Rigidbody>();
            pickedUpObjectRB.transform.position = holdPos.transform.position;
            timer.startTimer = true;
            ActivateTaggedObjects(false);
        }
    }

    void DropObject()
    {
        pickedUpObject = null;
        ActivateTaggedObjects(true);
    }

    public void ThrowObject()
    {
        pickedUpObjectRB.AddForce(transform.forward * throwForce, ForceMode.Impulse);
        pickedUpObject = null;
        ActivateTaggedObjects(true);
    }

    public void ActivateTaggedObjects(bool isActive)
    {
        foreach (GameObject objects in objectsWithTag)
        {
            objects.SetActive(isActive);
        }
    }
}
