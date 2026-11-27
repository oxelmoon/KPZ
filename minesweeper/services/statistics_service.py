from constants import ALL_DIFFICULTIES
from models.game_result import GameResult
from repositories.json_repository import JsonRepository


def _empty() -> dict:
    return {"played": 0, "won": 0, "lost": 0, "best_time": None, "total_time": 0.0}


class StatisticsService:
    def __init__(self, repository: JsonRepository) -> None:
        self._repo = repository

    def record(self, result: GameResult) -> None:
        data = self.get_all()
        entry = data[result.difficulty]
        entry["played"] += 1
        entry["total_time"] = round(entry["total_time"] + result.seconds, 1)
        if result.won:
            entry["won"] += 1
            best = entry["best_time"]
            entry["best_time"] = result.seconds if best is None else min(best, result.seconds)
        else:
            entry["lost"] += 1
        self._repo.save(data)

    def get_all(self) -> dict[str, dict]:
        stored = self._repo.load()
        return {key: {**_empty(), **stored.get(key, {})} for key in ALL_DIFFICULTIES}

    def totals(self) -> dict:
        total = _empty()
        for entry in self.get_all().values():
            total["played"] += entry["played"]
            total["won"] += entry["won"]
            total["lost"] += entry["lost"]
            total["total_time"] += entry["total_time"]
        return total

    def reset(self) -> None:
        self._repo.save({})

    @staticmethod
    def win_rate(entry: dict) -> float:
        return 100.0 * entry["won"] / entry["played"] if entry["played"] else 0.0
