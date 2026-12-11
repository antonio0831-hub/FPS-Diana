using System.Collections;
using TMPro;
using UnityEngine;

public class HUDFPS : MonoBehaviour
{
    [Header("Incio")]
    [SerializeField] private GameObject tutorialPanel;

    [Header("Durante la partida")]
    [SerializeField] private TMP_Text ammoText;        
    [SerializeField] private TMP_Text reserveText;     
    [SerializeField] private TMP_Text targetsText;     
    [SerializeField] private TMP_Text weaponModeText;  
    [SerializeField] private TMP_Text reloadText;      

    [Header("Final de partida")]
    [SerializeField] private GameObject endPanel;
    [SerializeField] private TMP_Text resultText;

    private void Awake()
    {
        endPanel.SetActive(false);
        tutorialPanel.SetActive(true);
        reloadText.gameObject.SetActive(false);
        StartCoroutine(Clock());
    }

    public void UpdateAmmo(int current, int magazineSize, int reserve)
    {
        ammoText.text = $"{current} / {magazineSize}";
        ammoText.color = current == 0 ? Color.red : Color.white;
        reserveText.text = $"Reserva: {reserve}";
    }

    public void UpdateTargets(int destroyed, int total)
    {
        targetsText.text = $"Dianas: {destroyed} / {total}";
    }

    public void SetReloading(bool isReloading)
    {
        reloadText.gameObject.SetActive(isReloading);
    }

    public void ShowWeaponMode(string mode)
    {
        if (weaponModeText != null) weaponModeText.text = mode;
    }

    public void ShowEndScreen(bool won, int destroyed, int total)
    {
        endPanel.SetActive(true);

        if (won)
        {
            resultText.text = "¡VICTORIA!\nHas abatido todas las dianas";
            resultText.color = Color.green;
        }
        else
        {
            resultText.text = $"DERROTA\nTe has quedado sin munición\nDianas: {destroyed} / {total}";
            resultText.color = Color.red;
        }
    }
    IEnumerator Clock()
    {
        yield return new WaitForSeconds(4f);
        tutorialPanel.SetActive(false);
        StopAllCoroutines();

    }
}