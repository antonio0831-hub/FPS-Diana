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
        totalTargets = FindObjectsByType<PracticeTargetFPS>(FindObjectsSortMode.None).Length;
        destroyedTargets = 0;
        hud.UpdateTargets(destroyedTargets, totalTargets);
    }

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

    public void OutOfAmmo()
    {
        if (gameOver) return;
        StartCoroutine(CheckLoseAfterProjectiles());
    }

    private IEnumerator CheckLoseAfterProjectiles()
    {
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
        playerMovement.enabled = false;
        playerWeapon.enabled = false;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        hud.ShowEndScreen(won, destroyedTargets, totalTargets);
        Debug.Log(won ? "VICTORIA" : "DERROTA");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}