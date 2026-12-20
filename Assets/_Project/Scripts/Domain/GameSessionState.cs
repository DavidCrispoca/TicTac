using System.Collections.Generic;

namespace TicTac.Domain
{
    public readonly struct PostponedLetterRecord
    {
        public string Title { get; }
        public SeasonAct Act { get; }
        public int ElapsedCalendarDays { get; }

        public PostponedLetterRecord(string title, SeasonAct act, int elapsedCalendarDays)
        {
            Title = title ?? string.Empty;
            Act = act;
            ElapsedCalendarDays = elapsedCalendarDays;
        }
    }

    public readonly struct ActTransitionInfo
    {
        public SeasonAct FromAct { get; }
        public SeasonAct ToAct { get; }
        public int NewMaxHealthCap { get; }
        public int ElapsedCalendarDays { get; }

        public ActTransitionInfo(
            SeasonAct fromAct,
            SeasonAct toAct,
            int newMaxHealthCap,
            int elapsedCalendarDays)
        {
            FromAct = fromAct;
            ToAct = toAct;
            NewMaxHealthCap = newMaxHealthCap;
            ElapsedCalendarDays = elapsedCalendarDays;
        }
    }

    public sealed class GameSessionState
    {
        private readonly List<PostponedLetterRecord> _postponedLetters = new List<PostponedLetterRecord>();

        public int ActIndex { get; internal set; }
        public SeasonAct CurrentAct { get; internal set; }
        public int WeekInAct { get; internal set; }
        public WorkWeekDay CurrentDay { get; internal set; }
        public int ElapsedCalendarDays { get; internal set; }
        public int TotalCasesProcessed { get; internal set; }
        public int TotalCorrectCases { get; internal set; }
        public int FullDaysWorked { get; internal set; }
        public int DaysSkipped { get; internal set; }
        public int PostponedPersonalItems { get; internal set; }
        public PlayerStats Stats { get; internal set; }
        public bool IsTimeStopped { get; internal set; }
        public ActTransitionInfo? LastActTransition { get; internal set; }
        public IReadOnlyList<PostponedLetterRecord> PostponedLetters => _postponedLetters;

        public GameSessionState(PlayerStats initialStats, SeasonAct startingAct)
        {
            ActIndex = 0;
            CurrentAct = startingAct;
            WeekInAct = 1;
            CurrentDay = WorkWeekDay.Monday;
            ElapsedCalendarDays = 0;
            TotalCasesProcessed = 0;
            TotalCorrectCases = 0;
            FullDaysWorked = 0;
            DaysSkipped = 0;
            PostponedPersonalItems = 0;
            Stats = initialStats;
            IsTimeStopped = false;
            LastActTransition = null;
        }

        internal void AddPostponedLetter(PostponedLetterRecord record)
        {
            _postponedLetters.Add(record);
        }
    }
}
