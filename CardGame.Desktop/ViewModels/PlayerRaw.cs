using CardGame.Domain.Model.Players;
using CommunityToolkit.Mvvm.ComponentModel;

namespace CardGame.Desktop.ViewModels;

public partial class PlayerRow(Player player) : ObservableObject
{
    public Player Player { get; } = player;

    public string Name => Player.Name;

    [ObservableProperty]
    private string cardText = "🂠";
}
