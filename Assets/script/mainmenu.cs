using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public AudioSource clickSound;
    // Function to start the game and load the next scene
    public void StartGame()
    {
        // Assuming the next scene is the next in the build order
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        clickSound.Play();
        SceneManager.LoadScene(nextSceneIndex);
    }

    // Function to quit the game
    public void QuitGame()
    {
        // If running in the Unity editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // If running in a standalone build
        clickSound.Play();
        Application.Quit();
#endif
    }
}