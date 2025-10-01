using UnityEngine;
using UnityEngine.SceneManagement;

public class EndMenuHandler : MonoBehaviour
{
    [Header("Set in Inspector")]
    public string restartSceneName = "LeadershipCentreDownstairs"; // exact scene name

    // Called by Restart button
    public void OnRestartPressed()
    {
        // load immediately; replace with fade path if you have FadeManager
        SceneManager.LoadScene(restartSceneName);
    }

    // Called by Quit button
    public void OnQuitPressed()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // stops Play mode in Editor
#else
        Application.Quit(); // quits the built player
#endif
    }
}
