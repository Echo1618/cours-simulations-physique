using UnityEngine;

public class ParticleManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private ParticleSystem[] wheelsParticle;
    [SerializeField] private WheelCollider[] wheels;

    private void Update()
    {
        if (rb == null || wheelsParticle == null || wheels == null)
            return;

        float speed = rb.linearVelocity.magnitude;

        int wheelCount = Mathf.Min(wheels.Length, wheelsParticle.Length);
        for (int i = 0; i < wheelCount; i++)
        {
            ParticleSystem particles = wheelsParticle[i];
            if (particles == null) continue;

            var main = particles.main;
            main.startSpeed = speed;

            if (TryGetGroundColor(wheels[i], out Color groundColor)) main.startColor = groundColor;
        }
    }

    private static bool TryGetGroundColor(WheelCollider wheel, out Color color)
    {
        color = Color.white;

        if (wheel == null || !wheel.GetGroundHit(out WheelHit hit)) return false;

        TerrainLayer layer = GetSurfaceLayer(hit);
        Texture2D texture = layer != null ? layer.diffuseTexture : null;
        if (texture == null || !texture.isReadable) return false;

        color = texture.GetPixel(0, 0);
        return true;
    }

    private static TerrainLayer GetSurfaceLayer(WheelHit hit)
    {
        if (!(hit.collider is TerrainCollider terrainCollider)) return null;

        TerrainData data = terrainCollider.terrainData;
        if (data == null) return null;

        TerrainLayer[] layers = data.terrainLayers;
        if (layers.Length == 0) return null;

        Vector3 localPoint = terrainCollider.transform.InverseTransformPoint(hit.point);
        int x = Mathf.Clamp(Mathf.FloorToInt(localPoint.x / data.size.x * data.alphamapWidth),0, data.alphamapWidth - 1);
        int z = Mathf.Clamp(Mathf.FloorToInt(localPoint.z / data.size.z * data.alphamapHeight),0, data.alphamapHeight - 1);

        float[,,] weights = data.GetAlphamaps(x, z, 1, 1);
        int dominantLayer = 0;

        for (int i = 1; i < layers.Length; i++)
        {
            if (weights[0, 0, i] > weights[0, 0, dominantLayer])
                dominantLayer = i;
        }

        return layers[dominantLayer];
    }
}
