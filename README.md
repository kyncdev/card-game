# Card Game: Run a Small Game Studio

A swipe-card game made with Unity and C#. You run a small game studio. Your team brings you decisions one card at a time: swipe right to say yes, swipe left to say no. Every choice changes your studio's money, team morale, player satisfaction and time left until the deadline. If any of them hits zero, the studio goes under.

> Work in progress. I'm building this to learn Unity and C#, and I add features step by step.

## How it plays

- A card shows who is talking (designer, developer, producer, community manager, sound designer) and what they want.
- **Swipe right** to accept, **swipe left** to refuse.
- While you drag the card, the stats it will change light up: **green** if it goes up, **red** if it goes down.
- Each card changes four stats:

| Stat | Meaning |
| --- | --- |
| Para (Money) | Studio budget |
| Moral (Morale) | How the team feels |
| Memnuniyet (Satisfaction) | How happy players are |
| Zaman (Time) | Time left until release |

Example: the developer wants to move the project from Unity to Unreal. Saying yes makes the game look better and players happier, but it costs a lot of money, time and team morale. Saying no keeps things as they are, but the developer is a little disappointed.

## What works now

- **Swiping:** drag the card with the mouse or a finger. It tilts while you drag and snaps back when released. A swipe past 300 units counts as a decision.
- **Stat preview:** once the card is dragged more than 50 units, the stats it would change turn green or red.
- **Cards:** six cards, each edited in the Unity Inspector with a speaker, a question, and the stat changes for each side.
- **Random order:** cards come in random order, and the same card never appears twice in a row.
- **Game over:** when any stat drops to zero or below, swiping is locked and the card shows "Stüdyo battı!" (The studio went bankrupt).
- **Score:** the game counts how many cards you survived.
- **High score:** the best score is saved with `PlayerPrefs`, so it stays after the game is closed.
- **Restart:** a restart button appears only after game over. It resets the stats and the score and starts a new run.

## Planned

- [ ] A hidden **code quality** stat: shortcuts lower it, and when it gets too low, bug cards start appearing ("The game crashed, players are angry")
- [ ] Release day: a review score based on your choices, then on to the next game
- [ ] Recurring characters who react if you keep refusing them
- [ ] Shuffle the cards like a deck, so every card appears once before any repeats
- [ ] More cards, icons and art instead of plain text

## Scripts

| Script | What it does |
| --- | --- |
| `KartSurukle.cs` | Drags and tilts the card, sends the drag distance for the stat preview, and decides whether the card was swiped left or right |
| `OyunYonetici.cs` | Holds the cards and the four stats, applies each decision, picks the next card, checks for game over, and keeps the score and high score |

Main functions in `OyunYonetici.cs`:

| Function | What it does |
| --- | --- |
| `Sec(bool sag)` | Applies the chosen side, picks a new random card, checks for game over |
| `Goster()` | Writes the current card and stats to the screen |
| `Onizle(float fark)` | Colors the stats while the card is being dragged |
| `Boya(TMP_Text t, int deger)` | Turns a stat green, red or white |
| `YenidenBasla()` | Resets everything for a new run |

## Opening the project

1. Clone or download this repository.
2. In Unity Hub, choose **Add → Add project from disk** and select the folder.
3. Open it with Unity 6.
4. Open `Assets/Scenes/SampleScene` and press Play.

The screen is set up for portrait phones (1080 × 1920). To reset the high score in the editor, use **Edit → Clear All PlayerPrefs**.

## About

Made by [Serdar Acar](https://github.com/kyncdev), Game Development and Programming student at Istanbul Arel University.

I wrote the code myself while learning. I used Claude as a tutor to explain concepts and help me find bugs.
