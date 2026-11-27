from constants import (CUSTOM_MAX_COLS, CUSTOM_MAX_ROWS, CUSTOM_MIN_COLS, CUSTOM_MIN_ROWS)
from models.game_settings import clamp, max_mines_for
from strategies.difficulty_strategy import DifficultyStrategy


class CustomDifficultyStrategy(DifficultyStrategy):
    key, title, ranked = "custom", "Власна", False

    def __init__(self, rows: int, cols: int, mines: int) -> None:
        self._rows = clamp(rows, CUSTOM_MIN_ROWS, CUSTOM_MAX_ROWS)
        self._cols = clamp(cols, CUSTOM_MIN_COLS, CUSTOM_MAX_COLS)
        self._mines = clamp(mines, 1, max_mines_for(self._rows, self._cols))

    rows = property(lambda self: self._rows)
    cols = property(lambda self: self._cols)
    mines = property(lambda self: self._mines)
