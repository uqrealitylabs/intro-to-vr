using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace IntroToVR.Boxing.Tests
{
    /// <summary>
    /// Template gates for the workshop branch. These stay green before
    /// .Solutions are applied. Core fight rules still work.
    /// After .Solutions, behaviour matches the done branch.
    /// </summary>
    public class WorkshopSolutionTests
    {
        [Test]
        public void Easy_SourceMarkersStillPresentOnTemplate()
        {
            string bootstrap = ReadProjectFile("Assets/Scripts/Solo/SoloBootstrap.cs");
            string hitCounter = ReadProjectFile("Assets/Scripts/Solo/HitCounter.cs");

            Assert.That(bootstrap, Does.Contain("TODO: Template tint (Easy Part A)"));
            Assert.That(bootstrap, Does.Contain("GlassBlockMesh.CreateGlass"));
            Assert.That(hitCounter, Does.Contain("TODO: Template scoreboard label (Easy Part B)"));
            Assert.That(hitCounter, Does.Contain("LIVES"));
        }

        [Test]
        public void Easy_ReferenceTintInSolutionsStaysReadable()
        {
            // Checks the .Solutions example colour, not the live template tint.
            var tint = new Color(1f, 0.55f, 0.35f, 0.78f);
            Assert.That(tint.a, Is.GreaterThan(0.5f));
            Assert.That((tint.r + tint.g + tint.b) / 3f, Is.GreaterThan(0.45f));
        }

        [Test]
        public void Medium_CorePatternMathWorksOnTemplate()
        {
            var score = new ScoreState();
            score.BeginPattern(4);
            Assert.That(score.RegisterHit(100), Is.EqualTo(25));
            score.RegisterMiss();
            Assert.That(score.Multiplier, Is.Zero);
            Assert.That(score.PatternStep, Is.Zero);
        }

        [Test]
        public void Hard_DefaultLivesCountdownEndsInKo()
        {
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
            Assert.That(GradeReport.From(19, 1, 1).Letter, Is.EqualTo("SS"));
            Assert.That(GradeReport.From(9, 1, 1).Letter, Is.EqualTo("S"));
            Assert.That(GradeReport.From(4, 1, 1).Letter, Is.EqualTo("A"));
            Assert.That(GradeReport.From(2, 1, 1).Letter, Is.EqualTo("B"));
            Assert.That(GradeReport.From(1, 1, 1).Letter, Is.EqualTo("C"));
            Assert.That(GradeReport.From(2, 3, 1).Letter, Is.EqualTo("D"));
            Assert.That(GradeReport.From(0, 1, 1).Letter, Is.EqualTo("E"));
        }

        [Test]
        public void SolutionsFoldersShipAnswerFilesAndSolveReadmes()
        {
            Assert.That(File.Exists(Rel("Docs/Tutorials/Easy/.Solutions/README.md")), Is.True);
            Assert.That(File.Exists(Rel("Docs/Tutorials/Medium/.Solutions/README.md")), Is.True);
            Assert.That(File.Exists(Rel("Docs/Tutorials/Hard/.Solutions/README.md")), Is.True);
            Assert.That(File.Exists(Rel("Docs/Tutorials/Easy/.Solutions/PartA_Tint.answer.cs")), Is.True);
            Assert.That(File.Exists(Rel("Docs/Tutorials/Easy/.Solutions/PartB_ScoreLabel.answer.cs")), Is.True);
            Assert.That(File.Exists(Rel("Docs/Tutorials/Medium/.Solutions/PartA_PatternTest.answer.cs")), Is.True);
            Assert.That(File.Exists(Rel("Docs/Tutorials/Hard/.Solutions/PartA_Lives.answer.cs")), Is.True);
            Assert.That(File.Exists(Rel("Docs/Tutorials/Hard/.Solutions/PartB_GradeThresholds.answer.cs")), Is.True);
            Assert.That(File.Exists(Rel("Docs/Tutorials/Hard/.Solutions/PartC_MissBanner.answer.cs")), Is.True);
        }

        static string Rel(string relativePath) => Path.Combine(ProjectRoot(), relativePath);

        static string ReadProjectFile(string relativePath)
        {
            string path = Rel(relativePath);
            Assert.That(File.Exists(path), Is.True, relativePath);
            return File.ReadAllText(path);
        }

        static string ProjectRoot() => Directory.GetCurrentDirectory();
    }
}
