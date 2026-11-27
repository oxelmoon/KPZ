import random
import sys
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

from models.game_board import GameBoard, GameState
from strategies.difficulty_strategy import EasyStrategy, HardStrategy, MediumStrategy


def make_board(rows=9, cols=9, mines=10, seed=1):
    return GameBoard(rows, cols, mines, rng=random.Random(seed))


class BoardTests(unittest.TestCase):
    def test_presets(self):
        self.assertEqual((EasyStrategy().rows, EasyStrategy().cols, EasyStrategy().mines), (9, 9, 10))
        self.assertEqual((MediumStrategy().rows, MediumStrategy().cols, MediumStrategy().mines), (16, 16, 40))
        self.assertEqual((HardStrategy().cols, HardStrategy().rows, HardStrategy().mines), (30, 16, 99))

    def test_first_click_is_safe_and_mines_count(self):
        for seed in range(30):
            b = make_board(seed=seed)
            b.reveal(4, 4)
            self.assertNotEqual(b.state, GameState.LOST)
            self.assertEqual(sum(b.cell(r, c).is_mine for r in range(9) for c in range(9)), 10)
            self.assertEqual(b.cell(4, 4).adjacent_mines, 0)

    def test_flag_and_counter(self):
        b = make_board()
        b.toggle_flag(0, 0)
        self.assertEqual(b.mines_left, 9)
        b.toggle_flag(0, 0)
        self.assertEqual(b.mines_left, 10)

    def test_lose_and_win(self):
        b = make_board()
        b.reveal(4, 4)
        mine = next(b.cell(r, c) for r in range(9) for c in range(9) if b.cell(r, c).is_mine)
        b.reveal(mine.row, mine.col)
        self.assertEqual(b.state, GameState.LOST)

        w = make_board(seed=5)
        w.reveal(4, 4)
        for r in range(9):
            for c in range(9):
                if not w.cell(r, c).is_mine:
                    w.reveal(r, c)
        self.assertEqual(w.state, GameState.WON)

    def test_serialization_roundtrip(self):
        b = make_board()
        b.reveal(4, 4)
        b.toggle_flag(0, 0)
        copy = GameBoard.from_dict(b.to_dict())
        self.assertEqual(copy.to_dict(), b.to_dict())

    def test_observer(self):
        events = []
        b = make_board()
        for ev in ("started", "revealed", "flagged"):
            b.subscribe(ev, lambda ev=ev, **_: events.append(ev))
        b.toggle_flag(0, 0)
        b.reveal(4, 4)
        self.assertEqual(events[:2], ["flagged", "started"])
        self.assertIn("flagged", events)


if __name__ == "__main__":
    unittest.main()
