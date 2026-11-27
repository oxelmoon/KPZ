import pygame

from constants import DATA_DIR, FPS, WINDOW_TITLE
from repositories.json_repository import JsonRepository
from services.game_service import GameService
from services.records_service import RecordsService
from services.save_service import SaveService
from services.settings_service import SettingsService
from services.sound_service import SoundService
from services.statistics_service import StatisticsService
from views.game_screen import GameScreen
from views.main_menu_screen import MainMenuScreen
from views.records_screen import RecordsScreen
from views.settings_screen import SettingsScreen
from views.statistics_screen import StatisticsScreen


class App:
    """Кореневий об'єкт: збирає залежності (composition root) і веде головний цикл."""

    SCREENS = {"menu": MainMenuScreen, "game": GameScreen, "settings": SettingsScreen,
               "records": RecordsScreen, "statistics": StatisticsScreen}

    def __init__(self, data_dir=DATA_DIR) -> None:
        pygame.init()
        pygame.display.set_caption(WINDOW_TITLE)
        self.settings = SettingsService(JsonRepository(data_dir / "settings.json"))
        self.records = RecordsService(JsonRepository(data_dir / "records.json"))
        self.stats = StatisticsService(JsonRepository(data_dir / "statistics.json"))
        self.game_service = GameService(self.records, self.stats,
                                        SaveService(JsonRepository(data_dir / "saves.json")))
        self.sound = SoundService(self.settings)
        self.clock = pygame.time.Clock()
        self.running = True
        self.current = None
        self.surface = None
        self.go("menu")

    def go(self, name: str, **kwargs) -> None:
        if self.current is not None:
            self.current.on_exit()
        screen = self.SCREENS[name](self, **kwargs)
        self.current = screen
        self.surface = pygame.display.set_mode(screen.size)
        screen.on_enter()

    def quit(self) -> None:
        self.running = False

    def run(self) -> None:
        while self.running:
            dt = self.clock.tick(FPS) / 1000
            for event in pygame.event.get():
                if event.type == pygame.QUIT:
                    self.quit()
                else:
                    self.current.handle_event(event)
            self.current.update(dt)
            self.current.draw(self.surface)
            pygame.display.flip()
        self.current.on_exit()
        pygame.quit()
