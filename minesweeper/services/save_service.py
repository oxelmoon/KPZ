from models.game_board import GameBoard
from repositories.json_repository import JsonRepository
from strategies.difficulty_strategy import DifficultyStrategy


class SaveService:
    def __init__(self, repository: JsonRepository) -> None:
        self._repo = repository

    def save(self, strategy: DifficultyStrategy, board: GameBoard, elapsed: float) -> None:
        self._repo.save({"difficulty": strategy.key, "elapsed": round(elapsed, 2),
                         "board": board.to_dict()})

    def load(self) -> dict | None:
        data = self._repo.load()
        return data if data and "board" in data else None

    def exists(self) -> bool:
        return self.load() is not None

    def clear(self) -> None:
        self._repo.save({})
