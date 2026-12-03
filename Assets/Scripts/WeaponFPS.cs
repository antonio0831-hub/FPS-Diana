using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponFPS : MonoBehaviour
{

    private enum WeaponFiringMode { RaycastWeapon, ProjectileWeapon }
    [SerializeField] Transform cameraOrientation;
    [Header("InputAction")]
    [SerializeField] InputActionReference shoot;
    [SerializeField] InputActionReference reload;
    [SerializeField] InputActionReference switchWeapon1;
    [SerializeField] InputActionReference switchWeapon2;
    [Header("FiringMode")]
    [SerializeField] WeaponFiringMode weaponFiringMode = WeaponFiringMode.RaycastWeapon;
    [SerializeField] LayerMask impactLayer;
    [SerializeField] ProjectileFPS prefabProjectile;
    [Header("Ammo")]
    [SerializeField, Range(25f, 100f)] float weaponRange;
    [SerializeField, Range(1f, 60f)] int magazineSize;
    [SerializeField] int ammoInInventory;
    [SerializeField, Range(1f, 6f)] float reloadTime;


    int currentAmmo;
    bool reloading;

    private void Awake()
    {
        currentAmmo = magazineSize;
        ShowWeaponFiringMode();
    }

    private void ShowWeaponFiringMode()
    {
        Debug.Log($"{weaponFiringMode} / Magazin {currentAmmo}/{magazineSize} " + $" in inventory {ammoInInventory}");
    }

    void Start()
    {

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
    }
    private void Shoot()
    {
        if (currentAmmo == 0)
        {
            Debug.Log("Cargador Vacio");
        }
        currentAmmo--;
        if (weaponFiringMode == WeaponFiringMode.RaycastWeapon)
        {
            ShootRaycast();
        }
        else
        {
            Instantiate(prefabProjectile, cameraOrientation.position, cameraOrientation.rotation);
        }
    }
    private void ShootRaycast()
    {
        bool hasImpacted = Physics.Raycast(cameraOrientation.position, cameraOrientation.forward, out RaycastHit impact, weaponRange, impactLayer, QueryTriggerInteraction.Ignore);
        if (!hasImpacted)
        {
            return;
        }
        Debug.DrawLine(cameraOrientation.position);
        if(impact.collider.TryGetComponent(out PracticeTargetFPS target))
        {
            target.RegisterHit();
        }
    }
}