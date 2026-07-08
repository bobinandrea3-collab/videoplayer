using UnityEngine;
using UnityEngine.Video;

public class VideoController : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;

    /// <summary>
    /// Toggles the video between Play and Pause states.
    /// Attach this method to your UI Button's OnClick event.
    /// </summary>
    public void TogglePlayPause()
    {
        if (videoPlayer == null)
        {
            Debug.LogError("VideoController: No VideoPlayer assigned!");
            return;
        }

        if (videoPlayer.isPlaying)
        {
            videoPlayer.Pause();
        }
        else
        {
            videoPlayer.Play();
        }
    }
}
