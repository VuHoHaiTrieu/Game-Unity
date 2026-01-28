using UnityEngine;
using UnityEngine.Video;

public class Lab7_VideoEvents : MonoBehaviour
{
    public VideoPlayer player;
    public GameObject finishText;

    void Start()
    {
        // Ẩn UI ban đầu
        finishText.SetActive(false);

        // Đăng ký sự kiện
        player.prepareCompleted += OnPrepared;
        player.loopPointReached += OnVideoFinished;
    }

    void Update()
    {
        // Nhấn V để chạy video
        if (Input.GetKeyDown(KeyCode.V))
        {
            finishText.SetActive(false);

            player.Prepare(); // chuẩn bị video trước
        }
    }

    // Khi chuẩn bị xong → Play
    void OnPrepared(VideoPlayer vp)
    {
        Debug.Log("Video Prepared!");
        vp.Play();
    }

    // Khi video kết thúc
    void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("Video Finished!");

        // Hiện UI thông báo
        finishText.SetActive(true);
    }
}
