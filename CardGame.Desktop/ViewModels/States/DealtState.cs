namespace CardGame.Desktop.ViewModels.States;

public sealed class DealtState : IGameState
{
    public static DealtState Instance { get; } = new();

    private DealtState() { }

    public void AddPlayer(MainWindowViewModel vm)
    {
        // Not operational
    }

    public void Deal(MainWindowViewModel vm)
    {
        // Not operational
    }

    public void Flip(MainWindowViewModel vm)
    {
        vm.FlipAndEvaluate_Impl();
        vm.SetState(state: RevealedState.Instance);
    }

    public bool CanAddPlayer(MainWindowViewModel vm) => false;

    public bool CanDeal(MainWindowViewModel vm) => false;

    public bool CanFlip(MainWindowViewModel vm) => vm.HasGame && vm.Players.Count > 0;
}
