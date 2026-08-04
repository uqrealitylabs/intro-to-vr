using NUnit.Framework;
using UnityEngine;

namespace IntroToVR.Boxing.Tests
{
    /// <summary>
    /// Locks the filled seams on the done branch. These should match
    /// Docs/Tutorials/*/.Solutions answer files.
    /// </summary>
    public class DoneBehaviourTests
    {
        [Test]
        public void Easy_TintMatchesSolutionsAnswer()
        {
            string bootstrap = Read("Assets/Scripts/Solo/SoloBootstrap.cs");
            Assert.That(bootstrap, Does.Contain("new Color(1f, 0.55f, 0.35f, 0.78f)"));
        }

        [Test]
        public void Easy_ScoreLabelUsesRing()
        {
            string hitCounter = Read("Assets/Scripts/Solo/HitCounter.cs");
            Assert.That(hitCounter, Does.Contain("RING"));
            Assert.That(hitCounter, Does.Contain("LIVES"));
        }

        [Test]
        public void Medium_PatternTestIsFilled()
        {
            string tests = Read("Assets/Tests/EditMode/BoxingCoreTests.cs");
            Assert.That(tests, Does.Contain("TemplatePatternSliceAndMissZeroesMultiplier"));
            Assert.That(tests, Does.Not.Contain("Assert.Inconclusive"));
        }

        [Test]
        public void Medium_ThrowSecondsMatchesSolutions()
        {
            string spawner = Read("Assets/Scripts/Solo/BlockSpawner.cs");
            Assert.That(spawner, Does.Contain("m_ThrowSeconds = 1.15f"));
        }

        [Test]
        public void Medium_GradeSummaryIncludesScoreAndShares()
        {
            GradeReport grade = GradeReport.From(9, 1, 900);
            string summary = grade.FormatSummary();
            Assert.That(summary, Does.Contain("GRADE S"));
            Assert.That(summary, Does.Contain("Score"));
            Assert.That(summary, Does.Contain("Hits"));
            Assert.That(summary, Does.Contain("Miss"));
        }

        [Test]
        public void Hard_DefaultLivesIsFive()
        {
            Assert.That(ScoreState.DefaultLives, Is.EqualTo(5));
        }

        [Test]
        public void Hard_MissBannerShowsAfterBrokenStreak()
        {
            Assert.That(HitCounter.MissBannerTag(0, 1), Is.EqualTo("\nSTREAK BROKEN"));
            Assert.That(HitCounter.MissBannerTag(2, 1), Is.EqualTo(string.Empty));
            Assert.That(HitCounter.MissBannerTag(0, 0), Is.EqualTo(string.Empty));
        }

        static string Read(string relativePath)
        {
            string path = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), relativePath);
            Assert.That(System.IO.File.Exists(path), Is.True, relativePath);
            return System.IO.File.ReadAllText(path);
        }
    }
}
