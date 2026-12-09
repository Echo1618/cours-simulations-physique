using UnityEngine;

public class CameraThirdPerson : MonoBehaviour {
    [Header("Target")]
    [SerializeField] private Transform m_target;
    [SerializeField] private Vector3 m_offset = new Vector3(0f, 1.5f, 0f);

    [Header("Settings")]
    [SerializeField] private float m_distance = 3f;
    [SerializeField] private float m_smoothSensitivity = 3f;
    [SerializeField] private float m_mouseSensitivity = 3f;
    [SerializeField] private bool m_cursorVisibility = true;

    [SerializeField] private float m_minPitch = -20;
    [SerializeField] private float m_maxPitch = 80;
    private float yaw = 0f;
    private float pitch = 20f;

    private void Start() {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = m_cursorVisibility;
    }

    private void LateUpdate() {
        yaw += m_mouseSensitivity * Input.GetAxis("Mouse X");
        pitch -= m_mouseSensitivity * Input.GetAxis("Mouse Y");
        pitch = Mathf.Clamp(pitch, m_minPitch, m_maxPitch);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);

        Vector3 pivot = m_target.position + m_offset;
        Vector3 desiredPosition = pivot - rotation * Vector3.forward * m_distance;

        transform.position = Vector3.Lerp(transform.position, desiredPosition, 1f - Mathf.Exp(-m_smoothSensitivity * Time.deltaTime));

        transform.LookAt(pivot);
    }


}