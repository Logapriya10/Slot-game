Slot Game

Game Overview
A 2D slot machine game built with Unity 6 (6000.3.18f1).
The player spins three reels and wins when all symbols match.

- Random (RNG) spin results
- Smooth reel animation
- Payouts for winning spins
Instructions to Run WebGL Build
1. Clone or download this repository.
2. Open a terminal in `Build/WebGL`.
3. Run `python -m http.server 8000`.
4. Open `http://localhost:8000` in a browser.



My Thought Process and Approach
Scripts: separate classes for reel movement, random results, payouts and UI.
Spin: the result is picked first, then each reel animates and stops on it, one after another.
Payouts:a win needs three matching symbols. The payout is the bet multiplied by that symbol's value.
Challenge solved: symbols were hidden behind the machine, so I fixed the sprite drawing order (Order in Layer).