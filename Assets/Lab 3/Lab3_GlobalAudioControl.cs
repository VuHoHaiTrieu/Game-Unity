using UnityEngine;

public class Lab3_GlobalAudioControl : MonoBehaviour
{
    private bool isMuted = false;
    private bool isPaused = false;

    void Start()
    {
        Debug.Log("Lab3 Global Audio Control Started!");
    }

    void Update()
    {
        // Nhấn M để Mute/Unmute
        if (Input.GetKeyDown(KeyCode.M))
        {
            isMuted = !isMuted;

            AudioListener.volume = isMuted ? 0f : 1f;

            Debug.Log("🔇 Mute Toggle: " + isMuted);
        }

        // Nhấn P để Pause/Resume toàn bộ audio
        if (Input.GetKeyDown(KeyCode.P))
        {
            isPaused = !isPaused;

            AudioListener.pause = isPaused;

            Debug.Log("⏸ Pause Toggle: " + isPaused);
        }
    }
}
