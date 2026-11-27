"""Звукові ефекти, згенеровані програмно (без зовнішніх файлів)."""
import math
from array import array

import pygame

RATE = 22050


def _tone(freq: float, ms: int, volume: float = 0.25) -> array:
    n = int(RATE * ms / 1000)
    return array("h", (int(32767 * volume * math.sin(2 * math.pi * freq * i / RATE) * (1 - i / n))
                       for i in range(n)))


def _sequence(*notes: tuple[float, int]) -> array:
    out = array("h")
    for freq, ms in notes:
        out.extend(_tone(freq, ms))
    return out


class SoundService:
    def __init__(self, settings_service) -> None:
        self._settings = settings_service
        self._sounds: dict[str, pygame.mixer.Sound] = {}
        try:
            pygame.mixer.init(frequency=RATE, size=-16, channels=1)
            raw = {
                "reveal": _sequence((660, 40)),
                "flagged": _sequence((880, 50)),
                "won": _sequence((523, 110), (659, 110), (784, 110), (1046, 250)),
                "lost": _sequence((220, 150), (165, 150), (110, 350)),
            }
            self._sounds = {k: pygame.mixer.Sound(buffer=v.tobytes()) for k, v in raw.items()}
        except pygame.error:
            self._sounds = {}                 # немає аудіопристрою — граємо без звуку

    def play(self, name: str) -> None:
        if self._settings.settings.sound_enabled and name in self._sounds:
            self._sounds[name].play()

    def attach(self, controller) -> None:
        """Observer: звуки на події гри."""
        for event in ("revealed", "flagged", "won", "lost"):
            controller.subscribe(event, lambda name=event, **_: self.play(name))
