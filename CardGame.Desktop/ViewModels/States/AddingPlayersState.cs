namespace CardGame.Desktop.ViewModels.States;

public sealed class AddingPlayersState : IGameState
{
    public static AddingPlayersState Instance { get; } = new();

    private AddingPlayersState() { }

    public void AddPlayer(MainWindowViewModel vm) => vm.AddPlayerAuto_Impl();

    public void Deal(MainWindowViewModel vm)
    {
        vm.DealOneCardEach_Impl();
        vm.SetState(state: DealtState.Instance);
    }

    public void Flip(MainWindowViewModel vm)
    {
        //Not operational
    }

    public bool CanAddPlayer(MainWindowViewModel vm) => vm.HasGame;

    public bool CanDeal(MainWindowViewModel vm) => vm.HasGame && vm.Players.Count > 1;

    public bool CanFlip(MainWindowViewModel vm) => false;
}
