using UnityEngine;
using UnityEngine.UIElements;

public class VideoPanel : MonoBehaviour
{
    private Button _playButton;
    private Button _pauseButton;
    private Button _skipButton;
    private Button _backButton;

    [SerializeField] private VideoController videoControllerRef;

    private void Awake()
    {
        VisualElement root = this.gameObject.GetComponent<UIDocument>().rootVisualElement;
        _playButton = root.Q<Button>("play");
        _pauseButton = root.Q<Button>("pause");
        _skipButton = root.Q<Button>("FastFwd");
        _backButton = root.Q<Button>("backTrack");

        _playButton.clicked += () => videoControllerRef.PlayVideo();
        _pauseButton.clicked += () => videoControllerRef.PauseVideo();
        _skipButton.clicked += () => videoControllerRef.FastForwardVideo();
        _backButton.clicked += () => videoControllerRef.BackTrackVideo();

    }
}
