using System;
using CardGame.Domain;

namespace CardGame.Desktop.ViewModels;

public sealed record PresetOption(string Name, Func<Game> Build);
