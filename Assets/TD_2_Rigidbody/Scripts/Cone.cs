using Unity.VisualScripting;
using UnityEngine;


public class Cone : MonoBehaviour
{
    private Vector3 m_OgPos;
    private Quaternion m_OgRot;
    [SerializeField] private float m_ForceFactor = 1f;

    private void Start()
    {
        m_OgPos = transform.position;
        m_OgRot = transform.rotation;
    }

    public void Recall()
    {
        transform.position = m_OgPos;
        transform.rotation = m_OgRot;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "ball")
            if (collision.rigidbody) collision.rigidbody.AddForce(transform.position - collision.transform.position * m_ForceFactor, ForceMode.Impulse);
    }

}
