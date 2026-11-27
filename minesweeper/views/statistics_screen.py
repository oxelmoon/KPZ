import pygame

from constants import ALL_DIFFICULTIES
from factories.game_factory import PRESETS
from services.statistics_service import StatisticsService
from utils.formatting import format_seconds
from views.screen import Screen
from views.ui import Button, draw_text, handle_buttons

HEADERS = (("Складність", 40, "midleft"), ("Ігор", 235, "center"), ("Перемог", 305, "center"),
           ("Поразок", 385, "center"), ("Виграш", 465, "center"), ("Кращий час", 555, "center"))


class StatisticsScreen(Screen):
    def __init__(self, app) -> None:
        super().__init__(app)
        self._confirm = False
        self.back = Button((120, 555, 180, 44), "Назад", lambda: app.go("menu"))
        self.reset = Button((340, 555, 180, 44), "Скинути", self._reset)

    def _reset(self) -> None:
        if self._confirm:
            self.app.stats.reset()
            self._confirm = False
            self.reset.text = "Скинути"
        else:
            self._confirm = True
            self.reset.text = "Підтвердити?"

    def handle_event(self, event) -> None:
        if handle_buttons([self.back, self.reset], event):
            return
        if event.type == pygame.KEYDOWN and event.key == pygame.K_ESCAPE:
            self.app.go("menu")

    def draw(self, surface) -> None:
        theme, stats = self.theme, self.app.stats
        surface.fill(theme["bg"])
        self.draw_title(surface, "Статистика")
        for text, x, anchor in HEADERS:
            draw_text(surface, text, 16, theme["muted"], (x, 120), anchor, bold=True)
        pygame.draw.line(surface, theme["shadow"], (30, 135), (610, 135), 2)
        data = stats.get_all()
        for i, key in enumerate(ALL_DIFFICULTIES):
            e, y = data[key], 165 + i * 42
            title = PRESETS[key]().title if key in PRESETS else "Власна"
            draw_text(surface, title, 20, theme["text"], (40, y), "midleft")
            for value, x in ((e["played"], 235), (e["won"], 305), (e["lost"], 385),
                             (f"{StatisticsService.win_rate(e):.0f}%", 465), (format_seconds(e["best_time"]), 555)):
                draw_text(surface, value, 19, theme["text"], (x, y))
        totals = stats.totals()
        pygame.draw.line(surface, theme["shadow"], (30, 335), (610, 335), 2)
        draw_text(surface, "Разом", 20, theme["accent"], (40, 365), "midleft", bold=True)
        for value, x in ((totals["played"], 235), (totals["won"], 305), (totals["lost"], 385),
                         (f"{StatisticsService.win_rate(totals):.0f}%", 465)):
            draw_text(surface, value, 19, theme["accent"], (x, 365), bold=True)
        draw_text(surface, f"Загальний час у грі: {format_seconds(totals['total_time'])}", 19,
                  theme["muted"], (320, 420))
        for button in (self.back, self.reset):
            button.draw(surface, theme)
