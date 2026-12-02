using UnityEngine;

public class ProjectileFPS : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    Rigidbody rb;
    private bool hasImpacted;
    [SerializeField, Min(5f)] float projectileVelocity = 10f;
    [SerializeField, Range(1f, 10f)] float projectileLifeTime = 4f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * projectileVelocity;
        Destroy(gameObject, projectileLifeTime);
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollissionEnter(Collision collision)
    {
        if (hasImpacted) return;
        hasImpacted = true;

        Collider col = collision.collider;
        if (col.TryGetComponent(out PracticeTargetFPS target))
        {
            target.RegisterHit();
        }
        Destroy(gameObject, projectileLifeTime);
    }
}