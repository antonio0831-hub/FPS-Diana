using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ProjectileFPS : MonoBehaviour
{
    public static int ActiveCount { get; private set; }
    [SerializeField] private float projectileVelocity = 40f;
    [SerializeField] private float projectileLifeTime = 5f;
    private Rigidbody rb;
    private bool hasImpacted;
    private static void ResetCount() => ActiveCount = 0;

    private void Awake()
    {
        ActiveCount++;
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; 
        rb.linearVelocity = transform.forward * projectileVelocity;
        Destroy(gameObject, projectileLifeTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasImpacted) return;
        hasImpacted = true;
        PracticeTargetFPS target = collision.collider.GetComponentInParent<PracticeTargetFPS>();
        if (target != null)
        {
            target.RegisterHit();
        }
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        ActiveCount--;
    }
}