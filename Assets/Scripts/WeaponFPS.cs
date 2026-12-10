using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponFPS : MonoBehaviour
{
    private enum WeaponFiringMode { RaycastWeapon, ProjectileWeapon }

    [Header("Referencias")]
    [SerializeField] private Transform aimCamera;      // la Main Camera (la que se inclina arriba/abajo)
    [SerializeField] private Transform firePoint;      // punto delante de la cámara de donde salen los proyectiles
    [SerializeField] private Collider playerCollider;  // para que el proyectil no choque con el propio jugador
    [SerializeField] private HUDFPS hud;

    [Header("Input")]
    [SerializeField] private InputActionReference shoot;
    [SerializeField] private InputActionReference reload;
    [SerializeField] private InputActionReference switchWeapon1;
    [SerializeField] private InputActionReference switchWeapon2;

    [Header("Disparo")]
    [SerializeField] private WeaponFiringMode weaponFiringMode = WeaponFiringMode.RaycastWeapon;
    [SerializeField] private LayerMask impactLayer = ~0; // en el Inspector: todo excepto la capa Player
    [SerializeField] private ProjectileFPS prefabProjectile;
    [SerializeField, Range(25f, 100f)] private float weaponRange = 50f;
    [SerializeField] private float fireCooldown = 0.2f;

    [Header("Munición")]
    [SerializeField, Range(1, 60)] private int magazineSize = 6;
    [SerializeField] private int ammoInInventory = 12;
    [SerializeField, Range(1f, 6f)] private float reloadTime = 1.5f;

    private int currentAmmo;
    private bool reloading;
    private float nextFireTime;

    private void Awake()
    {
        currentAmmo = magazineSize;
    }

    private void Start()
    {
        RefreshHUD();
        SetFiringMode(weaponFiringMode);
    }

    private void OnEnable()
    {
        shoot.action.Enable();
        reload.action.Enable();
        switchWeapon1.action.Enable();
        switchWeapon2.action.Enable();
    }

    private void OnDisable()
    {
        shoot.action.Disable();
        reload.action.Disable();
        switchWeapon1.action.Disable();
        switchWeapon2.action.Disable();

        // Si se desactiva el arma a mitad de recarga, cancelamos la recarga
        StopAllCoroutines();
        reloading = false;
        if (hud != null) hud.SetReloading(false);
    }

    private void Update()
    {
        if (reload.action.WasPressedThisFrame()) TryReload();
        if (switchWeapon1.action.WasPressedThisFrame()) SetFiringMode(WeaponFiringMode.RaycastWeapon);
        if (switchWeapon2.action.WasPressedThisFrame()) SetFiringMode(WeaponFiringMode.ProjectileWeapon);
        if (shoot.action.WasPressedThisFrame()) Shoot();
    }

    // ---------------- DISPARO ----------------

    private void Shoot()
    {
        Debug.Log($"Shoot pulsado | reloading={reloading} | balas={currentAmmo} | modo={weaponFiringMode}");
        if (reloading) return;                 // durante la recarga no se puede disparar
        if (Time.time < nextFireTime) return;  // cadencia

        if (currentAmmo <= 0)
        {
            Debug.Log("Cargador vacío");
            TryReload(); // recarga automática al intentar disparar sin balas (puedes quitarlo si quieres que sea solo con R)
            return;
        }

        nextFireTime = Time.time + fireCooldown;
        currentAmmo--;

        if (weaponFiringMode == WeaponFiringMode.RaycastWeapon)
            ShootRaycast();
        else
            ShootProjectile();

        RefreshHUD();

        // Sin balas en el cargador ni en la reserva → avisar al GameManager
        if (currentAmmo == 0 && ammoInInventory == 0 && GameManagerFPS.Instance != null)
        {
            GameManagerFPS.Instance.OutOfAmmo();
        }
    }

    private void ShootRaycast()
    {
        Vector3 origin = aimCamera.position;
        Vector3 direction = aimCamera.forward;

        if (Physics.Raycast(origin, direction, out RaycastHit impact, weaponRange, impactLayer, QueryTriggerInteraction.Ignore))
        {
            Debug.DrawLine(origin, impact.point, Color.red, 1f);

            // Si lo primero que toca es una pared, el disparo se queda ahí (los obstáculos bloquean)
            PracticeTargetFPS target = impact.collider.GetComponentInParent<PracticeTargetFPS>();
            if (target != null)
            {
                target.RegisterHit();
            }
            Debug.Log("El rayo ha tocado: " + impact.collider.name);
        }
        else
        {
            Debug.DrawRay(origin, direction * weaponRange, Color.yellow, 1f);
        }

    }

    private void ShootProjectile()
    {
        ProjectileFPS projectile = Instantiate(prefabProjectile, firePoint.position, firePoint.rotation);

        if (playerCollider != null && projectile.TryGetComponent(out Collider projectileCollider))
        {
            Physics.IgnoreCollision(projectileCollider, playerCollider);
        }
    }

    // ---------------- RECARGA ----------------

    private void TryReload()
    {
        if (reloading) return;
        if (currentAmmo == magazineSize) return; // cargador lleno
        if (ammoInInventory <= 0) return;        // no queda reserva

        StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        reloading = true;
        if (hud != null) hud.SetReloading(true);
        Debug.Log("Recargando...");

        yield return new WaitForSeconds(reloadTime);

        int needed = magazineSize - currentAmmo;
        int amount = Mathf.Min(needed, ammoInInventory);
        currentAmmo += amount;
        ammoInInventory -= amount;

        reloading = false;
        if (hud != null) hud.SetReloading(false);
        RefreshHUD();
    }

    // ---------------- UTILIDADES ----------------

    private void SetFiringMode(WeaponFiringMode mode)
    {
        weaponFiringMode = mode;
        if (hud != null)
        {
            hud.ShowWeaponMode(mode == WeaponFiringMode.RaycastWeapon ? "Arma 1: Raycast" : "Arma 2: Proyectil");
        }
    }

    private void RefreshHUD()
    {
        if (hud != null) hud.UpdateAmmo(currentAmmo, magazineSize, ammoInInventory);
    }
}