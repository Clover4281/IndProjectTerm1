using UnityEngine;
using UnityEngine.InputSystem;

public class FootstepsAudio : MonoBehaviour
{
    public AudioSource footSteps;
    void Update()
    {
        if (Keyboard.current.wKey.isPressed || Keyboard.current.aKey.isPressed || Keyboard.current.dKey.isPressed || Keyboard.current.sKey.isPressed) 
        {
            footSteps.enabled = true;
        }
        else 
        {
            footSteps.enabled = false;
        }
    }
}
