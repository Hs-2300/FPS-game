using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSceneNavigator : MonoBehaviour
{
    public void OpenInside()
    {
        SceneManager.LoadScene("Inside");
    }

    public void OpenOutside()
    {
        SceneManager.LoadScene("Outside");
    }
}
