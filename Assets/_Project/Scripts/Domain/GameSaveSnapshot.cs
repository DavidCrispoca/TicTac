using System;

namespace TicTac.Domain
{
    [Serializable]
    public sealed class PostponedLetterDto
    {
        public string title;
        public int actIndex;
        public int elapsedCalendarDays;
    }

    [Serializable]
    public sealed class GameSaveSnapshot
    {
        public int schemaVersion = 1;
        public int actIndex;
        public int weekInAct = 1;
        public int currentDay;
        public int elapsedCalendarDays;
        public int totalCasesProcessed;
        public int totalCorrectCases;
        public int fullDaysWorked;
        public int daysSkipped;
        public int postponedPersonalItems;
        public int physicalHealth = 100;
        public int mentalHealth = 100;
        public int money = 120;
        public int bonds = 80;
        public int maxHealthCap = 100;
        public bool isTimeStopped;
        public int highestUnlockedActIndex;
        public int caseCursor;
        public int eventCursor;
        public int letterCursor;
        public PostponedLetterDto[] postponedLetters = Array.Empty<PostponedLetterDto>();
    }
}
