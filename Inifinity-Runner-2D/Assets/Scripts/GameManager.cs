using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] private GameObject gameoverPanel;
    [SerializeField] private Player player;

    private void Start()
    {
        instance = this;
        Time.timeScale = 1;
    }

    public void ShowGameOver()
    {
        gameoverPanel.SetActive(true);
        Time.timeScale = 0;
    }


    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }

    //--------------------------------- MOBILE INPUTS ----------------------------------------------------
    public void OnShoot()
    {
        player.FireMobile();
    }

    public void OnJump()
    {
        player.JumpMobile();
    }

}
