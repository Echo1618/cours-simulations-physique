using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class TruckController : MonoBehaviour {
    [Serializable]
    private struct Wheel {
        public GameObject WheelMesh;
        public WheelCollider WheelCollider;
    }

    [Header("References")]
    [SerializeField] private List<Wheel> m_frontWheels;
    [SerializeField] private List<Wheel> m_rearWheels;

    [Header("Settings")]
    [SerializeField] private float motorTorquePerWheel = 600f;
    [SerializeField] private float brakeTorquePerWheel = 800f;

    [SerializeField] private float maxSteerAngle = 30f;

    private Vector3 initPos;
    private Quaternion initRot;
    private Rigidbody rb;
    private float moveInput;
    private float steerInput;
    private bool brake;

    private void Start() {
        initPos = transform.position;
        initRot = transform.rotation;
        rb = GetComponent<Rigidbody>();
    }

    private void Update() {
        moveInput = Input.GetAxis("Vertical");
        steerInput = Input.GetAxis("Horizontal");
        brake = Input.GetKey(KeyCode.Space);

        if (Input.GetKey(KeyCode.Tab)) {
            Debug.Log("Tab");
            transform.position = initPos;
            transform.rotation = initRot;
            moveInput = 0;
            steerInput = 0;
            brake = false;
            rb.linearVelocity = Vector3.zero;
        }
    }

    private void FixedUpdate() {
        float motorTorque = brake ? 0f : motorTorquePerWheel * moveInput;
        float brakeTorque = brake ? brakeTorquePerWheel : 0f;

        ApplyAxle(m_frontWheels, motorTorque, brakeTorque, maxSteerAngle * steerInput);
        ApplyAxle(m_rearWheels, motorTorque, brakeTorque, 0f);
    }

    private void LateUpdate() {
        AnimateWheels(m_frontWheels);
        AnimateWheels(m_rearWheels);
    }

    private static void ApplyAxle(List<Wheel> wheels, float motorTorque, float brakeTorque, float steerAngle) {
        if (wheels == null)
            return;

        foreach (Wheel wheel in wheels) {
            if (wheel.WheelCollider == null)
                continue;

            wheel.WheelCollider.motorTorque = motorTorque;
            wheel.WheelCollider.brakeTorque = brakeTorque;
            wheel.WheelCollider.steerAngle = steerAngle;
        }
    }

    private static void AnimateWheels(List<Wheel> wheels) {
        if (wheels == null)
            return;

        foreach (Wheel wheel in wheels) {
            if (wheel.WheelCollider == null || wheel.WheelMesh == null)
                continue;

            wheel.WheelCollider.GetWorldPose(out Vector3 position, out Quaternion rotation);
            wheel.WheelMesh.transform.SetPositionAndRotation(position, rotation);
        }
    }
}
