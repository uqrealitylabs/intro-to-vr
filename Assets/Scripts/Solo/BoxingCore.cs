using System;
using System.Collections.Generic;

namespace IntroToVR.Boxing
{
    public enum HandSide
    {
        Left,
        Right,
    }

    public enum PunchType
    {
        Jab,
        Hook,
        Uppercut,
    }

    public enum ContactFace
    {
        Unknown,
        Front,
        Back,
        Left,
        Right,
        Top,
        Bottom,
    }

    public readonly struct PunchCue : IEquatable<PunchCue>
    {
        public PunchCue(HandSide hand, PunchType punch)
        {
            Hand = hand;
            Punch = punch;
        }

        public HandSide Hand { get; }

        public PunchType Punch { get; }

        public string Symbol => Punch switch
        {
            PunchType.Jab => "O",
            PunchType.Hook when Hand == HandSide.Left => ">",
            PunchType.Hook => "<",
            PunchType.Uppercut => "^",
            _ => "?",
        };

        /// <summary>
        /// O = any hand jab; &gt; = left hand only; &lt; = right hand only;
        /// ^ = any hand with upward motion.
        /// </summary>
        public bool AcceptsHit(HandSide hand, PunchType punch, bool upwardMotion = false)
        {
            return Punch switch
            {
                PunchType.Jab => punch == PunchType.Jab,
                PunchType.Hook when Hand == HandSide.Left =>
                    hand == HandSide.Left && punch == PunchType.Hook,
                PunchType.Hook =>
                    hand == HandSide.Right && punch == PunchType.Hook,
                PunchType.Uppercut => punch == PunchType.Uppercut && upwardMotion,
                _ => false,
            };
        }

        /// <summary>VR face helper. Maps contact face to punch intent, then <see cref="AcceptsHit"/>.</summary>
        public bool AcceptsVrContact(HandSide hand, ContactFace face)
        {
            return Punch switch
            {
                PunchType.Jab => face == ContactFace.Front,
                PunchType.Hook when Hand == HandSide.Left =>
                    hand == HandSide.Left && face == ContactFace.Left,
                PunchType.Hook =>
                    hand == HandSide.Right && face == ContactFace.Right,
                PunchType.Uppercut => face == ContactFace.Bottom,
                _ => false,
            };
        }

        public bool Equals(PunchCue other) => Hand == other.Hand && Punch == other.Punch;

        public override bool Equals(object obj) => obj is PunchCue other && Equals(other);

        public override int GetHashCode() => HashCode.Combine((int)Hand, (int)Punch);
    }

    public static class ContactFaceClassifier
    {
        public static ContactFace Classify(float localX, float localY, float localZ)
        {
            float x = Math.Abs(localX);
            float y = Math.Abs(localY);
            float z = Math.Abs(localZ);

            if (x + y + z < 0.0001f)
                return ContactFace.Unknown;

            if (z >= x && z >= y)
                return localZ <= 0f ? ContactFace.Front : ContactFace.Back;

            if (x >= y)
                return localX <= 0f ? ContactFace.Left : ContactFace.Right;

            return localY <= 0f ? ContactFace.Bottom : ContactFace.Top;
        }
    }

    public sealed class ScoreState
    {
        // TODO: Template starting lives (Hard Part A)
        public const int DefaultLives = 5;
        public const int DefaultPatternLength = 4;

        public int Score { get; private set; }

        public int Combo { get; private set; }

        public int Hits { get; private set; }

        public int Misses { get; private set; }

        public int Lives { get; private set; } = DefaultLives;

        /// <summary>How many cues make up the current boxing pattern.</summary>
        public int PatternLength { get; private set; } = DefaultPatternLength;

        /// <summary>How far through the current pattern (0 .. PatternLength).</summary>
        public int PatternStep { get; private set; }

        /// <summary>0 after a miss. Grows again once you land hits.</summary>
        public int Multiplier => MultiplierFor(Combo);

        public bool IsDead => Lives <= 0;

        public void BeginPattern(int length)
        {
            PatternLength = Math.Max(1, length);
            PatternStep = 0;
        }

        public int RegisterHit(int basePoints = 100)
        {
            if (basePoints < 0)
                throw new ArgumentOutOfRangeException(nameof(basePoints));

            Hits++;
            Combo++;
            PatternStep++;

            // Each correct cue is one slice of the pattern. Miss wastes the rest.
            int slice = Math.Max(1, basePoints / PatternLength);
            int mult = Math.Max(1, MultiplierFor(Combo));
            int points = slice * mult;
            Score += points;

            if (PatternStep >= PatternLength)
                PatternStep = 0;

            return points;
        }

        public void RegisterMiss()
        {
            Misses++;
            Combo = 0;
            PatternStep = 0;
        }

        /// <summary>Block clipped the player. Returns true when lives hit zero.</summary>
        public bool LoseLife()
        {
            if (Lives > 0)
                Lives--;
            RegisterMiss();
            return IsDead;
        }

        public void Reset()
        {
            Score = 0;
            Combo = 0;
            Hits = 0;
            Misses = 0;
            Lives = DefaultLives;
            PatternLength = DefaultPatternLength;
            PatternStep = 0;
        }

        public static int MultiplierFor(int combo)
        {
            if (combo <= 0)
                return 0;
            if (combo <= 10)
                return 1;
            if (combo <= 20)
                return 2;
            if (combo <= 30)
                return 3;
            return 4;
        }
    }

    /// <summary>
    /// Beat Saber style letter grade plus a simple hit/miss share for the end screen.
    /// </summary>
    public readonly struct GradeReport
    {
        public string Letter { get; }
        public float Accuracy { get; }
        public float HitShare { get; }
        public float MissShare { get; }
        public int Score { get; }

        public GradeReport(string letter, float accuracy, float hitShare, float missShare, int score)
        {
            Letter = letter ?? "E";
            Accuracy = accuracy;
            HitShare = hitShare;
            MissShare = missShare;
            Score = score;
        }

        public static GradeReport From(int hits, int misses, int score)
        {
            int total = hits + misses;
            float accuracy = total <= 0 ? 0f : hits / (float)total;
            float hitShare = accuracy;
            float missShare = 1f - hitShare;
            // TODO: Template grade thresholds (Hard Part B)
            string letter =
                accuracy >= 0.98f ? "SSS" :
                accuracy >= 0.94f ? "SS" :
                accuracy >= 0.88f ? "S" :
                accuracy >= 0.78f ? "A" :
                accuracy >= 0.65f ? "B" :
                accuracy >= 0.50f ? "C" :
                accuracy >= 0.35f ? "D" : "E";
            return new GradeReport(letter, accuracy, hitShare, missShare, score);
        }

        public string FormatSummary()
        {
            // TODO: Template grade copy (Medium Part C)
            return $"GRADE {Letter}\n" +
                   $"Score {Score}\n" +
                   $"Hits {(HitShare * 100f):0.#}%   Miss {(MissShare * 100f):0.#}%";
        }
    }

    public sealed class BoxingCombo
    {
        public BoxingCombo(string name, params PunchCue[] cues)
        {
            Name = name;
            Cues = cues;
        }

        public string Name { get; }

        public IReadOnlyList<PunchCue> Cues { get; }
    }

    /// <summary>
    /// Named fighter package. StartMenu ring staging and future damage combos share this.
    /// </summary>
    public sealed class BoxerMove
    {
        public BoxerMove(
            string name, string boxer, float damageMultiplier, float stagingPace, params PunchCue[] cues)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Move needs a name.", nameof(name));
            if (string.IsNullOrWhiteSpace(boxer))
                throw new ArgumentException("Move needs a boxer.", nameof(boxer));
            if (damageMultiplier <= 0f)
                throw new ArgumentOutOfRangeException(nameof(damageMultiplier));
            if (cues == null || cues.Length == 0)
                throw new ArgumentException("Move needs at least one cue.", nameof(cues));

            Name = name;
            Boxer = boxer;
            DamageMultiplier = damageMultiplier;
            StagingPace = stagingPace <= 0f ? 1f : stagingPace;
            Cues = cues;
        }

        public string Name { get; }

        public string Boxer { get; }

        /// <summary>Future hit damage scale (1 = normal). Pure data until combat wires it.</summary>
        public float DamageMultiplier { get; }

        /// <summary>Mannequin playback speed hint for ring staging.</summary>
        public float StagingPace { get; }

        public IReadOnlyList<PunchCue> Cues { get; }

        public BoxingCombo AsCombo() => new(Boxer + " · " + Name, new List<PunchCue>(Cues).ToArray());
    }

    public static class BoxingCatalog
    {
        static readonly BoxingCombo[] s_Combos =
        {
            new("One-Two", L(PunchType.Jab), R(PunchType.Jab)),
            new("Left Jab, Right Hook", L(PunchType.Jab), R(PunchType.Hook)),
            new("Right Jab, Left Hook", R(PunchType.Jab), L(PunchType.Hook)),
            new("Left Jab, Right Uppercut", L(PunchType.Jab), R(PunchType.Uppercut)),
            new("Right Jab, Left Uppercut", R(PunchType.Jab), L(PunchType.Uppercut)),
            new("Double Hook", L(PunchType.Hook), R(PunchType.Hook)),
            new("Double Uppercut", L(PunchType.Uppercut), R(PunchType.Uppercut)),
            new("One-Two-Three", L(PunchType.Jab), R(PunchType.Jab), L(PunchType.Hook)),
            new("Reverse One-Two-Three", R(PunchType.Jab), L(PunchType.Jab), R(PunchType.Hook)),
            new("Four Beat", L(PunchType.Jab), R(PunchType.Hook), L(PunchType.Uppercut), R(PunchType.Hook)),
        };

        // Famous packages used for staging and later damage combos.
        static readonly BoxerMove[] s_BoxerMoves =
        {
            new("Butterfly Jab", "Muhammad Ali", 1.1f, 1.15f,
                L(PunchType.Jab), R(PunchType.Jab), L(PunchType.Jab)),
            new("Rope-a-Dope Counter", "Muhammad Ali", 1.35f, 1.05f,
                L(PunchType.Jab), R(PunchType.Hook), L(PunchType.Uppercut)),
            new("Peek-a-Boo Burst", "Mike Tyson", 1.55f, 1.45f,
                L(PunchType.Hook), R(PunchType.Hook), L(PunchType.Uppercut)),
            new("Gazelle Hook", "Mike Tyson", 1.4f, 1.35f,
                R(PunchType.Hook), L(PunchType.Hook), R(PunchType.Uppercut)),
            new("Smokin' One-Two", "Joe Frazier", 1.25f, 1.2f,
                L(PunchType.Jab), R(PunchType.Jab), L(PunchType.Hook)),
            new("Left Hook Train", "Joe Frazier", 1.45f, 1.3f,
                L(PunchType.Hook), L(PunchType.Hook), R(PunchType.Jab)),
            new("Hands of Stone", "Roberto Duran", 1.3f, 1.25f,
                R(PunchType.Jab), L(PunchType.Hook), R(PunchType.Hook)),
            new("No Mas Flurry", "Roberto Duran", 1.2f, 1.4f,
                L(PunchType.Jab), R(PunchType.Jab), L(PunchType.Jab), R(PunchType.Hook)),
            new("Sweet Science", "Sugar Ray Robinson", 1.15f, 1.1f,
                L(PunchType.Jab), R(PunchType.Jab), L(PunchType.Hook), R(PunchType.Uppercut)),
            new("Demolition Derby", "George Foreman", 1.6f, 1.5f,
                R(PunchType.Hook), L(PunchType.Hook), R(PunchType.Uppercut), L(PunchType.Uppercut)),
            new("Whirlwind", "Manny Pacquiao", 1.35f, 1.55f,
                L(PunchType.Jab), R(PunchType.Hook), L(PunchType.Uppercut), R(PunchType.Jab)),
            new("Phantom Jab", "Floyd Mayweather", 1.05f, 1.0f,
                L(PunchType.Jab), R(PunchType.Jab), L(PunchType.Jab), R(PunchType.Jab)),
        };

        public static IReadOnlyList<BoxingCombo> Combos => s_Combos;

        public static IReadOnlyList<BoxerMove> BoxerMoves => s_BoxerMoves;

        /// <summary>Damage scale for a named boxer move (1 if unknown). For future combat.</summary>
        public static float DamageMultiplierFor(string moveName)
        {
            if (string.IsNullOrEmpty(moveName))
                return 1f;
            for (int i = 0; i < s_BoxerMoves.Length; i++)
            {
                if (string.Equals(s_BoxerMoves[i].Name, moveName, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(
                        s_BoxerMoves[i].Boxer + " · " + s_BoxerMoves[i].Name, moveName,
                        StringComparison.OrdinalIgnoreCase))
                    return s_BoxerMoves[i].DamageMultiplier;
            }

            return 1f;
        }

        static PunchCue L(PunchType punch) => new(HandSide.Left, punch);

        static PunchCue R(PunchType punch) => new(HandSide.Right, punch);
    }

    public sealed class PunchSequenceGenerator
    {
        uint m_State;
        BoxingCombo m_CurrentCombo;
        BoxerMove m_CurrentBoxerMove;
        int m_CueIndex;
        readonly bool m_UseBoxerMoves;

        public PunchSequenceGenerator(int seed, bool useBoxerMoves = false)
        {
            m_UseBoxerMoves = useBoxerMoves;
            Reset(seed);
        }

        public string CurrentComboName =>
            m_UseBoxerMoves
                ? (m_CurrentBoxerMove != null
                    ? m_CurrentBoxerMove.Boxer + " · " + m_CurrentBoxerMove.Name
                    : string.Empty)
                : (m_CurrentCombo?.Name ?? string.Empty);

        public BoxerMove CurrentBoxerMove => m_CurrentBoxerMove;

        /// <summary>How many cues sit in the pattern we are currently reading.</summary>
        public int CurrentPatternLength
        {
            get
            {
                if (m_UseBoxerMoves)
                    return m_CurrentBoxerMove != null ? m_CurrentBoxerMove.Cues.Count : ScoreState.DefaultPatternLength;
                return m_CurrentCombo != null ? m_CurrentCombo.Cues.Count : ScoreState.DefaultPatternLength;
            }
        }

        public void Reset(int seed)
        {
            m_State = unchecked((uint)seed);
            m_CurrentCombo = null;
            m_CurrentBoxerMove = null;
            m_CueIndex = 0;
        }

        public PunchCue Next()
        {
            if (m_UseBoxerMoves)
            {
                if (m_CurrentBoxerMove == null || m_CueIndex >= m_CurrentBoxerMove.Cues.Count)
                {
                    m_CurrentBoxerMove = BoxingCatalog.BoxerMoves[
                        NextIndex(BoxingCatalog.BoxerMoves.Count)];
                    m_CueIndex = 0;
                }

                return m_CurrentBoxerMove.Cues[m_CueIndex++];
            }

            if (m_CurrentCombo == null || m_CueIndex >= m_CurrentCombo.Cues.Count)
            {
                m_CurrentCombo = BoxingCatalog.Combos[NextIndex(BoxingCatalog.Combos.Count)];
                m_CueIndex = 0;
            }

            return m_CurrentCombo.Cues[m_CueIndex++];
        }

        int NextIndex(int count)
        {
            unchecked
            {
                m_State = (1664525u * m_State) + 1013904223u;
            }

            return (int)(m_State % count);
        }
    }

    public readonly struct SessionDescriptor
    {
        public const int CurrentSchemaVersion = 1;
        public const int CurrentRulesVersion = 1;

        /// <summary>PlayerPrefs key written by StartScene and read by the playable scene.</summary>
        public const string ModePrefsKey = "Boxing.SelectedMode";

        public SessionDescriptor(int seed, int playerCount, int tickRate = 60)
        {
            if (playerCount < 1 || playerCount > 2)
                throw new ArgumentOutOfRangeException(nameof(playerCount));
            if (tickRate <= 0)
                throw new ArgumentOutOfRangeException(nameof(tickRate));

            SchemaVersion = CurrentSchemaVersion;
            RulesVersion = CurrentRulesVersion;
            Seed = seed;
            PlayerCount = playerCount;
            TickRate = tickRate;
        }

        public int SchemaVersion { get; }

        public int RulesVersion { get; }

        public int Seed { get; }

        public int PlayerCount { get; }

        public int TickRate { get; }
    }

    /// <summary>
    /// Pure selection state for the start-screen mode cards.
    /// Kept free of Unity so EditMode tests can cover end-stops without Play Mode.
    /// </summary>
    public sealed class ModeCarousel
    {
        readonly GameMode[] m_Modes;
        int m_Index;

        public ModeCarousel(params GameMode[] modes)
        {
            if (modes == null || modes.Length == 0)
                throw new ArgumentException("ModeCarousel needs at least one mode.", nameof(modes));

            m_Modes = modes;
        }

        public GameMode Selected => m_Modes[m_Index];

        public int Index => m_Index;

        public int Count => m_Modes.Length;

        /// <summary>True when a step in that direction stays on a valid card (no wrap).</summary>
        public bool CanMove(int direction)
        {
            if (direction > 0)
                return m_Index < m_Modes.Length - 1;
            if (direction < 0)
                return m_Index > 0;
            return false;
        }

        /// <summary>
        /// Advance or go back by one card. Positive = next, negative = previous.
        /// Stops at the ends so UI can show only the available chevron.
        /// </summary>
        public GameMode Move(int direction)
        {
            if (!CanMove(direction))
                return Selected;

            m_Index += direction > 0 ? 1 : -1;
            return Selected;
        }
    }
}
