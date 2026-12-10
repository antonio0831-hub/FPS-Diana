using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ProjectileFPS : MonoBehaviour
{
    // Cuántos proyectiles hay en el aire (el GameManager lo usa para no declarar derrota
    // mientras el último proyectil todavía puede acertar)
    public static int ActiveCount { get; private set; }

    [SerializeField] private float projectileVelocity = 40f;
    [SerializeField] private float projectileLifeTime = 5f;

    private Rigidbody rb;
    private bool hasImpacted;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetCount() => ActiveCount = 0;

    private void Awake()
    {
        ActiveCount++;

        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; // evita atravesar objetos a alta velocidad

        // La velocidad se asigna UNA vez; después la física se encarga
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

        // Choque con diana, pared o suelo → el proyectil desaparece
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        ActiveCount--;
    }
}