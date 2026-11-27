import pygame

from constants import CELL_SIZES, CUSTOM_MAX_COLS, CUSTOM_MAX_ROWS, CUSTOM_MIN_COLS, CUSTOM_MIN_ROWS
from models.game_settings import THEME_NAMES, max_mines_for
from views.screen import Screen
from views.themes import THEME_TITLES
from views.ui import Button, Stepper, TextInput, draw_text, handle_buttons


class SettingsScreen(Screen):
    def __init__(self, app) -> None:
        super().__init__(app)
        self.name_input = TextInput((290, 126, 290, 34), app.settings.settings.player_name)
        self.steppers: list[Stepper] = []
        self.back = Button((220, 555, 200, 44), "Назад", self._back)
        self._build()

    def _apply(self, **changes) -> None:
        self.app.settings.update(**changes)
        self._build()

    def _build(self) -> None:
        s = self.app.settings.settings
        mines_cap = max_mines_for(s.custom_rows, s.custom_cols)
        self.steppers = [
            Stepper(185, "Тема", THEME_NAMES, s.theme, lambda v: self._apply(theme=v), THEME_TITLES.get),
            Stepper(240, "Розмір клітинки", CELL_SIZES, s.cell_size, lambda v: self._apply(cell_size=v),
                    lambda v: f"{v} px"),
            Stepper(295, "Звук", (True, False), s.sound_enabled, lambda v: self._apply(sound_enabled=v),
                    lambda v: "Увімкнено" if v else "Вимкнено"),
            Stepper(395, "Рядків", range(CUSTOM_MIN_ROWS, CUSTOM_MAX_ROWS + 1), s.custom_rows,
                    lambda v: self._apply(custom_rows=v), big=5),
            Stepper(445, "Стовпців", range(CUSTOM_MIN_COLS, CUSTOM_MAX_COLS + 1), s.custom_cols,
                    lambda v: self._apply(custom_cols=v), big=5),
            Stepper(495, "Мін", range(1, mines_cap + 1), s.custom_mines,
                    lambda v: self._apply(custom_mines=v), big=10),
        ]

    def _commit_name(self) -> None:
        self.app.settings.update(player_name=self.name_input.text)

    def _back(self) -> None:
        self.app.go("menu")

    def on_exit(self) -> None:
        self._commit_name()

    def handle_event(self, event) -> None:
        self.name_input.handle_event(event)
        if self.back.handle_event(event):
            return
        for stepper in list(self.steppers):
            if stepper.handle_event(event):
                return
        if event.type == pygame.KEYDOWN and event.key == pygame.K_ESCAPE and not self.name_input.active:
            self._back()

    def draw(self, surface) -> None:
        theme = self.theme
        surface.fill(theme["bg"])
        self.draw_title(surface, "Налаштування")
        draw_text(surface, "Ім'я гравця", 20, theme["text"], (60, 143), "midleft")
        self.name_input.draw(surface, theme)
        draw_text(surface, "Власна складність", 22, theme["accent"], (60, 352), "midleft", bold=True)
        for stepper in self.steppers:
            stepper.draw(surface, theme)
        self.back.draw(surface, theme)
