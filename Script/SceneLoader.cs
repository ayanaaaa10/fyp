using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadScenebyName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void LoadSceneHomePage()
    {
        LoadScenebyName("Scenes/Main");
    }

    public void LoadSceneGamePage()
    {
        LoadScenebyName("Scenes/Permainan");
    }

    public void LoadScenSpacePage()
    {
        LoadScenebyName("Scenes/Modul1");
    }

    public void LoadSceneEjaanPage()
    {
        LoadScenebyName("Scenes/PuzzleWord");
    }

    public void LoadSceneKuizPage()
    {
        LoadScenebyName("Scenes/Kuiz");
    }

    public void LoadSceneBumiInfoPage()
    {
        LoadScenebyName("Scenes/ModulInfo");
    }

    public void LoadSceneVideoPage()
    {
        LoadScenebyName("Scenes/VideoPage");
    }
    public void LoadSceneVideo1Page()
    {
        LoadScenebyName("Scenes/Tutorial");
    }

    public void LoadSceneVideo2Page()
    {
        LoadScenebyName("Scenes/Video2");
    }

    public void LoadSceneVideo3Page()
    {
        LoadScenebyName("Scenes/Video3");
    }

    public void LoadSceneARPage()
    {
        LoadScenebyName("Scenes/ARplanet");
    }

    public void LoadSceneStartEjaan()
    {
        LoadScenebyName("Scenes/StartPuzzle");
    }

    public void LoadSceneStartKuiz()
    {
        LoadScenebyName("Scenes/StartKuiz");
    }
}
