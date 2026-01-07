using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    public float moveSpeed;
    public CharacterController controller;
    Rigidbody rb;
    Vector3 moveDirection;
    public Transform orientation;
    float horizontal;
    float vertical;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        controller = GetComponent<CharacterController>();
    }


    void FixedUpdate()
    {
        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");
        MovePlayer();
    }

    void MovePlayer()
    {
        moveDirection = orientation.forward * vertical + orientation.right * horizontal;

        controller.Move(moveDirection * moveSpeed * Time.deltaTime);
    }
}
