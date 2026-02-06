# Rôle du projet

Coeur de l'application qui va s'occuper de toute la logique métier (cartes, decks, joueurs, règles d’évaluation, presets de parties)

# Organisation (dossiers)
- Model/
  - Cards : cartes avec un rang (Rank) et une couleur (Suit)
  - Decks : ensemble de plusieurs cartes différentes
  - Players : informations d'un joueur avec les cartes qu'il possède
- Rules/Evaluators/ : Plusieurs évaluators permettant d'implémenter les règles du jeu
- Builders/ : 
  - GamePreset : construit une partie à partir d’un couple (DeckType, EvaluatorType)
  - GamePresets : presets prêts à l’emploi (HighNormal, LowNormal, …)
  - IGameRecipe : contrat de construction

# Points d’entrée utilisés par l’UI
- Game, GamePreset, GamePresets

# Patterns présents

- Factory (DeckFactory, EvaluatorFactory)
- Builder/Recipe (GamePreset / GamePresets)