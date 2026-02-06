namespace CardGame.Desktop.ViewModels.States;

public sealed class RevealedState : IGameState
{
    public static RevealedState Instance { get; } = new();

    private RevealedState() { }

    public void AddPlayer(MainWindowViewModel vm)
    {
        // Not operational
    }

    public void Deal(MainWindowViewModel vm)
    {
        // Ici: soit on autorise un nouveau deal direct (sans new game), soit on refuse.
        // Je choisis: autoriser -> on redistribue et on revient à Dealt.
        vm.DealOneCardEach_Impl();
        vm.SetState(state: DealtState.Instance);
    }

    public void Flip(MainWindowViewModel vm)
    {
        // Not operational
    }

    public bool CanAddPlayer(MainWindowViewModel vm) => false;

    public bool CanDeal(MainWindowViewModel vm) => vm.HasGame && vm.Players.Count > 0;

    public bool CanFlip(MainWindowViewModel vm) => false;
}
