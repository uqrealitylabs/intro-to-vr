using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace IntroToVR.Boxing.Tests
{
    public class BoxingCoreTests
    {
        [Test]
        public void CatalogContainsTenPlayableCombos()
        {
            Assert.That(BoxingCatalog.Combos.Count, Is.EqualTo(10));
            foreach (BoxingCombo combo in BoxingCatalog.Combos)
                Assert.That(combo.Cues, Is.Not.Empty, combo.Name);
        }

        [Test]
        public void BoxerMovesAreNamedPackagesWithDamage()
        {
            Assert.That(BoxingCatalog.BoxerMoves.Count, Is.GreaterThanOrEqualTo(8));
            foreach (BoxerMove move in BoxingCatalog.BoxerMoves)
            {
                Assert.That(move.Cues, Is.Not.Empty, move.Name);
                Assert.That(move.DamageMultiplier, Is.GreaterThan(0f), move.Name);
                Assert.That(BoxingCatalog.DamageMultiplierFor(move.Name), Is.EqualTo(move.DamageMultiplier));
            }
        }

        [Test]
        public void BoxerMoveSequenceIsDeterministic()
        {
            var first = new PunchSequenceGenerator(77, useBoxerMoves: true);
            var second = new PunchSequenceGenerator(77, useBoxerMoves: true);
            for (int i = 0; i < 40; i++)
                Assert.That(first.Next(), Is.EqualTo(second.Next()), $"Cue {i}");
        }

        [Test]
        public void SameSeedProducesSameSequence()
        {
            var first = new PunchSequenceGenerator(2026);
            var second = new PunchSequenceGenerator(2026);

            for (int index = 0; index < 100; index++)
                Assert.That(first.Next(), Is.EqualTo(second.Next()), $"Cue {index}");
        }

        [TestCase(-1f, 0f, 0f, ContactFace.Left)]
        [TestCase(1f, 0f, 0f, ContactFace.Right)]
        [TestCase(0f, -1f, 0f, ContactFace.Bottom)]
        [TestCase(0f, 1f, 0f, ContactFace.Top)]
        [TestCase(0f, 0f, -1f, ContactFace.Front)]
        [TestCase(0f, 0f, 1f, ContactFace.Back)]
        public void ContactFaceUsesFirstDominantSide(float x, float y, float z, ContactFace expected)
        {
            Assert.That(ContactFaceClassifier.Classify(x, y, z), Is.EqualTo(expected));
        }

        [Test]
        public void HitRulesMatchSymbolContract()
        {
            var jab = new PunchCue(HandSide.Left, PunchType.Jab);
            Assert.That(jab.AcceptsHit(HandSide.Left, PunchType.Jab), Is.True);
            Assert.That(jab.AcceptsHit(HandSide.Right, PunchType.Jab), Is.True);
            Assert.That(jab.AcceptsHit(HandSide.Left, PunchType.Hook), Is.False);

            var leftHook = new PunchCue(HandSide.Left, PunchType.Hook);
            Assert.That(leftHook.AcceptsHit(HandSide.Left, PunchType.Hook), Is.True);
            Assert.That(leftHook.AcceptsHit(HandSide.Right, PunchType.Hook), Is.False);

            var rightHook = new PunchCue(HandSide.Right, PunchType.Hook);
            Assert.That(rightHook.AcceptsHit(HandSide.Right, PunchType.Hook), Is.True);
            Assert.That(rightHook.AcceptsHit(HandSide.Left, PunchType.Hook), Is.False);

            var upper = new PunchCue(HandSide.Right, PunchType.Uppercut);
            Assert.That(upper.AcceptsHit(HandSide.Left, PunchType.Uppercut, upwardMotion: true), Is.True);
            Assert.That(upper.AcceptsHit(HandSide.Right, PunchType.Uppercut, upwardMotion: false), Is.False);
        }

        [Test]
        public void LeftHookRequiresLeftHandOnLeftFace()
        {
            var cue = new PunchCue(HandSide.Left, PunchType.Hook);

            Assert.That(cue.AcceptsVrContact(HandSide.Left, ContactFace.Left), Is.True);
            Assert.That(cue.AcceptsVrContact(HandSide.Right, ContactFace.Left), Is.False);
            Assert.That(cue.AcceptsVrContact(HandSide.Left, ContactFace.Right), Is.False);
            Assert.That(cue.AcceptsVrContact(HandSide.Left, ContactFace.Front), Is.False);
        }

        [TestCase(0f, 0f, -2f, ContactFace.Front)]
        [TestCase(-2f, 0f, 0f, ContactFace.Left)]
        [TestCase(0f, -2f, 0f, ContactFace.Bottom)]
        public void DeepOverlapUsesTheEntryPath(float x, float y, float z, ContactFace expected)
        {
            var block = new GameObject("Block test");
            var gloveObject = new GameObject("Glove test");
            try
            {
                block.AddComponent<BoxCollider>();
                BlockHitDetector detector = block.AddComponent<BlockHitDetector>();

                gloveObject.transform.position = new Vector3(x, y, z);
                SphereCollider gloveCollider = gloveObject.AddComponent<SphereCollider>();
                PunchGlove glove = gloveObject.AddComponent<PunchGlove>();
                glove.Configure(HandSide.Left);
                gloveObject.transform.position = Vector3.zero;

                Assert.That(detector.ClassifyContact(gloveCollider, glove), Is.EqualTo(expected));
            }
            finally
            {
                Object.DestroyImmediate(gloveObject);
                Object.DestroyImmediate(block);
            }
        }

        [Test]
        public void DesktopPunchRejectsBlocksOutsideReach()
        {
            var block = new GameObject("Distant block test");
            try
            {
                block.transform.position = new Vector3(0f, 0f, 2f);
                block.AddComponent<BoxCollider>();
                block.AddComponent<BlockHitDetector>();

                Assert.That(BlockHitDetector.TryDesktopPunch(
                    HandSide.Left, PunchType.Jab, Vector3.zero, 1.25f), Is.False);
            }
            finally
            {
                Object.DestroyImmediate(block);
            }
        }

        [Test]
        public void ComboMultiplierIncreasesAndMissResetsIt()
        {
            var score = new ScoreState();
            score.BeginPattern(1);

            for (int hit = 1; hit <= 31; hit++)
            {
                int points = score.RegisterHit();
                int expected = hit <= 10 ? 100 : hit <= 20 ? 200 : hit <= 30 ? 300 : 400;
                Assert.That(points, Is.EqualTo(expected), $"Hit {hit}");
            }

            score.RegisterMiss();

            Assert.That(score.Combo, Is.Zero);
            Assert.That(score.Multiplier, Is.Zero);
            Assert.That(score.RegisterHit(), Is.EqualTo(100));
            Assert.That(score.Multiplier, Is.EqualTo(1));
        }

        [Test]
        public void PatternHitAwardsOneSliceAndPassThroughCostsLife()
        {
            var score = new ScoreState();
            score.BeginPattern(4);

            Assert.That(score.RegisterHit(100), Is.EqualTo(25));
            Assert.That(score.PatternStep, Is.EqualTo(1));

            Assert.That(score.LoseLife(), Is.False);
            Assert.That(score.Lives, Is.EqualTo(ScoreState.DefaultLives - 1));
            Assert.That(score.Multiplier, Is.Zero);
            Assert.That(score.PatternStep, Is.Zero);
        }

        [Test]
        public void TemplatePatternSliceAndMissZeroesMultiplier()
        {
            // TODO: Template pattern test (Medium Part A)
            var score = new ScoreState();
            score.BeginPattern(4);
            Assert.That(score.RegisterHit(100), Is.EqualTo(25));
            score.RegisterMiss();
            Assert.That(score.Multiplier, Is.Zero);
        }

        [Test]
        public void GradeReportUsesHitMissShare()
        {
            GradeReport grade = GradeReport.From(9, 1, 900);
            Assert.That(grade.Letter, Is.EqualTo("S"));
            Assert.That(grade.HitShare, Is.EqualTo(0.9f).Within(0.001f));
            Assert.That(grade.MissShare, Is.EqualTo(0.1f).Within(0.001f));
            Assert.That(grade.FormatSummary(), Does.Contain("GRADE S"));

            GradeReport nearPerfect = GradeReport.From(19, 1, 1900);
            Assert.That(nearPerfect.Letter, Is.EqualTo("SS"));
        }

        [Test]
        public void SessionDescriptorRejectsUnsupportedPlayerCounts()
        {
            Assert.That(() => new SessionDescriptor(1, 0), Throws.TypeOf<System.ArgumentOutOfRangeException>());
            Assert.That(() => new SessionDescriptor(1, 3), Throws.TypeOf<System.ArgumentOutOfRangeException>());
            Assert.That(new SessionDescriptor(42, 2).Seed, Is.EqualTo(42));
        }

        [Test]
        public void MissingBlockPrefabEndsRoundInsteadOfStalling()
        {
            var gameObject = new GameObject("Spawner test");
            try
            {
                BlockSpawner spawner = gameObject.AddComponent<BlockSpawner>();
                spawner.ResetSequence(2026);
                LogAssert.Expect(LogType.Warning, "BlockSpawner is missing a block prefab.");

                spawner.SpawnBlock();

                Assert.That(spawner.spawningComplete, Is.True);
            }
            finally
            {
                Object.DestroyImmediate(gameObject);
            }
        }

        [Test]
        public void LocalChallengeDescriptorUsesTwoPlayersAndParsedSeed()
        {
            var gameObject = new GameObject("Session test");
            try
            {
                GameSession session = gameObject.AddComponent<GameSession>();
                session.SetMode((int)GameMode.LocalChallenge);
                session.SetSeed("42");

                Assert.That(session.descriptor.PlayerCount, Is.EqualTo(2));
                Assert.That(session.descriptor.Seed, Is.EqualTo(42));
            }
            finally
            {
                Object.DestroyImmediate(gameObject);
            }
        }

        [Test]
        public void ModeCarouselStopsAtEndsAndExposesAvailableDirections()
        {
            var carousel = new ModeCarousel(GameMode.SinglePlayer, GameMode.LocalChallenge);

            Assert.That(carousel.Selected, Is.EqualTo(GameMode.SinglePlayer));
            Assert.That(carousel.CanMove(-1), Is.False);
            Assert.That(carousel.CanMove(1), Is.True);
            Assert.That(carousel.Move(1), Is.EqualTo(GameMode.LocalChallenge));
            Assert.That(carousel.CanMove(1), Is.False);
            Assert.That(carousel.CanMove(-1), Is.True);
            Assert.That(carousel.Move(1), Is.EqualTo(GameMode.LocalChallenge));
            Assert.That(carousel.Move(-1), Is.EqualTo(GameMode.SinglePlayer));
            Assert.That(carousel.Move(0), Is.EqualTo(GameMode.SinglePlayer));
        }
    }
}
