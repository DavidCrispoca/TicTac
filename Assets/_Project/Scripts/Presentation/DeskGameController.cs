using System;
using System.Collections.Generic;
using TicTac.Data;
using TicTac.Domain;
using UnityEngine;
using UnityEngine.UIElements;

namespace TicTac.Presentation
{
    public sealed class DeskGameController : MonoBehaviour
    {
        private const int CasesPerWorkday = 2;
        private const float StampFeedbackDuration = 0.90f;

        [SerializeField] private UIDocument uiDocument;
        [SerializeField] private AudioTickController audioController;

        private IGameSaveRepository _saveRepository;
        private GameProgressionService _progression;
        private DeskVerticalSliceUI _ui;
        private IReadOnlyList<RandomEvent> _eventPool;
        private IReadOnlyList<PersonalLetterEntry> _letterPool;

        private int _highestUnlockedActIndex;
        private int _caseCursor;
        private int _eventCursor;
        private int _letterCursor;
        private int _casesDoneToday;
        private LoanCase _currentCase;
        private bool _isShiftActive;
        private bool _isAwaitingStampAdvance;
        private bool _personalLetterShownThisWeek;
        private float _dayTimeRemaining;
        private float _stampFeedbackTimer;
        private float _toastTimer;

        private void Awake()
        {
            if (uiDocument == null)
            {
                uiDocument = GetComponent<UIDocument>();
            }

            if (audioController == null)
            {
                audioController = GetComponent<AudioTickController>();
            }

            _saveRepository = new JsonFileSaveRepository();
            _eventPool = FullStoryCatalog.CreateRandomEvents();
            _letterPool = FullStoryCatalog.CreatePersonalLetters();

            GameSaveSnapshot existing = _saveRepository.Load();
            if (existing != null)
            {
                _highestUnlockedActIndex = Mathf.Clamp(existing.highestUnlockedActIndex, 0, 3);
            }
        }

        private void Start()
        {
            if (uiDocument == null || uiDocument.rootVisualElement == null)
            {
                Debug.LogError("[TicTac] UIDocument is missing on DeskGameController.");
                return;
            }

            _ui = new DeskVerticalSliceUI(uiDocument.rootVisualElement);
            _ui.OnDecisionSelected += HandleLoanDecision;
            _ui.OnDocumentPickedUp += () => audioController?.PlayPaperSlide();
            _ui.OnManualToggled += () =>
            {
                audioController?.PlayPaperSlide();
                _ui.ToggleManual();
            };
            _ui.OnPostponedTrayClicked += HandlePostponedTrayClicked;
            _ui.OnPauseClicked += HandlePauseClicked;
            _ui.OnMuteToggled += HandleMuteToggled;

            if (audioController != null)
            {
                audioController.OnTickBeat += HandleTickBeat;
                _ui.UpdateMuteButton(audioController.IsMuted);
            }

            ShowMainMenu();
        }

        private void OnDestroy()
        {
            if (audioController != null)
            {
                audioController.OnTickBeat -= HandleTickBeat;
            }
        }

        private void Update()
        {
            if (_ui == null || _progression == null)
            {
                return;
            }

            _ui.UpdateAnimations(Time.unscaledDeltaTime, _progression.State.IsTimeStopped);

            if (_toastTimer > 0f)
            {
                _toastTimer -= Time.unscaledDeltaTime;
                if (_toastTimer <= 0f)
                {
                    _ui.HideWindowEvent();
                }
            }

            if (_isAwaitingStampAdvance)
            {
                _stampFeedbackTimer -= Time.unscaledDeltaTime;
                if (_stampFeedbackTimer <= 0f)
                {
                    _isAwaitingStampAdvance = false;
                    _ui.HideStampFeedback();
                    ContinueAfterStamp();
                }

                return;
            }

            if (!_isShiftActive || _progression.State.IsTimeStopped)
            {
                return;
            }

            if (_ui.IsManualOpen || _ui.IsModalOpen)
            {
                return;
            }

            _dayTimeRemaining -= Time.deltaTime;
            float duration = _progression.CurrentActConfig.DayDurationSeconds;
            _ui.SetDayTimerNormalized(_dayTimeRemaining / duration);

            if (_dayTimeRemaining <= 0f)
            {
                FinishWorkday(expiredByTimer: true);
            }
        }

        public void InitializeDependencies(UIDocument doc, AudioTickController audio)
        {
            uiDocument = doc;
            audioController = audio;
        }

        private void ShowMainMenu()
        {
            _isShiftActive = false;
            _isAwaitingStampAdvance = false;
            GameSaveSnapshot preview = _saveRepository?.Load();
            if (preview != null)
            {
                _highestUnlockedActIndex = Math.Max(_highestUnlockedActIndex, preview.highestUnlockedActIndex);
            }

            GameProgressionService backdrop = new GameProgressionService();
            _progression = backdrop;

            _ui.HideWindowEvent();
            _ui.HideStampFeedback();
            _ui.ToggleManual(false);
            _ui.SetStampButtonsInteractable(false);
            _ui.SetDayTimerNormalized(1f);
            _ui.ClearWorkspace("Menú principal");
            _ui.RefreshHud(backdrop.State, backdrop.CurrentActConfig);
            _ui.SetTicTacSpeech("Cuando estés listo, empezamos.");
            audioController?.ConfigureForAct(SeasonAct.Spring, false);

            bool isMuted = audioController != null && audioController.IsMuted;
            _ui.ShowMainMenuModal(
                hasSave: preview != null,
                savePreview: preview,
                highestUnlockedAct: _highestUnlockedActIndex,
                isMuted: isMuted,
                onContinue: ContinueFromSave,
                onNewGame: StartNewSession,
                onSelectAct: StartFromAct,
                onToggleMute: () =>
                {
                    HandleMuteToggled();
                    ShowMainMenu();
                });
        }

        private void ContinueFromSave()
        {
            GameSaveSnapshot snapshot = _saveRepository?.Load();
            if (snapshot == null)
            {
                StartNewSession();
                return;
            }

            _progression = GameProgressionService.FromSnapshot(snapshot);
            _highestUnlockedActIndex = Math.Max(_highestUnlockedActIndex, snapshot.highestUnlockedActIndex);
            _caseCursor = snapshot.caseCursor;
            _eventCursor = snapshot.eventCursor;
            _letterCursor = snapshot.letterCursor;
            _casesDoneToday = 0;
            _currentCase = null;
            _isShiftActive = false;
            _isAwaitingStampAdvance = false;
            _personalLetterShownThisWeek = false;
            _stampFeedbackTimer = 0f;
            _toastTimer = 0f;

            audioController?.PlayDayChime();
            PromptNextPhase();
        }

        private void StartNewSession()
        {
            _progression = new GameProgressionService();
            ResetRuntimeCursors();
            SaveCurrentProgress();
            audioController?.PlayDayChime();
            PromptNextPhase();
        }

        private void StartFromAct(SeasonAct act)
        {
            _progression = GameProgressionService.StartAtAct(act);
            ResetRuntimeCursors();
            _highestUnlockedActIndex = Math.Max(_highestUnlockedActIndex, (int)act);
            SaveCurrentProgress();
            audioController?.PlayActTransition();
            PromptNextPhase();
        }

        private void ResetRuntimeCursors()
        {
            _caseCursor = 0;
            _eventCursor = 0;
            _letterCursor = 0;
            _casesDoneToday = 0;
            _currentCase = null;
            _isShiftActive = false;
            _isAwaitingStampAdvance = false;
            _personalLetterShownThisWeek = false;
            _stampFeedbackTimer = 0f;
            _toastTimer = 0f;

            _ui.HideWindowEvent();
            _ui.HideStampFeedback();
            _ui.ToggleManual(false);
            _ui.SetStampButtonsInteractable(false);
            _ui.SetDayTimerNormalized(1f);
            _ui.RefreshHud(_progression.State, _progression.CurrentActConfig);
            audioController?.ConfigureForAct(_progression.State.CurrentAct, false);
        }

        private void SaveCurrentProgress()
        {
            if (_saveRepository == null || _progression == null)
            {
                return;
            }

            _highestUnlockedActIndex = Math.Max(_highestUnlockedActIndex, _progression.State.ActIndex);
            GameSaveSnapshot snapshot = _progression.CreateSnapshot(
                _highestUnlockedActIndex,
                _caseCursor,
                _eventCursor,
                _letterCursor);
            _saveRepository.Save(snapshot);
        }

        private void PromptNextPhase()
        {
            if (_progression.State.IsTimeStopped)
            {
                SaveCurrentProgress();
                EnterSilentDeskClimax();
                return;
            }

            SaveCurrentProgress();
            _ui.RefreshHud(_progression.State, _progression.CurrentActConfig);
            audioController?.ConfigureForAct(_progression.State.CurrentAct, false);

            if (_progression.State.CurrentDay == WorkWeekDay.Weekend)
            {
                _ui.ClearWorkspace("Fin de semana");
                _ui.SetStampButtonsInteractable(false);
                _ui.SetTicTacSpeech("Llegó el fin de semana. Elige una oportunidad antes de iniciar otra semana.");
                IReadOnlyList<WeekendActivity> options = FullStoryCatalog.CreateWeekendActivitiesForAct(_progression.State.CurrentAct);
                _ui.ShowWeekendModal(_progression.State, _progression.CurrentActConfig, options, HandleWeekendChoice);
                return;
            }

            _ui.ClearWorkspace("Inicio de jornada");
            _ui.SetStampButtonsInteractable(false);
            _ui.SetTicTacSpeech(VerticalSliceCatalog.GetMorningGreeting(_progression.State.CurrentAct, _progression.State.CurrentDay));
            _ui.ShowMorningModal(_progression.State, _progression.CurrentActConfig, HandleMorningChoice);
        }

        private void HandleMorningChoice(WorkdayChoice choice)
        {
            audioController?.PlayDayChime();
            _progression.ChooseWorkday(choice);
            _ui.RefreshHud(_progression.State, _progression.CurrentActConfig);

            if (choice == WorkdayChoice.SkipShift)
            {
                _ui.SetTicTacSpeech("Día resuelto en jornada mínima. Protegiste tu salud, aunque el ingreso fue menor.");
                TryRollRandomEvent();
                _progression.AdvanceDay();
                PromptNextPhase();
                return;
            }

            if (_progression.State.CurrentDay == WorkWeekDay.Wednesday && !_personalLetterShownThisWeek)
            {
                _personalLetterShownThisWeek = true;
                PersonalLetterEntry letter = _letterPool[_letterCursor % _letterPool.Count];
                _letterCursor++;
                _ui.ShowPersonalLetterModal(letter, () =>
                {
                    audioController?.PlayStamp();
                    _progression.PostponePersonalItem(letter.Title);
                    _ui.RefreshHud(_progression.State, _progression.CurrentActConfig);
                    BeginFullWorkday();
                });
                return;
            }

            BeginFullWorkday();
        }

        private void BeginFullWorkday()
        {
            _casesDoneToday = 0;
            _dayTimeRemaining = _progression.CurrentActConfig.DayDurationSeconds;
            _isShiftActive = true;
            _ui.SetDayTimerNormalized(1f);
            _ui.SetStampButtonsInteractable(true);
            _ui.RefreshHud(_progression.State, _progression.CurrentActConfig);
            PresentNextCase();
        }

        private void PresentNextCase()
        {
            IReadOnlyList<LoanCase> actCases = FullStoryCatalog.CreateCasesForAct(_progression.State.CurrentAct);
            _currentCase = actCases[_caseCursor % actCases.Count];
            _caseCursor++;

            _ui.ShowLoanCase(_currentCase, _casesDoneToday + 1, CasesPerWorkday);
            audioController?.PlayPaperSlide();
            _ui.SetTicTacSpeech($"Revisa los documentos de {_currentCase.ApplicantName}. Recuerda consultar el manual si dudas.");
        }

        private void HandleLoanDecision(LoanDecision decision)
        {
            if (!_isShiftActive || _isAwaitingStampAdvance || _currentCase == null || _progression.State.IsTimeStopped)
            {
                return;
            }

            if (!_progression.CurrentActConfig.IsDecisionEnabled(decision))
            {
                return;
            }

            LoanEvaluationResult result = _progression.ResolveLoanCase(_currentCase, decision);
            _casesDoneToday++;
            _ui.RefreshHud(_progression.State, _progression.CurrentActConfig);
            _ui.SetStampButtonsInteractable(false);

            if (result.IsCorrect)
            {
                audioController?.PlayStamp();
            }
            else
            {
                audioController?.PlayStampError();
            }

            string feedback = FullStoryCatalog.GetTicTacFeedback(_progression.State.CurrentAct, _currentCase, result);
            _ui.SetTicTacSpeech(feedback);
            _ui.ShowStampFeedback(decision, result.IsCorrect, feedback);

            _isAwaitingStampAdvance = true;
            _stampFeedbackTimer = StampFeedbackDuration;
        }

        private void ContinueAfterStamp()
        {
            if (_casesDoneToday >= CasesPerWorkday)
            {
                FinishWorkday(expiredByTimer: false);
                return;
            }

            _ui.SetStampButtonsInteractable(true);
            _ui.RefreshHud(_progression.State, _progression.CurrentActConfig);
            PresentNextCase();
        }

        private void FinishWorkday(bool expiredByTimer)
        {
            _isShiftActive = false;
            _currentCase = null;
            _ui.SetStampButtonsInteractable(false);

            if (expiredByTimer)
            {
                _ui.SetTicTacSpeech("Se acabó el tiempo de la jornada. Cerramos la bandeja por hoy.");
            }

            TryRollRandomEvent();
            _progression.AdvanceDay();
            PromptNextPhase();
        }

        private void TryRollRandomEvent()
        {
            double roll = UnityEngine.Random.value;
            RandomEvent triggered = _progression.TryTriggerRandomEvent(roll, _eventPool, _eventCursor++);
            if (triggered != null)
            {
                _ui.ShowWindowEvent(triggered.Title, triggered.Description);
                _toastTimer = 6.5f;
                if (triggered.IsPositiveVisit)
                {
                    audioController?.PlayWindowVisit();
                }

                _ui.RefreshHud(_progression.State, _progression.CurrentActConfig);
            }
        }

        private void HandleWeekendChoice(WeekendActivity activity)
        {
            audioController?.PlayStamp();
            _personalLetterShownThisWeek = false;
            _progression.CompleteWeekend(activity);

            if (_progression.State.LastActTransition.HasValue)
            {
                ActTransitionInfo transition = _progression.State.LastActTransition.Value;
                _highestUnlockedActIndex = Math.Max(_highestUnlockedActIndex, (int)transition.ToAct);
                _caseCursor = 0;
                SaveCurrentProgress();
                _ui.RefreshHud(_progression.State, _progression.CurrentActConfig);
                audioController?.ConfigureForAct(_progression.State.CurrentAct, false);
                audioController?.PlayActTransition();
                ActInterludeNarrative interlude = FullStoryCatalog.GetActInterlude(transition.FromAct, transition.ToAct);
                _ui.ShowActInterludeModal(interlude, transition, PromptNextPhase);
                return;
            }

            PromptNextPhase();
        }

        private void HandlePostponedTrayClicked()
        {
            if (_progression == null || _ui == null || _ui.IsModalOpen)
            {
                return;
            }

            audioController?.PlayPaperSlide();
            _ui.ShowPostponedArchiveModal(_progression.State.PostponedLetters, null);
        }

        private void HandlePauseClicked()
        {
            if (_progression == null || _ui == null || _ui.IsModalOpen)
            {
                return;
            }

            OpenPauseModal();
        }

        private void OpenPauseModal()
        {
            bool isMuted = audioController != null && audioController.IsMuted;
            _ui.ShowPauseModal(
                isMuted: isMuted,
                onResume: null,
                onToggleMute: () =>
                {
                    HandleMuteToggled();
                    OpenPauseModal();
                },
                onReturnToMenu: () =>
                {
                    SaveCurrentProgress();
                    ShowMainMenu();
                });
        }

        private void HandleMuteToggled()
        {
            if (audioController == null)
            {
                return;
            }

            bool muted = audioController.ToggleMute();
            _ui?.UpdateMuteButton(muted);
        }

        private void EnterSilentDeskClimax()
        {
            _isShiftActive = false;
            _isAwaitingStampAdvance = false;
            _ui.SetStampButtonsInteractable(false);
            _ui.SetDayTimerNormalized(0f);
            _ui.RefreshHud(_progression.State, _progression.CurrentActConfig);
            _ui.SetTicTacSpeech("...");
            audioController?.ConfigureForAct(_progression.State.CurrentAct, true);

            _ui.ShowSilentDeskClimax(
                _progression.State,
                onInspectTray: () =>
                {
                    audioController?.PlayPaperSlide();
                    _ui.ShowPostponedArchiveModal(_progression.State.PostponedLetters, null);
                },
                onLookOutWindow: ShowFinalEpilogue);
        }

        private void ShowFinalEpilogue()
        {
            EndingVariant ending = _progression.EvaluateEnding();
            _ui.ShowEndingModal(_progression.State, ending, ShowMainMenu);
        }

        private void HandleTickBeat()
        {
            _ui?.TriggerTickVisual();
        }
    }
}
