using UnityEngine;
using UnityEngine.SceneManagement;
public class Menumanage : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Stargame()
    {
        SceneManager.LoadScene("Game");
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
