using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerFPS : MonoBehaviour
{
    public static GameManagerFPS Instance { get; private set; }

    [Header("Referencias")]
    [SerializeField] private HUDFPS hud;
    [SerializeField] private MovementFPS playerMovement;
    [SerializeField] private WeaponFPS playerWeapon;

    private int totalTargets;
    private int destroyedTargets;
    private bool gameOver;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        // Cuenta las dianas activas que hay en la escena
        totalTargets = FindObjectsByType<PracticeTargetFPS>(FindObjectsSortMode.None).Length;
        destroyedTargets = 0;
        hud.UpdateTargets(destroyedTargets, totalTargets);
    }

    // La llama cada diana al ser abatida
    public void TargetDestroyed()
    {
        if (gameOver) return;

        destroyedTargets++;
        hud.UpdateTargets(destroyedTargets, totalTargets);

        if (destroyedTargets >= totalTargets)
        {
            EndGame(true);
        }
    }

    // La llama el arma cuando no quedan balas ni en el cargador ni en la reserva
    public void OutOfAmmo()
    {
        if (gameOver) return;
        StartCoroutine(CheckLoseAfterProjectiles());
    }

    private IEnumerator CheckLoseAfterProjectiles()
    {
        // Espera a que el último proyectil impacte o desaparezca, por si abate la última diana
        yield return new WaitUntil(() => ProjectileFPS.ActiveCount <= 0);
        yield return null;

        if (!gameOver)
        {
            EndGame(false);
        }
    }

    private void EndGame(bool won)
    {
        gameOver = true;

        // Bloquea al jugador
        playerMovement.enabled = false;
        playerWeapon.enabled = false;

        // Pausa y libera el ratón para poder pulsar el botón
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        hud.ShowEndScreen(won, destroyedTargets, totalTargets);
        Debug.Log(won ? "VICTORIA" : "DERROTA");
    }

    // Asignar al OnClick del botón "Reiniciar"
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}