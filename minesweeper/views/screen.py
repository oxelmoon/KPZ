import pygame

from constants import PANEL_SIZE
from views.themes import THEMES
from views.ui import draw_text


class Screen:
    """Базовий клас екрана: App викликає ці методи у головному циклі."""

    size = PANEL_SIZE
    title = "Minesweeper — Сапер"

    def __init__(self, app) -> None:
        self.app = app

    @property
    def theme(self) -> dict:
        return THEMES[self.app.settings.settings.theme]

    def on_enter(self) -> None: ...
    def on_exit(self) -> None: ...
    def handle_event(self, event: pygame.event.Event) -> None: ...
    def update(self, dt: float) -> None: ...
    def draw(self, surface: pygame.Surface) -> None: ...

    def draw_title(self, surface, text, y=60) -> None:
        draw_text(surface, text, 38, self.theme["accent"], (self.size[0] // 2, y), bold=True)
