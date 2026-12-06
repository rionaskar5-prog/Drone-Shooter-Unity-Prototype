using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject drone;
    [SerializeField] private GameObject gameOverText;   // optional UI object

    private bool gameOver;

    private void Update()
    {
        if (!gameOver && drone == null)
        {
            gameOver = true;
            if (gameOverText != null) gameOverText.SetActive(true);
        }

        if (gameOver && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}