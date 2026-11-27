from dataclasses import asdict, dataclass, replace

from constants import (CELL_SIZES, CUSTOM_MAX_COLS, CUSTOM_MAX_ROWS, CUSTOM_MIN_COLS,
                       CUSTOM_MIN_ROWS, DEFAULT_CELL_SIZE, DEFAULT_PLAYER, MAX_NAME_LENGTH)

THEME_NAMES = ("classic", "dark", "ocean")


def clamp(value, low, high):
    return max(low, min(high, value))


def max_mines_for(rows: int, cols: int) -> int:
    return max(1, rows * cols // 2)


@dataclass(frozen=True)
class GameSettings:
    player_name: str = DEFAULT_PLAYER
    theme: str = "classic"
    cell_size: int = DEFAULT_CELL_SIZE
    sound_enabled: bool = True
    custom_rows: int = 12
    custom_cols: int = 12
    custom_mines: int = 20

    def validated(self) -> "GameSettings":
        rows = clamp(int(self.custom_rows), CUSTOM_MIN_ROWS, CUSTOM_MAX_ROWS)
        cols = clamp(int(self.custom_cols), CUSTOM_MIN_COLS, CUSTOM_MAX_COLS)
        return replace(
            self,
            player_name=(str(self.player_name).strip()[:MAX_NAME_LENGTH] or DEFAULT_PLAYER),
            theme=self.theme if self.theme in THEME_NAMES else "classic",
            cell_size=self.cell_size if self.cell_size in CELL_SIZES else DEFAULT_CELL_SIZE,
            sound_enabled=bool(self.sound_enabled),
            custom_rows=rows, custom_cols=cols,
            custom_mines=clamp(int(self.custom_mines), 1, max_mines_for(rows, cols)),
        )

    def to_dict(self) -> dict:
        return asdict(self)

    @classmethod
    def from_dict(cls, data: dict) -> "GameSettings":
        known = {k: v for k, v in (data or {}).items() if k in cls.__dataclass_fields__}
        try:
            return cls(**known).validated()
        except (TypeError, ValueError):
            return cls()
