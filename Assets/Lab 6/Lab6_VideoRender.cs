using UnityEngine;
using UnityEngine.Video;

public class Lab6_VideoRender : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            videoPlayer.Play();
            Debug.Log("Video started playing on RenderTexture!");
        }
    }
}
