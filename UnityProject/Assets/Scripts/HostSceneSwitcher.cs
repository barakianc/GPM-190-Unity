using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>Lets a built player reach every sample scene. Belongs to this host project, not the starter package.</summary>
public class HostSceneSwitcher : MonoBehaviour
{
    private static readonly Key[] SceneKeys = { Key.Digit1, Key.Digit2, Key.Digit3 };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Create()
    {
        if (!Application.isEditor)
        {
            DontDestroyOnLoad(new GameObject(nameof(HostSceneSwitcher), typeof(HostSceneSwitcher)));
        }
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        for (var index = 0; index < SceneKeys.Length && index < SceneManager.sceneCountInBuildSettings; index++)
        {
            if (keyboard[SceneKeys[index]].wasPressedThisFrame)
            {
                SceneManager.LoadScene(index);
            }
        }

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            Application.Quit();
        }
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(12f, Screen.height - 32f, 500f, 24f), "1: 2D gym | 2: 3D gym | 3: Sandbox | Esc: Quit");
    }
}
