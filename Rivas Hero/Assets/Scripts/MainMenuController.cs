using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class MainMenuController : MonoBehaviour
{
    public void OnAnyButton(InputValue value)
    {
        if (value.isPressed)
        {
            SceneManager.LoadScene("Level01");
        }
    }
}