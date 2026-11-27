"""Патерн Factory Method: створення стратегій і ігрових полів за ключем складності."""
from models.game_board import GameBoard
from models.game_settings import GameSettings
from strategies.custom_difficulty_strategy import CustomDifficultyStrategy
from strategies.difficulty_strategy import DifficultyStrategy, EasyStrategy, HardStrategy, MediumStrategy

PRESETS = {cls.key: cls for cls in (EasyStrategy, MediumStrategy, HardStrategy)}


class GameFactory:
    @staticmethod
    def create_strategy(key: str, settings: GameSettings) -> DifficultyStrategy:
        if key in PRESETS:
            return PRESETS[key]()
        return CustomDifficultyStrategy(settings.custom_rows, settings.custom_cols, settings.custom_mines)

    @staticmethod
    def create_board(strategy: DifficultyStrategy) -> GameBoard:
        return GameBoard(strategy.rows, strategy.cols, strategy.mines)

    @staticmethod
    def restore(saved: dict) -> tuple[DifficultyStrategy, GameBoard, float]:
        """Відновлює (стратегія, поле, час) зі збереженого файлу."""
        board = GameBoard.from_dict(saved["board"])
        key = saved.get("difficulty", "custom")
        strategy = PRESETS[key]() if key in PRESETS else CustomDifficultyStrategy(
            board.rows, board.cols, board.mines)
        return strategy, board, float(saved.get("elapsed", 0.0))
