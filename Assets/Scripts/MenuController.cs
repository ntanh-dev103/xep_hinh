using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    [SerializeField] private string mainSceneName = "MainScene";

    public void PlayGame()
    {
        Debug.Log("Đã bấm nút CHƠI");
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainSceneName);
    }

    public void OpenSettings()
    {
        Debug.Log("Đã bấm nút CÀI ĐẶT");
    }

    public void ExitGame()
    {
        Debug.Log("Đã bấm nút THOÁT");
        Application.Quit();
    }
}