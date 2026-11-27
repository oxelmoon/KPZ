"""Патерн Singleton: єдиний екземпляр сервісу налаштувань."""
from dataclasses import replace

from constants import DATA_DIR
from models.game_settings import GameSettings
from repositories.json_repository import JsonRepository
from utils.observer import Subject


class SettingsService(Subject):
    _instance = None

    def __new__(cls, *args, **kwargs):
        if cls._instance is None:
            instance = super().__new__(cls)
            instance._initialized = False
            cls._instance = instance
        return cls._instance

    def __init__(self, repository: JsonRepository | None = None) -> None:
        if self._initialized:
            return
        super().__init__()
        self._repo = repository or JsonRepository(DATA_DIR / "settings.json")
        self._settings = GameSettings.from_dict(self._repo.load())
        self._initialized = True

    @property
    def settings(self) -> GameSettings:
        return self._settings

    def update(self, **changes) -> GameSettings:
        self._settings = replace(self._settings, **changes).validated()
        self._repo.save(self._settings.to_dict())
        self.notify("changed", settings=self._settings)
        return self._settings

    @classmethod
    def reset_instance(cls) -> None:      # для тестів
        cls._instance = None
