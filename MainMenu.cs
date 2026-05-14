using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public GameObject settingsPanel;

    public Slider volumeSlider;

    void Start()
    {
        AudioListener.volume = volumeSlider.value;
    }

    public void PlayGame()
    {
        Time.timeScale = 1;

        SceneManager.LoadScene("SampleScene");
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    public void ChangeVolume()
    {
        AudioListener.volume = volumeSlider.value;
    }

    public void ExitGame()
    {
        Application.Quit();

        Debug.Log("EXIT GAME");
    }
}