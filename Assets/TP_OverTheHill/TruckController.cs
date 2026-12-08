using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Search;
using UnityEngine;

public class TruckController : MonoBehaviour {
    public enum TruckMode {
        RWD, FWD, AWD
    }

    [Serializable]
    private struct Wheel {
        public GameObject WheelMesh;
        public WheelCollider WheelCollider;
    }

    private float speed;

    [Header("References")]
    [SerializeField] private List<Wheel> m_frontWheels;
    [SerializeField] private List<Wheel> m_rearWheels;
    [SerializeField] private Rigidbody m_rb;

    [Header("Truck Modes")]
    [SerializeField] private TruckMode m_truckMode = TruckMode.AWD;

    [Header("Settings")]
    [SerializeField] private float maxAcceleration = 30.0f;
    [SerializeField] private float brakeAcceleration = 50.0f;
    [SerializeField] private float maxSteerAngle = 30.0f;

    float moveInput = 0f;
    float steerInput = 0f;
    bool brake = false;
    void Start() {
        m_truckMode = TruckMode.RWD;
    }
    void Update() {
        GetInputs();
        AnimateWheels();
    }

    void LateUpdate() {
        Move();
        Steer();
        Brake();
    }

    private void GetInputs() {
        moveInput = Input.GetAxis("Vertical");
        steerInput = Input.GetAxis("Horizontal");
        brake = Input.GetKey(KeyCode.Space);

        if (Input.GetKeyDown(KeyCode.Tab)) {
            if (m_truckMode == TruckMode.AWD) m_truckMode = 0;
            else m_truckMode++;
            Debug.Log($"Switched to {m_truckMode}");
        }
    }

    void Move() {
        if (m_truckMode == TruckMode.RWD || m_truckMode == TruckMode.AWD) {
            foreach (Wheel wheel in m_rearWheels) {
                wheel.WheelCollider.motorTorque = maxAcceleration * moveInput;
            }
        } else if (m_truckMode == TruckMode.FWD || m_truckMode == TruckMode.AWD) {
            foreach (Wheel wheel in m_frontWheels) {
                wheel.WheelCollider.motorTorque = maxAcceleration * moveInput;
            }
        }
    }

    void Steer() {
        foreach (Wheel wheel in m_frontWheels) {
            wheel.WheelCollider.steerAngle = maxSteerAngle * steerInput;
        }
    }

    void Brake() {
        foreach (Wheel wheel in m_rearWheels) {
            wheel.WheelCollider.brakeTorque = brake ? brakeAcceleration : 0f;
        }
        if (m_truckMode == TruckMode.AWD) {
            foreach (Wheel wheel in m_frontWheels) {
                wheel.WheelCollider.brakeTorque = brake ? brakeAcceleration : 0f;
            }
        }
    }


    void AnimateWheels() {
        foreach (Wheel wheel in m_frontWheels) {
            wheel.WheelCollider.GetWorldPose(out Vector3 pos, out Quaternion rot);
            wheel.WheelMesh.transform.position = pos;
            wheel.WheelMesh.transform.rotation = rot;
        }
        foreach (Wheel wheel in m_rearWheels) {
            wheel.WheelCollider.GetWorldPose(out Vector3 pos, out Quaternion rot);
            wheel.WheelMesh.transform.position = pos;
            wheel.WheelMesh.transform.rotation = rot;
        }
    }
}

