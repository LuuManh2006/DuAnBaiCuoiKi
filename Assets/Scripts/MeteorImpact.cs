using UnityEngine;

public class MeteorImpact : MonoBehaviour
{
    [Header("Explosion")]
    public GameObject explosionPrefab;
    public float explosionLifetime = 2f;

    private bool hasExploded = false;
    private GameObject meteorRoot;

    private void Awake()
    {
        meteorRoot = transform.root.gameObject;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasExploded) return;

        bool isGround = other.CompareTag("Ground") || other.transform.root.CompareTag("Ground");

        if (!isGround) return;

        hasExploded = true;

        Vector2 impactPosition = other.ClosestPoint(transform.position);

        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(explosionPrefab, impactPosition, Quaternion.identity);

            if (explosionLifetime > 0)
            {
                Destroy(explosion, explosionLifetime);
            }
        }
        Destroy(meteorRoot);
    }
}