# Rôle du projet

Application en MVVN qui va consommer le domain (CardGame.domain) afin d'afficher une application visible et interractive pour l'utilisateur

# MVVM dans ce projet
- Views/ : MainWindow.axaml + .cs, informations et initialisation de la fenêtre principale
- ViewModels/
  - MainWindowViewModel : logique de présentation (commands, état, statut)
  - PlayerRaw : modèle de ligne affichable (ObservableObject)
  - PresetOption
  - ViewModelBase
  - States/ : différents états dans lesquels l'application peut être
- Binding = Command, ItemsSource, SelectedItem, etc.

# Workflow utilisateur

- NewGame → AddPlayer → Deal → Flip/Evaluate

# Patterns présents

- MainWindowViewModel