using System;
using FarmGame2D.Audio;
using FarmGame2D.UI;
using UnityEngine;

namespace FarmGame2D.Interactions
{
    public sealed class FishingRhythmOverlay : MonoBehaviour
    {
        private const float WarningLeadSeconds = 0.4f;
        private const float CenterFlashSeconds = 0.085f;
        private static FishingRhythmOverlay instance;

        private readonly FishingRhythmChallenge challenge = new();
        private Action<bool> completed;
        private AudioSource audioSource;
        private AudioClip warningCue;
        private AudioClip centerCue;
        private AudioClip hitCue;
        private Font font;
        private FarmGuiSkin skin;
        private GUIStyle titleStyle;
        private GUIStyle bodyStyle;
        private GUIStyle centeredStyle;
        private float startedAt;
        private int warnedBeat = -1;
        private int flashedBeat = -1;
        private int centerFlashFrame = -1;
        private float centerFlashUntil;
        private float finishAt;
        private int lastPressFrame = -1;
        private string feedback = "찌가 가운데에 오면 누르세요";
        private bool finished;

        public static bool IsPlaying => instance != null && !instance.finished;

        public static void Play(Action<bool> onComplete)
        {
            if (IsPlaying) return;

            var host = new GameObject("Fishing Rhythm Game");
            instance = host.AddComponent<FishingRhythmOverlay>();
            instance.completed = onComplete;
            instance.startedAt = Time.unscaledTime;
        }

        public static void Cancel()
        {
            if (IsPlaying) instance.Finish(false);
        }

        private void Awake()
        {
            font = Resources.Load<Font>("Fonts/NotoSansKR-VF")
                ?? Font.CreateDynamicFontFromOSFont(new[] { "Noto Sans KR", "Malgun Gothic", "Arial" }, 18);
            skin = new FarmGuiSkin(font);
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
            audioSource.volume = 0.5f;
            warningCue = CreateCue(GameAudioCue.FishingRhythmWarning);
            centerCue = CreateCue(GameAudioCue.FishingRhythmCenter);
            hitCue = CreateCue(GameAudioCue.FishingRhythmHit);
        }

        private void Update()
        {
            if (finished) return;

            var elapsed = Time.unscaledTime - startedAt;
            if (challenge.IsComplete)
            {
                if (elapsed >= finishAt) Finish(challenge.Succeeded);
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Finish(false);
                return;
            }

            UpdateTimingCues(elapsed);
            if (Input.GetKeyDown(KeyCode.Space)) Press(elapsed);
            if (challenge.IsComplete) return;

            if (challenge.Expire(elapsed) > 0) feedback = "박자를 놓쳤어요";
            if (challenge.IsComplete) FinishAfterFeedback(elapsed);
        }

        private void UpdateTimingCues(float elapsed)
        {
            var beat = challenge.JudgedBeats;
            var timeToCenter = challenge.CurrentBeatTime - elapsed;
            if (timeToCenter <= 0f)
            {
                if (flashedBeat == beat || timeToCenter < -challenge.CurrentHitWindowSeconds) return;

                flashedBeat = beat;
                centerFlashFrame = Time.frameCount;
                centerFlashUntil = elapsed + CenterFlashSeconds;
                audioSource.PlayOneShot(centerCue);
                return;
            }

            if (warnedBeat == beat || timeToCenter > WarningLeadSeconds) return;

            warnedBeat = beat;
            audioSource.PlayOneShot(warningCue);
        }

        private void Press(float elapsed)
        {
            if (challenge.IsComplete || lastPressFrame == Time.frameCount) return;
            lastPressFrame = Time.frameCount;

            var judgment = challenge.Press(elapsed);
            if (judgment == FishingBeatJudgment.None) return;

            feedback = judgment == FishingBeatJudgment.Hit ? "좋아요!" : "박자를 놓쳤어요";
            if (judgment == FishingBeatJudgment.Hit) audioSource.PlayOneShot(hitCue);
            if (challenge.IsComplete)
                FinishAfterFeedback(elapsed, judgment == FishingBeatJudgment.Hit ? hitCue.length : 0f);
        }

        private void FinishAfterFeedback(float elapsed, float audioSeconds = 0f)
        {
            finishAt = Mathf.Max(centerFlashUntil, elapsed + audioSeconds);
            if (elapsed >= finishAt) Finish(challenge.Succeeded);
        }

        private void Finish(bool caught)
        {
            if (finished) return;

            finished = true;
            instance = null;
            completed?.Invoke(caught);
            completed = null;
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            if (warningCue != null) Destroy(warningCue);
            if (centerCue != null) Destroy(centerCue);
            if (hitCue != null) Destroy(hitCue);
            if (finished) return;

            finished = true;
            instance = null;
            completed?.Invoke(false);
            completed = null;
        }

        private void OnGUI()
        {
            if (finished) return;

            EnsureStyles();
            var oldDepth = GUI.depth;
            var oldMatrix = GUI.matrix;
            var oldColor = GUI.color;
            try
            {
                GUI.depth = -120;
                var viewport = HudLayout.CalculateViewport(Screen.width, Screen.height);
                GUI.matrix = Matrix4x4.TRS(new Vector3(viewport.OffsetX, viewport.OffsetY, 0f),
                    Quaternion.identity, new Vector3(viewport.Scale, viewport.Scale, 1f));

                GUI.color = new Color(0.08f, 0.12f, 0.12f, 0.62f);
                GUI.DrawTexture(new Rect(0f, 0f, HudLayout.ReferenceWidth, HudLayout.ReferenceHeight), Texture2D.whiteTexture);
                GUI.color = Color.white;

                var panel = new Rect(290f, 186f, 700f, 346f);
                skin.DrawPixelPanel(panel, new Color32(249, 231, 194, 255), new Color32(91, 65, 42, 255));
                GUI.Label(new Rect(panel.x + 30f, panel.y + 23f, panel.width - 60f, 45f),
                    "입질! 박자를 맞춰요", titleStyle);
                GUI.Label(new Rect(panel.x + 30f, panel.y + 74f, panel.width - 60f, 30f),
                    "가운데 표시가 겹칠 때 Space 또는 버튼을 누르세요", bodyStyle);

                DrawBeatMarkers(panel);
                DrawTimingBar(panel, Time.unscaledTime - startedAt);
                GUI.Label(new Rect(panel.x + 30f, panel.y + 245f, panel.width - 60f, 28f),
                    $"{feedback}   ·   성공 {challenge.Hits}/{FishingRhythmChallenge.RequiredHits}", centeredStyle);
                if (skin.DrawButton(new Rect(panel.center.x - 105f, panel.y + 287f, 210f, 42f), "박자 맞히기"))
                    Press(Time.unscaledTime - startedAt);
            }
            finally
            {
                GUI.color = oldColor;
                GUI.matrix = oldMatrix;
                GUI.depth = oldDepth;
            }
        }

        private void DrawBeatMarkers(Rect panel)
        {
            for (var index = 0; index < FishingRhythmChallenge.BeatCount; index++)
            {
                var rect = new Rect(panel.center.x - 62f + index * 48f, panel.y + 112f, 32f, 32f);
                var color = challenge.JudgmentAt(index) switch
                {
                    FishingBeatJudgment.Hit => new Color32(93, 145, 103, 255),
                    FishingBeatJudgment.Miss => new Color32(178, 139, 110, 255),
                    _ => new Color32(222, 204, 166, 255)
                };
                FarmGuiSkin.DrawSolid(rect, color);
                GUI.Label(rect, (index + 1).ToString(), centeredStyle);
            }
        }

        private void DrawTimingBar(Rect panel, float elapsed)
        {
            var bar = new Rect(panel.x + 75f, panel.y + 170f, panel.width - 150f, 42f);
            FarmGuiSkin.DrawSolid(bar, new Color32(104, 105, 84, 255));
            var zoneWidth = bar.width * challenge.CurrentHitWindowSeconds * 2f
                            / FishingRhythmChallenge.BeatIntervalSeconds;
            var zoneColor = elapsed < centerFlashUntil ? new Color32(176, 221, 143, 255) : new Color32(113, 169, 117, 255);
            FarmGuiSkin.DrawSolid(new Rect(bar.center.x - zoneWidth * 0.5f, bar.y, zoneWidth, bar.height), zoneColor);
            var cursorPosition = centerFlashFrame == Time.frameCount ? 0.5f : challenge.CursorPosition(elapsed);
            var markerX = bar.x + bar.width * cursorPosition;
            FarmGuiSkin.DrawSolid(new Rect(markerX - 5f, bar.y - 8f, 10f, bar.height + 16f),
                new Color32(250, 228, 162, 255));
        }

        private void EnsureStyles()
        {
            if (titleStyle != null) return;

            titleStyle = new GUIStyle(GUI.skin.label)
            {
                font = font, fontSize = 30, fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = new Color32(76, 56, 42, 255) }
            };
            bodyStyle = new GUIStyle(titleStyle) { fontSize = 18, fontStyle = FontStyle.Normal };
            centeredStyle = new GUIStyle(bodyStyle) { fontSize = 20 };
        }

        private static AudioClip CreateCue(GameAudioCue cue)
        {
            var samples = ProceduralFarmAudio.GenerateCueSamples(cue);
            var clip = AudioClip.Create(cue.ToString(), samples.Length, 1, ProceduralFarmAudio.SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
