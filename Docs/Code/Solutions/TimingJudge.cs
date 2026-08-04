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
            if (error <= 0.05)
                return new TimingResult(TimingGrade.Perfect, 115);
            if (error <= 0.10)
                return new TimingResult(TimingGrade.Great, 100);
            if (error <= 0.15)
                return new TimingResult(TimingGrade.Good, 70);
            return new TimingResult(TimingGrade.Miss, 0);
        }
    }
}
