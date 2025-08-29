using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Add this for scene management

public class PauseMenu : MonoBehaviour
{
    public DragControll dragControll; // رفرنس به توپ
    public DragControll2 dragControll2;
    public void OnAgainButton()
    {

        if (dragControll != null)
            dragControll.ResetGame();
        else if (dragControll2 != null)
            dragControll2.ResetGame();

        gameObject.SetActive(false);
    }

    public void OnQuitButton()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
