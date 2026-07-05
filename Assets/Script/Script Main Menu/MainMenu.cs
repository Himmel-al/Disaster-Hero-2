using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("rpgpp_lt_scene_1.0");
    }

    public void Quit()
    {
        Application.Quit();
    }
}
