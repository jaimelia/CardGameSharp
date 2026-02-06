# CardGameSharp

> **Objectif du dépôt** : point de départ pédagogique (code volontairement « sobre ») pour introduire **qualité logicielle**, **tests**, **CI/CD (GitLab CI)**, **conteneurisation**, et **métriques**, à partir d’un mini-projet .NET réaliste.

⚠️ Ce README **n’est pas un tutoriel d’installation** : un guide dédié (Windows/macOS) sera fourni séparément.

---

## Vue d’ensemble

Le dépôt contient un **jeu de cartes minimal** structuré en **couches** :

- **CardGame.Domain** : le cœur métier (cartes, decks, joueurs, règles d’évaluation, presets de parties).
- **CardGame.Desktop** : une application **Avalonia** (UI desktop) en **MVVM** qui consomme le domaine.
- **CardGame.Tests** : projet de tests (xUnit) servant de base pour introduire tests unitaires, non-régression, couverture, etc.

Le but pédagogique n’est pas de “faire un gros jeu”, mais d’avoir une base claire pour travailler :

- architecture,
- pratiques de dev pro,
- automatisation (build/test/quality gates),
- livraison.

---

## Organisation du code

### 1) `CardGame.Domain` — Métier (Domain)

**Responsabilité** : règles du jeu et objets métier, **sans dépendance UI**.

Arborescence principale :

- `Model/Cards/`
  - `Card`, `Rank`, `Suit`

- `Model/Decks/`
  - `Deck` (+ `Shuffle`, `DealCard`, `ReturnCard`)
  - `NormalDeck`, `SmallDeck`, `TestDeck`
  - `DeckFactory`, `DeckType`

- `Model/Players/`
  - `Player`, `Hand`

- `Rules/Evaluators/`
  - `IGameEvaluator`
  - `HighCardGameEvaluator`, `LowCardGameEvaluator`
  - `EvaluatorFactory`, `EvaluatorType`

- `Builders/`
  - `GamePreset` : construit une partie à partir d’un couple (DeckType, EvaluatorType)
  - `GamePresets` : presets prêts à l’emploi (HighNormal, LowNormal, …)
  - `IGameRecipe` : contrat de construction

- `Game.cs`
  - agrège `Deck` + `IGameEvaluator`

**Point clé** : le domaine ne connaît ni Avalonia, ni MVVM, ni des éléments de présentation.

### 2) `CardGame.Desktop` — Présentation (Avalonia + MVVM)

**Responsabilité** : interaction utilisateur, binding, commandes, affichage.

- `Views/`
  - `MainWindow.axaml` + `.cs` (View)

- `ViewModels/`
  - `MainWindowViewModel` : logique de présentation (commands, état, statut)
  - `PlayerRow` : modèle de ligne affichable (ObservableObject)
  - `ViewModelBase`

- `ViewModels/States/` _(si activé)_
  - `IGameState`, `AddingPlayersState`, `DealtState`, `RevealedState`

**Workflow UI actuel (simplifié)** :

1. **NewGame** → crée un `Game` via un preset (ex: `HighNormal`).
2. **AddPlayerAuto** → crée des joueurs “Player 1…N” (pas de saisie utilisateur pour l’instant).
3. **DealOneCardEach** → mélange le deck puis distribue 1 carte par joueur.
4. **FlipAndEvaluate** → retourne les cartes, calcule le gagnant avec l’évaluateur, puis remet les cartes dans le deck.

### 3) `CardGame.Tests` — Tests

**Responsabilité** : tests automatisés (unitaires au départ), base pour la non-régression.

Actuellement : projet en place, contenu minimal à enrichir.

---

## Pourquoi ce projet est un bon support de cours

Ce code sert de **socle** pour introduire progressivement :

- **Intégration continue & construction automatique** (équivalent Maven côté Java, mais en .NET : `dotnet restore/build/test`).
- **Tests unitaires**, stratégie de test, **non-régression**.
- **Mocks** / fakes quand les dépendances deviennent plus complexes.
- **Serveur d’intégration** : pipeline GitLab CI (jobs, artifacts, caches).
- **Docker pour la livraison** : packaging et exécution reproductible.
- **Métriques de qualité** : lint/format, analyzers, coverage, quality gates.
- _(optionnel)_ **tests d’intégration** et scénarios end-to-end.

Le jeu est volontairement simple : cela permet de se concentrer sur la **qualité** plutôt que sur la complexité fonctionnelle.

---

## Phase d’exploration (prévue)

Avant d’automatiser et de mesurer, les étudiants devront comprendre **l’écosystème** :

- `.NET SDK` / `dotnet` CLI
- structure solution `.sln` / projets `.csproj`
- packages NuGet
- Avalonia + MVVM (binding, commands, validation)
- outillage (Rider / Neovim, débogage, logs)

Un document séparé décrira l’installation et l’exécution sur Windows/macOS.

---

## Exécution (rappel minimal)

_(Détails complets dans le tutoriel dédié.)_

- Construire la solution :
  - `dotnet build CardGame.sln`

- Lancer l’app desktop :
  - `dotnet run --project CardGame.Desktop`

---

## Travail restant (ce que le cours va faire émerger)

Le dépôt est un **point de départ**. Le cours/TD guidera les ajouts suivants :

### Qualité de code

- conventions de nommage et visibilité (fields vs properties)
- commentaires utiles (intention), documentation XML quand pertinent
- séparation domaine / présentation
- duplication et dette technique (refactorings ciblés)

### Tests

- tests unitaires sur `Deck.Shuffle`, `DealCard`, factories, evaluators
- tests de non-régression (scénarios de partie)
- introduction progressive des mocks si besoin

### CI GitLab

- pipeline `build` + `test`
- cache NuGet
- artifacts (résultats tests, rapports)
- règles (branches, merge requests)

### Docker (livraison)

- conteneurisation (au moins pour build/test)
- image reproductible et exécutable

### Métriques

- format/lint (ex: dotnet format, analyzers)
- coverage (ex: coverlet)
- rapports (HTML/JSON) consommables dans la CI

---

## Lien du dépôt

> **GitLab** : https://iut-git.unice.fr/pimbert/cardgamesharp.git

---

## Contact / encadrement

- Responsable du module : **Khouloud Maala** (à confirmer)
- Dépôt maintenu pour support de CM/TD (qualité, tests, CI/CD)
