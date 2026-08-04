using NUnit.Framework;

namespace IntroToVR.Boxing.Workshop
{
    public class TimingJudgeTests
    {
        [TestCase(0.00, TimingGrade.Perfect, 115)]
        [TestCase(0.05, TimingGrade.Perfect, 115)]
        [TestCase(-0.05, TimingGrade.Perfect, 115)]
        [TestCase(0.10, TimingGrade.Great, 100)]
        [TestCase(0.15, TimingGrade.Good, 70)]
        [TestCase(0.1501, TimingGrade.Miss, 0)]
        public void JudgeUsesDocumentedBoundaries(double error, TimingGrade grade, int points)
        {
            TimingResult result = TimingJudge.Judge(error);

            Assert.That(result.Grade, Is.EqualTo(grade));
            Assert.That(result.Points, Is.EqualTo(points));
        }
    }
}
