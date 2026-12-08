using UnityEngine;

public class Void : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger Enter");
        if (other.tag == "cone") other.gameObject.GetComponent<Cone>().Recall();

    }
}
