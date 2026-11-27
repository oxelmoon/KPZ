from dataclasses import dataclass

from constants import DEFAULT_PLAYER


@dataclass(frozen=True)
class Player:
    name: str = DEFAULT_PLAYER
