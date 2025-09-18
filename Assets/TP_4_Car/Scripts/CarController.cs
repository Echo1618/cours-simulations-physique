using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarController : MonoBehaviour
{
    private enum ECarAxel
    {
        Front, Rear
    }

    [Serializable]
    private struct Wheel
    {
        public GameObject WheelMesh;
        public WheelCollider WheelCollider;
        public ECarAxel Axel;
    }


    [SerializeField]
    private List<Wheel> wheels;

    [Header("Settings")]
    [SerializeField]
    private float maxAcceleration = 30.0f;
    [SerializeField]
    private float brakeAcceleration = 50.0f;

    [SerializeField]
    private float turnSensitivity = 1.0f;
    [SerializeField]
    private float maxSteerAngle = 30.0f;

    float moveInput;
    float steerInput;

    void Start()
    {

    }

   
    void Update()
    {
        GetInputs();
        AnimateWheels();
    }

    void LateUpdate()
    {
        Move();
        Steer();
        Brake();
    }

    private void GetInputs()
    {
        moveInput = Input.GetAxis("Vertical");
        steerInput = Input.GetAxis("Horizontal");

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            transform.position = Vector3.zero;
        }
    }

    void Move()
    {
        foreach(Wheel wheel in wheels)
        {
            wheel.WheelCollider.motorTorque = moveInput * 600 * maxAcceleration * Time.deltaTime;
        }
    }

    void Steer()
    {
        foreach(Wheel wheel in wheels)
        {
            if (wheel.Axel == ECarAxel.Front)
            {
                float steerAngle = steerInput * turnSensitivity * maxSteerAngle;
                wheel.WheelCollider.steerAngle = Mathf.Lerp(wheel.WheelCollider.steerAngle, steerAngle, 0.6f);
            }
        }
    }

    void Brake()
    {
        if (Input.GetKey(KeyCode.Space) || moveInput == 0)
        {
            foreach (Wheel wheel in wheels)
            {
                wheel.WheelCollider.brakeTorque = 300 * brakeAcceleration * Time.deltaTime;
            }
        }
        else
        {
            foreach (Wheel wheel in wheels)
            {
                wheel.WheelCollider.brakeTorque = 0;
            }
        }
    }

    void AnimateWheels()
    {
        foreach(var wheel in wheels)
        {
            Quaternion rot;
            Vector3 pos;
            wheel.WheelCollider.GetWorldPose(out pos, out rot);
            wheel.WheelMesh.transform.position = pos;
            wheel.WheelMesh.transform.rotation = rot;
        }
    }
}

