"""Патерн Observer: суб'єкт сповіщає підписників про події."""
from collections import defaultdict
from typing import Callable


class Subject:
    def __init__(self) -> None:
        self._observers: dict[str, list[Callable]] = defaultdict(list)

    def subscribe(self, event: str, callback: Callable) -> None:
        if callback not in self._observers[event]:
            self._observers[event].append(callback)

    def unsubscribe(self, event: str, callback: Callable) -> None:
        if callback in self._observers[event]:
            self._observers[event].remove(callback)

    def notify(self, event: str, **data) -> None:
        for callback in list(self._observers[event]):
            callback(**data)
