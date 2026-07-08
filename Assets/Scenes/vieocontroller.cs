using UnityEngine;
using UnityEngine.UI; // Required for handling the Scrollbar component
using UnityEngine.Video;

public class VideoController : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;

    [Header("Speed Settings")]
    [SerializeField] private float minSpeed = 0.5f;
    [SerializeField] private float maxSpeed = 2.0f;

    /// <summary>
    /// Toggles the video between Play and Pause states.
    /// </summary>
    public void TogglePlayPause()
    {
        if (videoPlayer == null) return;

        if (videoPlayer.isPlaying)
            videoPlayer.Pause();
        else
            videoPlayer.Play();
    }

    /// <summary>
    /// Adjusts the video playback speed based on a 0 to 1 slider/scrollbar value.
    /// Attach this to the Scrollbar's OnValueChanged event.
    /// </summary>
    /// <param name="scrollbarValue">Automatically passed by the UI Scrollbar (0.0 to 1.0)</param>
    public void AdjustSpeed(float scrollbarValue)
    {
        if (videoPlayer == null) return;

        // Linearly interpolate between 0.5 and 2.0 based on the scrollbar value (0 to 1)
        float targetSpeed = Mathf.Lerp(minSpeed, maxSpeed, scrollbarValue);

        videoPlayer.playbackSpeed = targetSpeed;
    }
}