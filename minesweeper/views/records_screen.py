import pygame

from constants import LEADERBOARD_SIZE, RANKED_DIFFICULTIES
from factories.game_factory import PRESETS
from utils.formatting import format_seconds
from views.screen import Screen
from views.ui import Button, draw_text, handle_buttons

COLUMNS = (("№", 60, "midleft"), ("Гравець", 120, "midleft"), ("Час", 400, "midleft"), ("Дата", 520, "midleft"))


class RecordsScreen(Screen):
    def __init__(self, app, tab: str = "easy") -> None:
        super().__init__(app)
        self.tab = tab
        self.back = Button((220, 555, 200, 44), "Назад", lambda: app.go("menu"))
        self._build()

    def _build(self) -> None:
        self.tabs = [Button((60 + i * 175, 105, 165, 40), PRESETS[key]().title, lambda k=key: self._select(k),
                            active=(key == self.tab)) for i, key in enumerate(RANKED_DIFFICULTIES)]

    def _select(self, key: str) -> None:
        self.tab = key
        self._build()

    def handle_event(self, event) -> None:
        if handle_buttons(self.tabs + [self.back], event):
            return
        if event.type == pygame.KEYDOWN and event.key == pygame.K_ESCAPE:
            self.app.go("menu")

    def draw(self, surface) -> None:
        theme = self.theme
        surface.fill(theme["bg"])
        self.draw_title(surface, "Таблиця рекордів")
        for button in self.tabs + [self.back]:
            button.draw(surface, theme)
        for text, x, anchor in COLUMNS:
            draw_text(surface, text, 18, theme["muted"], (x, 175), anchor, bold=True)
        pygame.draw.line(surface, theme["shadow"], (50, 190), (590, 190), 2)
        rows = self.app.records.top(self.tab)
        if not rows:
            draw_text(surface, "Рекордів ще немає — перемагайте!", 20, theme["muted"], (320, 300))
        for i in range(min(len(rows), LEADERBOARD_SIZE)):
            row, y = rows[i], 215 + i * 31
            color = theme["accent"] if i == 0 else theme["text"]
            draw_text(surface, i + 1, 19, color, (60, y), "midleft", bold=(i == 0))
            draw_text(surface, row["player"], 19, color, (120, y), "midleft")
            draw_text(surface, format_seconds(row["seconds"]), 19, color, (400, y), "midleft")
            draw_text(surface, row["date"], 17, theme["muted"], (520, y), "midleft")
