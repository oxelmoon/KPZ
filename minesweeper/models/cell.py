class Cell:
    """Клітинка поля. Стан змінюється лише через методи (Encapsulate Field)."""

    __slots__ = ("_row", "_col", "_is_mine", "_is_revealed", "_is_flagged", "_adjacent")

    def __init__(self, row: int, col: int) -> None:
        self._row = row
        self._col = col
        self._is_mine = False
        self._is_revealed = False
        self._is_flagged = False
        self._adjacent = 0

    row = property(lambda self: self._row)
    col = property(lambda self: self._col)
    is_mine = property(lambda self: self._is_mine)
    is_revealed = property(lambda self: self._is_revealed)
    is_flagged = property(lambda self: self._is_flagged)
    adjacent_mines = property(lambda self: self._adjacent)

    def place_mine(self) -> None:
        self._is_mine = True

    def set_adjacent_mines(self, count: int) -> None:
        self._adjacent = count

    def reveal(self) -> bool:
        """Відкриває клітинку. False, якщо вона вже відкрита або має прапорець."""
        if self._is_revealed or self._is_flagged:
            return False
        self._is_revealed = True
        return True

    def toggle_flag(self) -> bool:
        if self._is_revealed:
            return False
        self._is_flagged = not self._is_flagged
        return True
