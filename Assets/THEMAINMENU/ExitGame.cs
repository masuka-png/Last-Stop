using UnityEngine;

public class ExitGame : MonoBehaviour
{
    public void ExitApplication()
    {
        Application.Quit();

        // Optional: Stops play mode when testing inside the Unity Editor
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
