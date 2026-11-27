import random
from enum import Enum
from typing import Iterator

from models.cell import Cell
from utils.observer import Subject


class GameState(Enum):
    READY = "ready"
    PLAYING = "playing"
    WON = "won"
    LOST = "lost"


class GameBoard(Subject):
    """Ігрове поле й уся логіка гри. Події: started, revealed, flagged, won, lost."""

    def __init__(self, rows: int, cols: int, mines: int, rng: random.Random | None = None):
        super().__init__()
        if rows < 2 or cols < 2:
            raise ValueError("Поле надто маленьке")
        if not 1 <= mines <= rows * cols - 1:
            raise ValueError("Некоректна кількість мін")
        self._rows, self._cols, self._mines = rows, cols, mines
        self._rng = rng or random.Random()
        self._cells = [[Cell(r, c) for c in range(cols)] for r in range(rows)]
        self._state = GameState.READY
        self._exploded: tuple[int, int] | None = None

    # ---------- властивості ----------
    rows = property(lambda self: self._rows)
    cols = property(lambda self: self._cols)
    mines = property(lambda self: self._mines)
    state = property(lambda self: self._state)
    exploded = property(lambda self: self._exploded)

    @property
    def is_finished(self) -> bool:
        return self._state in (GameState.WON, GameState.LOST)

    @property
    def flags_count(self) -> int:
        return sum(c.is_flagged for row in self._cells for c in row)

    @property
    def mines_left(self) -> int:
        return self._mines - self.flags_count

    def cell(self, row: int, col: int) -> Cell:
        return self._cells[row][col]

    def in_bounds(self, row: int, col: int) -> bool:
        return 0 <= row < self._rows and 0 <= col < self._cols

    def neighbors(self, row: int, col: int) -> Iterator[Cell]:
        for dr in (-1, 0, 1):
            for dc in (-1, 0, 1):
                if (dr or dc) and self.in_bounds(row + dr, col + dc):
                    yield self._cells[row + dr][col + dc]

    # ---------- дії гравця ----------
    def reveal(self, row: int, col: int) -> bool:
        if self.is_finished or not self.in_bounds(row, col):
            return False
        cell = self._cells[row][col]
        if cell.is_revealed or cell.is_flagged:
            return False
        self._ensure_started(row, col)
        self._open(cell)
        self._after_move()
        return True

    def toggle_flag(self, row: int, col: int) -> bool:
        if self.is_finished or not self.in_bounds(row, col):
            return False
        if self._cells[row][col].toggle_flag():
            self.notify("flagged")
            return True
        return False

    def chord(self, row: int, col: int) -> bool:
        """Відкриває сусідні клітинки навколо числа, якщо прапорців достатньо."""
        if self.is_finished or not self.in_bounds(row, col):
            return False
        cell = self._cells[row][col]
        if not cell.is_revealed or cell.adjacent_mines == 0:
            return False
        around = list(self.neighbors(row, col))
        if sum(n.is_flagged for n in around) != cell.adjacent_mines:
            return False
        for n in around:
            self._open(n)
        self._after_move()
        return True

    # ---------- внутрішня логіка ----------
    def _ensure_started(self, row: int, col: int) -> None:
        if self._state is GameState.READY:
            self._place_mines(row, col)
            self._state = GameState.PLAYING
            self.notify("started")

    def _place_mines(self, safe_row: int, safe_col: int) -> None:
        """Міни розставляються після першого кліку: перший хід завжди безпечний."""
        safe = {(safe_row, safe_col)} | {(n.row, n.col) for n in self.neighbors(safe_row, safe_col)}
        positions = [(r, c) for r in range(self._rows) for c in range(self._cols)]
        candidates = [p for p in positions if p not in safe]
        if len(candidates) < self._mines:
            candidates = [p for p in positions if p != (safe_row, safe_col)]
        for r, c in self._rng.sample(candidates, self._mines):
            self._cells[r][c].place_mine()
        self._compute_adjacent()

    def _compute_adjacent(self) -> None:
        for r in range(self._rows):
            for c in range(self._cols):
                count = sum(n.is_mine for n in self.neighbors(r, c))
                self._cells[r][c].set_adjacent_mines(count)

    def _open(self, cell: Cell) -> None:
        if cell.is_revealed or cell.is_flagged:
            return
        if cell.is_mine:
            cell.reveal()
            self._exploded = (cell.row, cell.col)
            self._state = GameState.LOST
            return
        self._flood_reveal(cell)

    def _flood_reveal(self, start: Cell) -> None:
        stack = [start]
        while stack:
            cell = stack.pop()
            if not cell.reveal():
                continue
            if cell.adjacent_mines == 0:
                stack.extend(n for n in self.neighbors(cell.row, cell.col)
                             if not n.is_revealed and not n.is_flagged)

    def _after_move(self) -> None:
        if self._state is GameState.LOST:
            self.notify("lost")
            return
        self.notify("revealed")
        if self._all_safe_revealed():
            self._win()

    def _all_safe_revealed(self) -> bool:
        return all(c.is_revealed or c.is_mine for row in self._cells for c in row)

    def _win(self) -> None:
        self._state = GameState.WON
        for row in self._cells:
            for c in row:
                if c.is_mine and not c.is_flagged:
                    c.toggle_flag()
        self.notify("won")

    # ---------- серіалізація ----------
    def to_dict(self) -> dict:
        def collect(pred):
            return [[c.row, c.col] for row in self._cells for c in row if pred(c)]
        return {
            "rows": self._rows, "cols": self._cols, "mines": self._mines,
            "state": self._state.value,
            "mine_cells": collect(lambda c: c.is_mine),
            "revealed": collect(lambda c: c.is_revealed),
            "flagged": collect(lambda c: c.is_flagged),
            "exploded": list(self._exploded) if self._exploded else None,
        }

    @classmethod
    def from_dict(cls, data: dict) -> "GameBoard":
        board = cls(data["rows"], data["cols"], data["mines"])
        for r, c in data["mine_cells"]:
            board._cells[r][c].place_mine()
        board._compute_adjacent()
        for r, c in data["revealed"]:
            board._cells[r][c].reveal()
        for r, c in data["flagged"]:
            board._cells[r][c].toggle_flag()
        board._state = GameState(data["state"])
        board._exploded = tuple(data["exploded"]) if data.get("exploded") else None
        return board
