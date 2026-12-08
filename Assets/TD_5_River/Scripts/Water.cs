using System.Collections.Generic;
using UnityEngine;

public class Water : MonoBehaviour
{
    [SerializeField] private GameObject m_WaterPrefab;

    [SerializeField] private int m_MaxParticle;
    [SerializeField] private int m_CurParticle;
    [SerializeField] private List<Vector3> m_SpawnPos;

    private void Update()
    {
        if (m_CurParticle < m_MaxParticle)
        {
            foreach (Vector3 spawn in m_SpawnPos)
            {
                Instantiate(m_WaterPrefab, spawn, Quaternion.identity);
                m_CurParticle++;
            }

        }
    }

}
