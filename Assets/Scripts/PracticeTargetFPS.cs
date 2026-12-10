using System.Collections;
using UnityEngine;

public class PracticeTargetFPS : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private int maxHits = 2;

    [Header("Feedback visual")]
    [SerializeField] private Renderer targetRenderer;                        // si lo dejas vacío lo busca solo
    [SerializeField] private Color hitFlashColor = Color.white;              // destello al recibir el impacto
    [SerializeField] private Color damagedColor = new Color(1f, 0.5f, 0f);   // color mientras está dañada
    [SerializeField] private float flashDuration = 0.15f;
    [SerializeField] private float shakeAmount = 0.05f;
    [SerializeField] private GameObject destroyEffect;                       // opcional: partículas al romperse

    private int hitsTaken;
    private bool isDestroyed;
    private Material material;
    private Vector3 originalPosition;

    private void Awake()
    {
        if (targetRenderer == null) targetRenderer = GetComponentInChildren<Renderer>();
        material = targetRenderer.material; // copia del material, para no cambiar el color a todas las dianas
        originalPosition = transform.localPosition;
    }

    public void RegisterHit()
    {
        if (isDestroyed) return;

        hitsTaken++;
        Debug.Log($"Diana impactada ({hitsTaken}/{maxHits})");

        if (hitsTaken >= maxHits)
        {
            DestroyTarget();
            return;
        }

        StopAllCoroutines();
        StartCoroutine(HitFeedback());
    }

    private IEnumerator HitFeedback()
    {
        material.color = hitFlashColor;

        float t = 0f;
        while (t < flashDuration)
        {
            transform.localPosition = originalPosition + Random.insideUnitSphere * shakeAmount; // pequeño temblor
            t += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPosition;
        material.color = damagedColor; // se queda naranja para indicar que ya tiene un impacto
    }

    private void DestroyTarget()
    {
        isDestroyed = true;

        if (destroyEffect != null)
        {
            Instantiate(destroyEffect, transform.position, Quaternion.identity);
        }

        if (GameManagerFPS.Instance != null)
        {
            GameManagerFPS.Instance.TargetDestroyed();
        }

        gameObject.SetActive(false);
    }
}