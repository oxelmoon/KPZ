"""Координує збереження, рекорди та статистику (єдина точка для контролера)."""
from models.game_board import GameBoard
from models.game_result import GameResult
from services.records_service import RecordsService
from services.save_service import SaveService
from services.statistics_service import StatisticsService
from strategies.difficulty_strategy import DifficultyStrategy


class GameService:
    def __init__(self, records: RecordsService, stats: StatisticsService, saves: SaveService):
        self.records, self.stats, self.saves = records, stats, saves

    def finish(self, strategy: DifficultyStrategy, won: bool, seconds: float,
               player: str) -> tuple[GameResult, int | None]:
        result = GameResult(player=player, difficulty=strategy.key, seconds=seconds, won=won)
        self.stats.record(result)
        rank = self.records.add(result)
        self.saves.clear()
        return result, rank

    def save_progress(self, strategy: DifficultyStrategy, board: GameBoard, elapsed: float) -> None:
        self.saves.save(strategy, board, elapsed)

    def load_progress(self) -> dict | None:
        return self.saves.load()

    def has_saved_game(self) -> bool:
        return self.saves.exists()

    def discard_saved_game(self) -> None:
        self.saves.clear()
