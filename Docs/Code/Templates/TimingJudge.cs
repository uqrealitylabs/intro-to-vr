using System;

namespace IntroToVR.Boxing.Workshop
{
    public enum TimingGrade
    {
        Miss,
        Good,
        Great,
        Perfect,
    }

    public readonly struct TimingResult
    {
        public TimingResult(TimingGrade grade, int points)
        {
            Grade = grade;
            Points = points;
        }

        public TimingGrade Grade { get; }

        public int Points { get; }
    }

    public static class TimingJudge
    {
        public static TimingResult Judge(double errorSeconds)
        {
            double error = Math.Abs(errorSeconds);

            // TODO: <= 0.05 seconds is Perfect for 115 points.
            // TODO: <= 0.10 seconds is Great for 100 points.
            // TODO: <= 0.15 seconds is Good for 70 points.
            // TODO: everything else is Miss for 0 points.
            throw new NotImplementedException();
        }
    }
}
