using System.Collections;
using UnityEngine;

public class PracticeTargetFPS : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private int maxHits = 2;

    [Header("Feedback visual")]
    [SerializeField] private Renderer targetRenderer;                        
    [SerializeField] private Color hitFlashColor = Color.white;              
    [SerializeField] private Color damagedColor = new Color(1f, 0.5f, 0f);   
    [SerializeField] private float flashDuration = 0.15f;
    [SerializeField] private float shakeAmount = 0.05f;
    [SerializeField] private GameObject destroyEffect;                       

    private int hitsTaken;
    private bool isDestroyed;
    private Material material;
    private Vector3 originalPosition;

    private void Awake()
    {
        if (targetRenderer == null) targetRenderer = GetComponentInChildren<Renderer>();
        material = targetRenderer.material;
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
            transform.localPosition = originalPosition + Random.insideUnitSphere * shakeAmount;
            t += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPosition;
        material.color = damagedColor;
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