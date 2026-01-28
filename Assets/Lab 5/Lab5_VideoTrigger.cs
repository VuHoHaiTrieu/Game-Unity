using UnityEngine;
using UnityEngine.Video;
using UnityEngine.InputSystem;

public class Lab5_VideoTrigger : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    void Start()
    {
        Debug.Log("Lab 5 Ready - Press V to Play Video");
    }

    void Update()
    {
        if (Keyboard.current.vKey.wasPressedThisFrame)
        {
            videoPlayer.Play();
            Debug.Log("Video Playing...");
        }
    }
}
