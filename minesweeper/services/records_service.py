from constants import LEADERBOARD_SIZE, RANKED_DIFFICULTIES
from models.game_result import GameResult
from repositories.json_repository import JsonRepository


class RecordsService:
    def __init__(self, repository: JsonRepository) -> None:
        self._repo = repository

    def top(self, difficulty: str) -> list[dict]:
        return self._repo.load().get(difficulty, [])

    def add(self, result: GameResult) -> int | None:
        """Додає перемогу в таблицю. Повертає місце (1..N) або None, якщо не потрапила."""
        if not result.won or result.difficulty not in RANKED_DIFFICULTIES:
            return None
        data = self._repo.load()
        table = data.setdefault(result.difficulty, [])
        entry = result.to_dict()
        table.append(entry)
        table.sort(key=lambda r: r["seconds"])
        rank = next(i for i, row in enumerate(table) if row is entry) + 1
        del table[LEADERBOARD_SIZE:]
        self._repo.save(data)
        return rank if rank <= LEADERBOARD_SIZE else None
