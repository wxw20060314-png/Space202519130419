using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace myscripts.ui
{
    [RequireComponent(typeof(VideoPlayer), typeof(RawImage))]
    public sealed class VideoController : MonoBehaviour
    {
        public VideoPlayer videoPlayer;
        public Button playButton;
        public Slider progressSlider;
        public TMP_Text timeText;
        public TMP_Dropdown speedDropdown;

        private static readonly float[] Rates = { 0.5f, 1f, 1.5f, 2f };
        private TMP_Text label;
        private bool playing, seeking, ended;
        private int lastSecond = -1;

        private void Awake()
        {
            label = playButton.GetComponentInChildren<TMP_Text>();
            playButton.onClick.AddListener(TogglePlay);
            progressSlider.onValueChanged.AddListener(Seek);
            speedDropdown.onValueChanged.AddListener(SetSpeed);
        }

        private void OnEnable()
        {
            videoPlayer.prepareCompleted += Ready;
            videoPlayer.loopPointReached += Finished;
            videoPlayer.seekCompleted += SeekCompleted;
            videoPlayer.errorReceived += Failed;
            ResetControls();
            FitVideo();
            videoPlayer.Prepare();
        }

        private void OnDisable()
        {
            videoPlayer.prepareCompleted -= Ready;
            videoPlayer.loopPointReached -= Finished;
            videoPlayer.seekCompleted -= SeekCompleted;
            videoPlayer.errorReceived -= Failed;
            videoPlayer.Stop();
        }

        private void ResetControls()
        {
            playing = seeking = ended = false;
            playButton.interactable = progressSlider.interactable = speedDropdown.interactable = false;
            progressSlider.SetValueWithoutNotify(0);
            label.text = "Play";
            lastSecond = -1;
            timeText.text = "00:00 / --:--";
        }

        private void Ready(VideoPlayer player)
        {
            playButton.interactable = true;
            progressSlider.interactable = player.canSetTime && player.length > 0;
            speedDropdown.interactable = player.canSetPlaybackSpeed;
            SetSpeed(speedDropdown.value);
            TogglePlay();
        }

        private void Failed(VideoPlayer player, string message)
        {
            ResetControls();
            timeText.text = "Video error";
            Debug.LogError(message, this);
        }

        private void TogglePlay()
        {
            if (playing) videoPlayer.Pause();
            else
            {
                if (ended) videoPlayer.time = 0;
                ended = false;
                videoPlayer.Play();
            }
            playing = !playing;
            label.text = playing ? "Pause" : "Play";
        }

        private void Finished(VideoPlayer player)
        {
            playing = seeking = false;
            ended = true;
            label.text = "Replay";
            progressSlider.SetValueWithoutNotify(1);
            DisplayTime(player.length);
        }

        private void SetSpeed(int index)
        {
            if (videoPlayer.canSetPlaybackSpeed)
                videoPlayer.playbackSpeed = Rates[index];
        }

        private void Seek(float value)
        {
            if (!progressSlider.interactable) return;
            ended = false;
            seeking = true;
            if (!playing) label.text = "Play";
            DisplayTime(value * videoPlayer.length);
            videoPlayer.time = value * videoPlayer.length;
        }

        private void SeekCompleted(VideoPlayer player) => seeking = false;

        private void Update()
        {
            if (seeking || ended || !videoPlayer.isPrepared || videoPlayer.length <= 0) return;
            progressSlider.SetValueWithoutNotify((float)(videoPlayer.time / videoPlayer.length));
            DisplayTime(videoPlayer.time);
        }

        private void DisplayTime(double time)
        {
            int second = Mathf.Max(0, (int)time);
            if (second == lastSecond) return;
            lastSecond = second;
            int total = (int)videoPlayer.length;
            timeText.text = $"{second / 60:00}:{second % 60:00} / {total / 60:00}:{total % 60:00}";
        }

        private void OnRectTransformDimensionsChange()
        {
            if (isActiveAndEnabled) FitVideo();
        }

        private void FitVideo()
        {
            var image = GetComponent<RawImage>();
            var size = image.rectTransform.rect.size;
            if (!image.texture || size.x <= 0 || size.y <= 0) return;
            float ratio = size.x * image.texture.height / (size.y * image.texture.width);
            float w = Mathf.Min(1, ratio), h = Mathf.Min(1, 1 / ratio);
            image.uvRect = new Rect((1 - w) / 2, (1 - h) / 2, w, h);
        }
    }
}
