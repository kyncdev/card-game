# Card Game: Run a Small Game Studio

A swipe-card game made with Unity and C#. You run a small game studio. Your team brings you decisions one card at a time: swipe right to say yes, swipe left to say no. Every choice changes your studio's money, team morale, player satisfaction and time left until the deadline.

> Work in progress. I'm building this to learn Unity and C#, and I add features step by step.

## How it plays

- A card shows who is talking (designer, developer, producer) and what they want.
- **Swipe right** to accept, **swipe left** to refuse.
- Each card changes four stats:

| Stat | Meaning |
| --- | --- |
| Para (Money) | Studio budget |
| Moral (Morale) | How the team feels |
| Memnuniyet (Satisfaction) | How happy players are |
| Zaman (Time) | Time left until release |

Example: the designer asks to polish the graphics. Saying yes makes players happier but costs money and time. Saying no saves money but hurts the designer's morale.

## What works now

- Dragging the card left and right with the mouse or a finger. The card tilts while dragging and snaps back on release.
- A swipe past 300 units counts as a decision.
- Cards are stored in a list and edited in the Unity Inspector: speaker, question, and the stat changes for each side.
- Stats update after every decision and the next card appears.

## Planned

- [ ] Game over when a stat drops to zero
- [ ] A hidden **code quality** stat: shortcuts lower it, and when it gets too low, bug cards start appearing ("The game crashed, players are angry")
- [ ] Release day: a review score based on your choices, then on to the next game
- [ ] Recurring characters who react if you keep refusing them
- [ ] Icons and art instead of plain text

## Scripts

| Script | What it does |
| --- | --- |
| `KartSurukle.cs` | Handles dragging and tilting the card, and decides whether it was swiped left or right |
| `OyunYonetici.cs` | Holds the card list and the four stats, applies each decision and shows the next card |

## Opening the project

1. Clone or download this repository.
2. In Unity Hub, choose **Add → Add project from disk** and select the folder.
3. Open it with Unity 6.
4. Open the main scene in `Assets/Scenes` and press Play.

The screen is set up for portrait phones (1080 × 1920).

## About

Made by [Serdar Acar](https://github.com/kyncdev), Game Development and Programming student at Istanbul Arel University.

I wrote the code myself while learning. I used Claude as a tutor to explain concepts and help me find bugs.
