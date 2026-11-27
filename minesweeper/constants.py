"""Усі «магічні числа» проєкту в одному місці (Replace Magic Number with Constant)."""
from pathlib import Path

ROOT_DIR = Path(__file__).resolve().parent
DATA_DIR = ROOT_DIR / "data"

FPS = 60
WINDOW_TITLE = "Minesweeper — Сапер"

PANEL_SIZE = (640, 620)          # меню, налаштування, рекорди, статистика
HEADER_HEIGHT = 76
FOOTER_HEIGHT = 40
MARGIN = 16
MIN_GAME_WIDTH = 480
MAX_TIMER_DISPLAY = 999

LEADERBOARD_SIZE = 10
CELL_SIZES = (24, 28, 32)
DEFAULT_CELL_SIZE = 28
DEFAULT_PLAYER = "Гравець"
MAX_NAME_LENGTH = 16

CUSTOM_MIN_ROWS, CUSTOM_MAX_ROWS = 5, 24
CUSTOM_MIN_COLS, CUSTOM_MAX_COLS = 5, 30

RANKED_DIFFICULTIES = ("easy", "medium", "hard")
ALL_DIFFICULTIES = RANKED_DIFFICULTIES + ("custom",)
