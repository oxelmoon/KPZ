from controllers.game_timer import GameTimer
from models.game_board import GameBoard, GameState
from services.game_service import GameService
from strategies.difficulty_strategy import DifficultyStrategy
from utils.observer import Subject

BOARD_EVENTS = ("started", "revealed", "flagged", "won", "lost")


class GameController(Subject):
    """Зв'язує поле, таймер і сервіси; ретранслює події поля для View та звуку."""

    def __init__(self, strategy: DifficultyStrategy, board: GameBoard, service: GameService,
                 player: str, elapsed: float = 0.0) -> None:
        super().__init__()
        self.strategy, self.board, self._service = strategy, board, service
        self.player = player
        self.timer = GameTimer(elapsed)
        self.result = None
        self.rank: int | None = None
        for event in BOARD_EVENTS:
            board.subscribe(event, lambda ev=event, **data: self._on_board_event(ev, **data))
        if board.state is GameState.PLAYING:       # відновлена гра
            self.timer.start()

    # ---------- дії ----------
    def left_click(self, row: int, col: int) -> None:
        cell = self.board.cell(row, col)
        if cell.is_revealed:
            self.board.chord(row, col)
        else:
            self.board.reveal(row, col)

    def right_click(self, row: int, col: int) -> None:
        self.board.toggle_flag(row, col)

    def middle_click(self, row: int, col: int) -> None:
        self.board.chord(row, col)

    def suspend(self) -> None:
        """Виклик при виході з екрана гри: незавершену гру зберігаємо."""
        if self.board.state is GameState.PLAYING:
            self.timer.pause()
            self._service.save_progress(self.strategy, self.board, self.timer.elapsed)

    # ---------- події ----------
    def _on_board_event(self, event: str, **data) -> None:
        if event == "started":
            self.timer.start()
        elif event in ("won", "lost"):
            self.timer.stop()
            self.result, self.rank = self._service.finish(
                self.strategy, event == "won", self.timer.elapsed, self.player)
        self.notify(event, **data)
