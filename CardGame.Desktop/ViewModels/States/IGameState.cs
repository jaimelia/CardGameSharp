namespace CardGame.Desktop.ViewModels.States;

public interface IGameState
{
    void AddPlayer(MainWindowViewModel vm);
    void Deal(MainWindowViewModel vm);
    void Flip(MainWindowViewModel vm);

    bool CanAddPlayer(MainWindowViewModel vm);
    bool CanDeal(MainWindowViewModel vm);
    bool CanFlip(MainWindowViewModel vm);
}
