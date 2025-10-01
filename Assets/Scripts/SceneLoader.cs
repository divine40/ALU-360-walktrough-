using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // parameterless and public so Unity's OnClick() can show it
    public void LoadLeadershipCentre()
    {
        SceneManager.LoadScene("Leadership Centre Downstairs");
    }
}
