import pygame

from factories.game_factory import GameFactory
from views.screen import Screen
from views.ui import Button, draw_text, handle_buttons

BTN_W, BTN_H, GAP, TOP = 320, 50, 14, 175


class MainMenuScreen(Screen):
    def __init__(self, app, mode: str = "main") -> None:
        super().__init__(app)
        self.mode = mode
        self.buttons: list[Button] = []
        self._build()

    def _layout(self, items):
        x = (self.size[0] - BTN_W) // 2
        return [Button((x, TOP + i * (BTN_H + GAP), BTN_W, BTN_H), text, cb, enabled=en)
                for i, (text, cb, en) in enumerate(items)]

    def _build(self) -> None:
        app = self.app
        if self.mode == "main":
            items = [
                ("Нова гра", lambda: self._switch("difficulty"), True),
                ("Продовжити гру", lambda: app.go("game", resume=True), app.game_service.has_saved_game()),
                ("Рекорди", lambda: app.go("records"), True),
                ("Статистика", lambda: app.go("statistics"), True),
                ("Налаштування", lambda: app.go("settings"), True),
                ("Вихід", app.quit, True),
            ]
        else:
            items = []
            for key in ("easy", "medium", "hard", "custom"):
                strategy = GameFactory.create_strategy(key, app.settings.settings)
                items.append((strategy.description, lambda s=strategy: app.go("game", strategy=s), True))
            items.append(("Назад", lambda: self._switch("main"), True))
        self.buttons = self._layout(items)

    def _switch(self, mode: str) -> None:
        self.mode = mode
        self._build()

    def handle_event(self, event) -> None:
        handle_buttons(self.buttons, event)
        if event.type == pygame.KEYDOWN and event.key == pygame.K_ESCAPE and self.mode == "difficulty":
            self._switch("main")

    def draw(self, surface) -> None:
        theme = self.theme
        surface.fill(theme["bg"])
        draw_text(surface, "САПЕР", 64, theme["accent"], (self.size[0] // 2, 80), bold=True)
        subtitle = "Головне меню" if self.mode == "main" else "Оберіть складність"
        draw_text(surface, subtitle, 22, theme["muted"], (self.size[0] // 2, 135))
        for button in self.buttons:
            button.draw(surface, theme)
        draw_text(surface, f"Гравець: {self.app.settings.settings.player_name}", 16, theme["muted"],
                  (self.size[0] // 2, self.size[1] - 24))
