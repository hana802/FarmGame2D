using UnityEngine;

namespace FarmGame2D.Interactions
{
    public enum FishingBeatJudgment
    {
        None,
        Hit,
        Miss
    }

    public sealed class FishingRhythmChallenge
    {
        public const int BeatCount = 3;
        public const int RequiredHits = 2;
        public const float FirstBeatSeconds = 1.3f;
        public const float BeatIntervalSeconds = 0.85f;

        private static readonly float[] HitWindowSeconds = { 0.16f, 0.11f, 0.07f };

        private readonly FishingBeatJudgment[] judgments = new FishingBeatJudgment[BeatCount];

        public int JudgedBeats { get; private set; }
        public int Hits { get; private set; }
        public bool IsComplete => JudgedBeats >= BeatCount;
        public bool Succeeded => IsComplete && Hits >= RequiredHits;
        private int CurrentBeatIndex => Mathf.Min(JudgedBeats, BeatCount - 1);
        public float CurrentBeatTime => BeatTime(CurrentBeatIndex);
        public float CurrentHitWindowSeconds => HitWindowSeconds[CurrentBeatIndex];

        public FishingBeatJudgment JudgmentAt(int index) => judgments[index];

        public static float BeatTime(int index) => FirstBeatSeconds + index * BeatIntervalSeconds;

        public FishingBeatJudgment Press(float elapsed)
        {
            if (IsComplete) return FishingBeatJudgment.None;

            var hit = Mathf.Abs(elapsed - CurrentBeatTime) <= CurrentHitWindowSeconds;
            judgments[JudgedBeats] = hit ? FishingBeatJudgment.Hit : FishingBeatJudgment.Miss;
            JudgedBeats++;
            if (hit) Hits++;
            return hit ? FishingBeatJudgment.Hit : FishingBeatJudgment.Miss;
        }

        public int Expire(float elapsed)
        {
            var missed = 0;
            while (!IsComplete && elapsed > CurrentBeatTime + CurrentHitWindowSeconds)
            {
                judgments[JudgedBeats] = FishingBeatJudgment.Miss;
                JudgedBeats++;
                missed++;
            }

            return missed;
        }

        public float CursorPosition(float elapsed)
        {
            return Mathf.Clamp01(0.5f + (elapsed - CurrentBeatTime) / BeatIntervalSeconds);
        }
    }
}
