using NUnit.Framework;

namespace IntroToVR.Boxing.Tests
{
    public class SongChartTests
    {
        const string k_SampleJson = @"{
  ""trackUrl"": ""https://soundcloud.com/cleopatra-recs/eye-of-the-tiger"",
  ""displayName"": ""Eye Of The Tiger"",
  ""duration"": 20,
  ""notes"": [
    { ""time"": 2.0, ""hand"": ""left"", ""punch"": ""jab"" },
    { ""time"": 1.0, ""hand"": ""right"", ""punch"": ""hook"" },
    { ""time"": 3.0, ""hand"": ""left"", ""punch"": ""uppercut"" }
  ]
}";

        [Test]
        public void ParseSortsNotesByTimeAndMapsCues()
        {
            SongChart chart = SongChartJson.Parse(k_SampleJson);
            Assert.That(chart, Is.Not.Null);
            Assert.That(chart.NoteCount, Is.EqualTo(3));
            Assert.That(chart.notes[0].time, Is.EqualTo(1f));
            Assert.That(chart.notes[0].ToCue(), Is.EqualTo(new PunchCue(HandSide.Right, PunchType.Hook)));
            Assert.That(chart.notes[1].ToCue().Symbol, Is.EqualTo("O"));
            Assert.That(chart.notes[2].ToCue().Symbol, Is.EqualTo("^"));
        }

        [Test]
        public void FallbackChartIsDeterministicForSameUrl()
        {
            SongChart a = SongChartCatalog.BuildFallback("https://soundcloud.com/tags/gym", 120f, 16);
            SongChart b = SongChartCatalog.BuildFallback("https://soundcloud.com/tags/gym", 120f, 16);
            Assert.That(a.NoteCount, Is.EqualTo(16));
            for (int i = 0; i < a.NoteCount; i++)
            {
                Assert.That(a.notes[i].time, Is.EqualTo(b.notes[i].time));
                Assert.That(a.notes[i].ToCue(), Is.EqualTo(b.notes[i].ToCue()));
            }
        }

        [Test]
        public void FallbackChartsDifferByUrl()
        {
            SongChart a = SongChartCatalog.BuildFallback("https://soundcloud.com/a", 120f, 8);
            SongChart b = SongChartCatalog.BuildFallback("https://soundcloud.com/b", 120f, 8);
            bool differ = false;
            for (int i = 0; i < a.NoteCount; i++)
            {
                if (!a.notes[i].ToCue().Equals(b.notes[i].ToCue()))
                {
                    differ = true;
                    break;
                }
            }

            Assert.That(differ, Is.True);
        }

        [Test]
        public void CdnSnakeCaseMatchesTitleFiles()
        {
            Assert.That(SongChartPlayer.SnakeCaseName("Eye Of The Tiger"), Is.EqualTo("eye_of_the_tiger"));
            Assert.That(SongChartPlayer.SnakeCaseName("Coach's Playlist"), Is.EqualTo("coachs_playlist"));
            Assert.That(SongChartPlayer.SnakeCaseName("Roadwork"), Is.EqualTo("roadwork"));

            string previous = UnityEngine.PlayerPrefs.GetString(SongChartPlayer.CdnPrefsUrlKey, string.Empty);
            try
            {
                SongChartPlayer.BaseUrl = "https://cdn.example";
                Assert.That(
                    SongChartPlayer.UrlForSlug("eye_of_the_tiger"),
                    Is.EqualTo("https://cdn.example/eye_of_the_tiger.mp3"));
            }
            finally
            {
                SongChartPlayer.BaseUrl = previous;
            }
        }

        [Test]
        public void PlayableSessionKeepsAuthoredWindowThenFillsThreeMinutes()
        {
            SongChart intro = SongChartJson.Parse(k_SampleJson);
            SongChart session = SongChartCatalog.BuildPlayableSession(
                "https://cdn.local/eye_of_the_tiger", "Eye Of The Tiger", intro);

            Assert.That(session.duration,
                Is.EqualTo(SongChartCatalog.SessionSeconds + SongChartCatalog.CueInSeconds));
            float cue = SongChartCatalog.CueInSeconds;
            Assert.That(session.notes[0].time, Is.EqualTo(1f + cue));
            Assert.That(session.notes[1].time, Is.EqualTo(2f + cue));
            Assert.That(session.notes[2].time, Is.EqualTo(3f + cue));
            Assert.That(session.notes[session.NoteCount - 1].time,
                Is.GreaterThan(SongChartCatalog.SessionSeconds + cue - 1f));
            Assert.That(session.NoteCount, Is.GreaterThan(100));
            Assert.That(session.notes[0].time, Is.GreaterThanOrEqualTo(cue));
        }

        [Test]
        public void PlayableSessionIsSongSeededWithoutHardcodedChart()
        {
            SongChart a = SongChartCatalog.BuildPlayableSession(
                "https://cdn.local/thunderstruck", "Thunderstruck");
            SongChart b = SongChartCatalog.BuildPlayableSession(
                "https://cdn.local/thunderstruck", "Thunderstruck");
            SongChart c = SongChartCatalog.BuildPlayableSession(
                "https://cdn.local/sabotage", "Sabotage");

            Assert.That(SongChartCatalog.SeedForSong("https://cdn.local/thunderstruck", "Thunderstruck"),
                Is.EqualTo(SongChartCatalog.SeedForSong(null, "Thunderstruck")));
            Assert.That(a.NoteCount, Is.EqualTo(b.NoteCount));
            Assert.That(a.notes[0].ToCue(), Is.EqualTo(b.notes[0].ToCue()));
            Assert.That(a.notes[10].ToCue(), Is.Not.EqualTo(c.notes[10].ToCue()));
            Assert.That(a.notes[0].lane, Is.InRange(0, SongChartNote.LaneCount - 1));
            Assert.That(a.notes[5].comboName, Is.Not.Null.And.Not.Empty);
        }

        [Test]
        public void CueSymbolsMatchWorkshopLegend()
        {
            Assert.That(new PunchCue(HandSide.Left, PunchType.Jab).Symbol, Is.EqualTo("O"));
            Assert.That(new PunchCue(HandSide.Left, PunchType.Hook).Symbol, Is.EqualTo(">"));
            Assert.That(new PunchCue(HandSide.Right, PunchType.Hook).Symbol, Is.EqualTo("<"));
            Assert.That(new PunchCue(HandSide.Right, PunchType.Uppercut).Symbol, Is.EqualTo("^"));
        }

        [Test]
        public void VrFaceMatrixMatchesSymbolRules()
        {
            // O — either hand on front.
            Assert.That(new PunchCue(HandSide.Left, PunchType.Jab)
                .AcceptsVrContact(HandSide.Right, ContactFace.Front));
            Assert.That(new PunchCue(HandSide.Left, PunchType.Hook)
                .AcceptsVrContact(HandSide.Left, ContactFace.Left));
            Assert.That(new PunchCue(HandSide.Right, PunchType.Hook)
                .AcceptsVrContact(HandSide.Right, ContactFace.Right));
            // ^ — upward / bottom face, either hand.
            Assert.That(new PunchCue(HandSide.Left, PunchType.Uppercut)
                .AcceptsVrContact(HandSide.Right, ContactFace.Bottom));
        }
    }
}
