using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class VideoController : MonoBehaviour
{
    [SerializeField] private GameObject sourceVideoGameObject;
    [SerializeField] private VideoClip sourceVideoClip;
    [SerializeField] private Material sourceVideoMaterial;
    [SerializeField] private RenderTexture sourceRenderTexture;
    
    private VideoPlayer _sourceVideoPlayer;
    private void Awake()
    {
        // Assign material and relevant texture doing so avoids Null reference error
        this._sourceVideoPlayer = sourceVideoGameObject.GetComponent<VideoPlayer>();
        this._sourceVideoPlayer.clip = sourceVideoClip;
        this._sourceVideoPlayer.playOnAwake = false;
        this._sourceVideoPlayer.renderMode = VideoRenderMode.RenderTexture;
        this._sourceVideoPlayer.targetTexture = sourceRenderTexture;
        this.sourceVideoGameObject.GetComponent<Renderer>().material = sourceVideoMaterial;
        
    }
    
    private IEnumerator WaitForSync()
    {
        yield return null;
    }

    public void PlayVideo()
    {
        PlayVideoSeq();
    }

    private void PlayVideoSeq()
    {
        StartCoroutine(WaitForSync());
        this._sourceVideoPlayer.Play();
    }

    public void PauseVideo()
    {
        PauseVideoSeq();
    }
    
    private void PauseVideoSeq()
    {
        StartCoroutine(WaitForSync());
        this._sourceVideoPlayer.Pause();
    }

    private void SetVideoTime(double videoTime = 0)
    {
        PauseVideoSeq();
        this._sourceVideoPlayer.time = videoTime;
        PlayVideoSeq();
    }
    
    public void RestartVideo()
    {
        SetVideoTime();
    }

    private double GetVideoTime()
    {
        return this._sourceVideoPlayer.time;
    }
    
    public void FastForwardVideo(double skipTime = 5f)
    {
        SetVideoTime(GetVideoTime() + skipTime);
    }
    
    public void BackTrackVideo(double skipTime = 5f)
    {
        SetVideoTime(GetVideoTime() - skipTime);
    }
    
}
