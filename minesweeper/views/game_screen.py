import math

import pygame

from constants import FOOTER_HEIGHT, HEADER_HEIGHT, MARGIN, MAX_TIMER_DISPLAY, MIN_GAME_WIDTH
from controllers.game_controller import GameController
from factories.game_factory import GameFactory
from models.game_board import GameState
from utils.formatting import format_seconds
from views.screen import Screen
from views.ui import Button, draw_bevel, draw_text, handle_buttons

FACE_SIZE, LCD_W, LCD_H = 44, 84, 40


class GameScreen(Screen):
    def __init__(self, app, strategy=None, resume: bool = False) -> None:
        super().__init__(app)
        self.cell_size = app.settings.settings.cell_size
        self.controller: GameController
        if resume and (saved := app.game_service.load_progress()):
            self._set_controller(*GameFactory.restore(saved))
        else:
            self.strategy = strategy or GameFactory.create_strategy("easy", app.settings.settings)
            app.game_service.discard_saved_game()
            self._new_game()
        board = self.controller.board
        board_w = board.cols * self.cell_size
        width = max(MIN_GAME_WIDTH, board_w + 2 * MARGIN)
        self.size = (width, HEADER_HEIGHT + board.rows * self.cell_size + MARGIN + FOOTER_HEIGHT)
        self.board_rect = pygame.Rect((width - board_w) // 2, HEADER_HEIGHT,
                                      board_w, board.rows * self.cell_size)
        self.menu_button = Button((MARGIN + 10, 20, 80, 36), "Меню", self._to_menu, size=18)
        self.face_rect = pygame.Rect(0, 16, FACE_SIZE, FACE_SIZE)
        self.face_rect.centerx = width // 2
        self.mines_rect = pygame.Rect(MARGIN + 110, 18, LCD_W, LCD_H)
        self.timer_rect = pygame.Rect(width - MARGIN - 10 - LCD_W, 18, LCD_W, LCD_H)

    # ---------- керування грою ----------
    def _set_controller(self, strategy, board, elapsed=0.0) -> None:
        self.strategy = strategy
        self.controller = GameController(strategy, board, self.app.game_service,
                                         self.app.settings.settings.player_name, elapsed)
        self.app.sound.attach(self.controller)

    def _new_game(self) -> None:
        self._set_controller(self.strategy, GameFactory.create_board(self.strategy))

    def _to_menu(self) -> None:
        self.app.go("menu")

    def on_exit(self) -> None:
        self.controller.suspend()

    # ---------- події ----------
    def _cell_at(self, pos):
        if not self.board_rect.collidepoint(pos):
            return None
        return ((pos[1] - self.board_rect.y) // self.cell_size,
                (pos[0] - self.board_rect.x) // self.cell_size)

    def handle_event(self, event) -> None:
        if event.type == pygame.KEYDOWN:
            if event.key == pygame.K_ESCAPE:
                self._to_menu()
            elif event.key in (pygame.K_r, pygame.K_F2):
                self._new_game()
            return
        if event.type != pygame.MOUSEBUTTONDOWN:
            return
        if handle_buttons([self.menu_button], event):
            return
        if event.button == 1 and self.face_rect.collidepoint(event.pos):
            self._new_game()
            return
        cell = self._cell_at(event.pos)
        if cell is None:
            return
        if event.button == 1:
            self.controller.left_click(*cell)
        elif event.button == 3:
            self.controller.right_click(*cell)
        elif event.button == 2:
            self.controller.middle_click(*cell)

    # ---------- малювання ----------
    def draw(self, surface) -> None:
        theme, board = self.theme, self.controller.board
        surface.fill(theme["bg"])
        draw_bevel(surface, (MARGIN, 8, self.size[0] - 2 * MARGIN, 60), theme["panel"], theme, raised=False)
        self.menu_button.draw(surface, theme)
        self._draw_lcd(surface, self.mines_rect, board.mines_left)
        self._draw_lcd(surface, self.timer_rect, min(int(self.controller.timer.elapsed), MAX_TIMER_DISPLAY))
        self._draw_face(surface, board.state)
        draw_bevel(surface, self.board_rect.inflate(6, 6), theme["bg"], theme, raised=False, width=3)
        hover = self._cell_at(pygame.mouse.get_pos())
        for r in range(board.rows):
            for c in range(board.cols):
                rect = pygame.Rect(self.board_rect.x + c * self.cell_size,
                                   self.board_rect.y + r * self.cell_size, self.cell_size, self.cell_size)
                self._draw_cell(surface, board, r, c, rect, hover == (r, c))
        self._draw_footer(surface)

    def _draw_lcd(self, surface, rect, value: int) -> None:
        theme = self.theme
        pygame.draw.rect(surface, theme["lcd_bg"], rect)
        pygame.draw.rect(surface, theme["shadow"], rect, 2)
        text = f"-{abs(value):02d}" if value < 0 else f"{value:03d}"
        draw_text(surface, text, 30, theme["lcd"], rect.center, bold=True)

    def _draw_face(self, surface, state) -> None:
        theme, rect = self.theme, self.face_rect
        draw_bevel(surface, rect, theme["button"], theme)
        cx, cy = rect.center
        r, black = FACE_SIZE // 2 - 7, (0, 0, 0)
        pygame.draw.circle(surface, (255, 220, 0), (cx, cy), r)
        pygame.draw.circle(surface, black, (cx, cy), r, 1)
        ex, ey = r // 3, r // 4
        if state is GameState.WON:
            pygame.draw.rect(surface, black, (cx - r + 3, cy - ey - 3, 2 * r - 6, 6))
        elif state is GameState.LOST:
            for dx in (-ex, ex):
                x, y = cx + dx, cy - ey
                pygame.draw.line(surface, black, (x - 3, y - 3), (x + 3, y + 3), 2)
                pygame.draw.line(surface, black, (x - 3, y + 3), (x + 3, y - 3), 2)
        else:
            for dx in (-ex, ex):
                pygame.draw.circle(surface, black, (cx + dx, cy - ey), 2)
        mouth = pygame.Rect(cx - r // 2, cy + (r // 4 if state is GameState.LOST else -r // 6), r, r // 2)
        angles = (0, math.pi) if state is GameState.LOST else (math.pi, 2 * math.pi)
        pygame.draw.arc(surface, black, mouth, *angles, 2)

    def _draw_cell(self, surface, board, r, c, rect, hover) -> None:
        theme, cell = self.theme, board.cell(r, c)
        lost = board.state is GameState.LOST
        if cell.is_revealed or (lost and cell.is_mine and not cell.is_flagged):
            exploded = board.exploded == (r, c)
            pygame.draw.rect(surface, theme["danger"] if exploded else theme["open"], rect)
            pygame.draw.rect(surface, theme["shadow"], rect, 1)
            if cell.is_mine:
                self._draw_mine(surface, rect)
            elif cell.adjacent_mines:
                draw_text(surface, cell.adjacent_mines, int(self.cell_size * 0.7),
                          theme["numbers"][cell.adjacent_mines], rect.center, bold=True)
            return
        fill = theme["hidden_hover"] if hover and not board.is_finished else theme["hidden"]
        draw_bevel(surface, rect, fill, theme, raised=True, width=2)
        if cell.is_flagged:
            self._draw_flag(surface, rect)
            if lost and not cell.is_mine:                       # помилковий прапорець
                pygame.draw.line(surface, theme["danger"], rect.topleft, rect.bottomright, 3)
                pygame.draw.line(surface, theme["danger"], rect.topright, rect.bottomleft, 3)

    def _draw_mine(self, surface, rect) -> None:
        color, (cx, cy), r = self.theme["mine"], rect.center, self.cell_size // 4
        for angle in range(0, 180, 45):
            dx, dy = math.cos(math.radians(angle)) * (r + 4), math.sin(math.radians(angle)) * (r + 4)
            pygame.draw.line(surface, color, (cx - dx, cy - dy), (cx + dx, cy + dy), 2)
        pygame.draw.circle(surface, color, (cx, cy), r)
        pygame.draw.circle(surface, (255, 255, 255), (cx - r // 3, cy - r // 3), max(1, r // 4))

    def _draw_flag(self, surface, rect) -> None:
        theme, s = self.theme, self.cell_size
        x, y = rect.x, rect.y
        pole_x = x + s // 2
        pygame.draw.polygon(surface, theme["flag"], [(pole_x, y + s * 0.2), (pole_x, y + s * 0.55),
                                                     (x + s * 0.22, y + s * 0.375)])
        pygame.draw.line(surface, theme["mine"], (pole_x, y + s * 0.2), (pole_x, y + s * 0.78), 2)
        pygame.draw.rect(surface, theme["mine"], (x + s * 0.3, y + s * 0.78, s * 0.4, 3))

    def _draw_footer(self, surface) -> None:
        theme, ctrl = self.theme, self.controller
        center = (self.size[0] // 2, self.size[1] - FOOTER_HEIGHT // 2 - 2)
        state = ctrl.board.state
        if state is GameState.WON and ctrl.result:
            text = f"Перемога! Час: {format_seconds(ctrl.result.seconds)}"
            if ctrl.rank:
                text += " · Новий рекорд!" if ctrl.rank == 1 else f" · Рекорд, місце №{ctrl.rank}"
            draw_text(surface, text, 20, theme["good"], center, bold=True)
        elif state is GameState.LOST:
            draw_text(surface, "Ви підірвалися! R — спробувати знову", 20, theme["danger"], center, bold=True)
        else:
            draw_text(surface, "ЛКМ — відкрити · ПКМ — прапорець · СКМ — акорд · R — заново", 15,
                      theme["muted"], center)
