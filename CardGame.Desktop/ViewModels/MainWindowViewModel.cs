using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CardGame.Desktop.ViewModels.States;
using CardGame.Domain;
using CardGame.Domain.Builders;
using CardGame.Domain.Model.Players;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CardGame.Desktop.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private Game? _game;
    private int _nextPlayerNumber = 1;

    private IGameState _state = AddingPlayersState.Instance;

    public ObservableCollection<PlayerRow> Players { get; } = [];

    [ObservableProperty]
    private string status = "Prêt. Ajoute des joueurs.";

    public MainWindowViewModel()
    {
        NewGame();
    }

    // Petit helper pour les states
    public bool HasGame => _game is not null;

    public void SetState(IGameState state)
    {
        _state = state;

        // Important: refresh des boutons (CanExecute)
        AddPlayerAutoCommand.NotifyCanExecuteChanged();
        DealOneCardEachCommand.NotifyCanExecuteChanged();
        FlipAndEvaluateCommand.NotifyCanExecuteChanged();
    }

    // -------- COMMANDS (UI -> State) --------

    [RelayCommand]
    private void NewGame()
    {
        _game = GamePresets.HighNormal();
        Players.Clear();
        _nextPlayerNumber = 1;

        Status =
            $"Preset: High + Normal\nDeck: {_game.Deck.GetType().Name}\nEvaluator: {_game.Evaluator.GetType().Name}";

        SetState(state: AddingPlayersState.Instance);
    }

    [RelayCommand(CanExecute = nameof(CanAddPlayerAuto))]
    private void AddPlayerAuto() => _state.AddPlayer(this);

    private bool CanAddPlayerAuto() => _state.CanAddPlayer(this);

    [RelayCommand(CanExecute = nameof(CanDealOneCardEach))]
    private void DealOneCardEach() => _state.Deal(this);

    private bool CanDealOneCardEach() => _state.CanDeal(this);

    [RelayCommand(CanExecute = nameof(CanFlipAndEvaluate))]
    private void FlipAndEvaluate() => _state.Flip(this);

    private bool CanFlipAndEvaluate() => _state.CanFlip(this);

    // -------- LOGIQUE EXISTANTE (impl) --------
    // Ces méthodes sont appelées par les states (une seule source de vérité)

    internal void AddPlayerAuto_Impl()
    {
        if (_game is null)
            return;

        var playerName = $"Player {_nextPlayerNumber++}";
        var player = new Player(playerName);

        Players.Add(new PlayerRow(player));
        Status = $"{playerName} ajouté. Total: {Players.Count}";
        DealOneCardEachCommand.NotifyCanExecuteChanged();
    }

    internal void DealOneCardEach_Impl()
    {
        if (_game is null)
            return;

        if (Players.Count == 0)
        {
            Status = "Ajoute au moins 1 joueur.";
            return;
        }

        _game.Deck.Shuffle();

        foreach (var row in Players)
        {
            var card = _game.Deck.DealCard();
            row.Player.AddCardToHand(card);
            row.CardText = "🂠";
        }

        Status = "Cartes distribuées. Clique Flip + Evaluate.";
    }

    internal void FlipAndEvaluate_Impl()
    {
        if (_game is null)
            return;

        if (Players.Count == 0)
        {
            Status = "Ajoute au moins 1 joueur.";
            return;
        }

        foreach (var row in Players)
        {
            var card = row.Player.GetHandCard(0);
            card.FlipCard();
            row.CardText = $"{card.Rank} of {card.Suit}";
        }

        var domainPlayers = new List<Player>();
        foreach (var row in Players)
            domainPlayers.Add(row.Player);

        var winner = _game.Evaluator.EvaluateWinner(domainPlayers);

        Status = $"Winner: {winner.Name}";

        ReturnAllCardsToDeck_Impl();
    }

    internal void ReturnAllCardsToDeck_Impl()
    {
        if (_game is null)
            return;

        foreach (var row in Players)
        {
            try
            {
                var card = row.Player.RemoveHandCard(0);
                _game.Deck.ReturnCard(card);
            }
            catch (ArgumentOutOfRangeException)
            {
                // pas de carte, on ignore
            }
        }
    }
}
