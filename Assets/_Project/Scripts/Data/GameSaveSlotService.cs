using System;
using ElServicio.Domain;

namespace ElServicio.Data
{
    public sealed class SavedGameSummary
    {
        public int NightNumber { get; }
        public int Money { get; }
        public ApartmentTier CurrentApartment { get; }
        public int Reputation { get; }

        public SavedGameSummary(int nightNumber, int money, ApartmentTier currentApartment, int reputation)
        {
            NightNumber = nightNumber;
            Money = money;
            CurrentApartment = currentApartment;
            Reputation = reputation;
        }
    }

    public sealed class GameSaveSlotService
    {
        private readonly IGameSaveRepository _repository;

        public GameSaveSlotService(IGameSaveRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public bool HasSavedGame()
        {
            return _repository.HasSave() && _repository.Load() != null;
        }

        public SavedGameSummary PeekSummary()
        {
            if (!_repository.HasSave())
            {
                return null;
            }

            GameSaveSnapshot snapshot = _repository.Load();
            if (snapshot == null)
            {
                return null;
            }

            ApartmentTier apartment = Enum.IsDefined(typeof(ApartmentTier), snapshot.currentApartment)
                ? (ApartmentTier)snapshot.currentApartment
                : ApartmentTier.SharedRoomChapinero;

            return new SavedGameSummary(
                Math.Max(1, snapshot.nightNumber),
                Math.Max(0, snapshot.money),
                apartment,
                snapshot.reputation);
        }

        public CareerState StartNewGame()
        {
            _repository.DeleteSave();
            CareerState freshState = CareerState.CreateNew();
            _repository.Save(GameSaveSnapshot.FromState(freshState));
            return freshState;
        }

        public CareerState LoadSavedGame()
        {
            if (!_repository.HasSave())
            {
                return null;
            }

            GameSaveSnapshot snapshot = _repository.Load();
            return snapshot?.ToState(BogotaGameCatalog.FindLootById);
        }

        public void SaveCurrentGame(CareerState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            _repository.Save(GameSaveSnapshot.FromState(state));
        }

        public void DeleteSavedGame()
        {
            _repository.DeleteSave();
        }
    }
}
