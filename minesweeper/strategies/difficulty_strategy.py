"""Патерн Strategy: кожен рівень складності — окрема стратегія (OCP)."""
from abc import ABC, abstractmethod


class DifficultyStrategy(ABC):
    key: str = ""
    title: str = ""
    ranked: bool = True          # чи потрапляють результати в таблицю рекордів

    @property
    @abstractmethod
    def rows(self) -> int: ...

    @property
    @abstractmethod
    def cols(self) -> int: ...

    @property
    @abstractmethod
    def mines(self) -> int: ...

    @property
    def description(self) -> str:
        return f"{self.title} — {self.cols}×{self.rows}, {self.mines} мін"


class _PresetStrategy(DifficultyStrategy):
    ROWS = COLS = MINES = 0
    rows = property(lambda self: self.ROWS)
    cols = property(lambda self: self.COLS)
    mines = property(lambda self: self.MINES)


class EasyStrategy(_PresetStrategy):
    key, title = "easy", "Легка"
    ROWS, COLS, MINES = 9, 9, 10


class MediumStrategy(_PresetStrategy):
    key, title = "medium", "Середня"
    ROWS, COLS, MINES = 16, 16, 40


class HardStrategy(_PresetStrategy):
    key, title = "hard", "Важка"
    ROWS, COLS, MINES = 16, 30, 99       # 30 стовпців × 16 рядків
