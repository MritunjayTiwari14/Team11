using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
public class GameOverScreen : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI pointsText;

    public void Setup(int score)
    {  
       gameObject.SetActive(true);
       pointsText.text = score.ToString() + " Points";
       Time.timeScale = 0f;
       Cursor.lockState = CursorLockMode.None;
       Cursor.visible = true;
    }

    public void RestartButton() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
