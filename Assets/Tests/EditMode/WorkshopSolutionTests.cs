using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace IntroToVR.Boxing.Tests
{
    /// <summary>
    /// Locks the hidden Easy / Medium / Hard .Solutions contracts against the live game.
    /// If a solution README drifts from behaviour, these fail first.
    /// </summary>
    public class WorkshopSolutionTests
    {
        [Test]
        public void Easy_SourceMarkersStillPresentForStudents()
        {
            string bootstrap = ReadProjectFile("Assets/Scripts/Solo/SoloBootstrap.cs");
            string hitCounter = ReadProjectFile("Assets/Scripts/Solo/HitCounter.cs");

            Assert.That(bootstrap, Does.Contain("TODO: student tint (Easy Part A)"));
            Assert.That(bootstrap, Does.Contain("GlassBlockMesh.CreateGlass"));
            Assert.That(hitCounter, Does.Contain("TODO: student scoreboard label (Easy Part B)"));
            Assert.That(hitCounter, Does.Contain("LIVES"));
        }

        [Test]
        public void Easy_ReferenceTintStaysReadableBright()
        {
            // Solution example: warm orange glass. Alpha and luma must stay punch-cue readable.
            var tint = new Color(1f, 0.55f, 0.35f, 0.78f);
            Assert.That(tint.a, Is.GreaterThan(0.5f));
            Assert.That((tint.r + tint.g + tint.b) / 3f, Is.GreaterThan(0.45f));
        }

        [Test]
        public void Medium_PatternSliceIsOneOverLength_ThenMissZeroesMultiplier()
        {
            // TODO: student pattern test (Medium Part A). Verified answer.
            var score = new ScoreState();
            score.BeginPattern(4);
            Assert.That(score.RegisterHit(100), Is.EqualTo(25));
            score.RegisterMiss();
            Assert.That(score.Multiplier, Is.Zero);
            Assert.That(score.PatternStep, Is.Zero);
        }

        [Test]
        public void Medium_ThrowSecondsDefaultIsHittableBand()
        {
            var go = new GameObject("throw test");
            try
            {
                BlockSpawner spawner = go.AddComponent<BlockSpawner>();
                Assert.That(spawner.throwSeconds, Is.InRange(0.7f, 1.6f));
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void Medium_GradeSummaryKeepsLetterScoreAndShares()
        {
            GradeReport grade = GradeReport.From(8, 2, 700);
            string text = grade.FormatSummary();
            Assert.That(text, Does.Contain("GRADE"));
            Assert.That(text, Does.Contain("Score"));
            Assert.That(text, Does.Contain("Hits"));
            Assert.That(text, Does.Contain("Miss"));
            Assert.That(text, Does.Contain("%"));
        }

        [Test]
        public void Hard_DefaultLivesCountdownEndsInKo()
        {
            // Works for student answers 2, 3, or 5 as long as LoseLife is unchanged.
            var score = new ScoreState();
            Assert.That(score.Lives, Is.EqualTo(ScoreState.DefaultLives));

            for (int i = 0; i < ScoreState.DefaultLives - 1; i++)
                Assert.That(score.LoseLife(), Is.False, $"life tick {i + 1}");

            Assert.That(score.LoseLife(), Is.True);
            Assert.That(score.IsDead, Is.True);
            Assert.That(score.Multiplier, Is.Zero);
        }

        [Test]
        public void Hard_ShippedGradeThresholdsMatchSolutionsReadme()
        {
            Assert.That(GradeReport.From(100, 0, 1).Letter, Is.EqualTo("SSS"));
            Assert.That(GradeReport.From(19, 1, 1).Letter, Is.EqualTo("SS")); // 0.95
            Assert.That(GradeReport.From(9, 1, 1).Letter, Is.EqualTo("S"));   // 0.90
            Assert.That(GradeReport.From(4, 1, 1).Letter, Is.EqualTo("A"));   // 0.80
            Assert.That(GradeReport.From(2, 1, 1).Letter, Is.EqualTo("B"));   // 0.666...
            Assert.That(GradeReport.From(1, 1, 1).Letter, Is.EqualTo("C"));   // 0.50
            Assert.That(GradeReport.From(2, 3, 1).Letter, Is.EqualTo("D"));   // 0.40
            Assert.That(GradeReport.From(0, 1, 1).Letter, Is.EqualTo("E"));
        }

        [Test]
        public void Hard_MissBannerAppearsOnlyAfterBrokenStreak()
        {
            Assert.That(HitCounter.MissBannerTag(0, 1), Is.EqualTo("\nSTREAK BROKEN"));
            Assert.That(HitCounter.MissBannerTag(1, 1), Is.EqualTo(string.Empty));
            Assert.That(HitCounter.MissBannerTag(0, 0), Is.EqualTo(string.Empty));
        }

        [Test]
        public void SolutionsFoldersShipVerifiedAnswerFiles()
        {
            Assert.That(File.Exists(Path.Combine(
                ProjectRoot(), "Docs/Tutorials/Easy/.Solutions/PartA_Tint.answer.cs")), Is.True);
            Assert.That(File.Exists(Path.Combine(
                ProjectRoot(), "Docs/Tutorials/Easy/.Solutions/PartB_ScoreLabel.answer.cs")), Is.True);
            Assert.That(File.Exists(Path.Combine(
                ProjectRoot(), "Docs/Tutorials/Medium/.Solutions/PartA_PatternTest.answer.cs")), Is.True);
            Assert.That(File.Exists(Path.Combine(
                ProjectRoot(), "Docs/Tutorials/Hard/.Solutions/PartA_Lives.answer.cs")), Is.True);
            Assert.That(File.Exists(Path.Combine(
                ProjectRoot(), "Docs/Tutorials/Hard/.Solutions/PartB_GradeThresholds.answer.cs")), Is.True);
            Assert.That(File.Exists(Path.Combine(
                ProjectRoot(), "Docs/Tutorials/Hard/.Solutions/PartC_MissBanner.answer.cs")), Is.True);
        }

        static string ReadProjectFile(string relativePath)
        {
            string path = Path.Combine(ProjectRoot(), relativePath);
            Assert.That(File.Exists(path), Is.True, relativePath);
            return File.ReadAllText(path);
        }

        static string ProjectRoot()
        {
            // EditMode tests run with cwd at the Unity project root.
            return Directory.GetCurrentDirectory();
        }
    }
}
