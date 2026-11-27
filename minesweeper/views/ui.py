"""Невеликі UI-компоненти для Pygame: текст, кнопки, поле вводу, вибір значення."""
import pygame

from constants import MAX_NAME_LENGTH

_FONTS: dict = {}


def get_font(size: int, bold: bool = False) -> pygame.font.Font:
    key = (size, bold)
    if key not in _FONTS:
        _FONTS[key] = pygame.font.SysFont("segoeui,arial,dejavusans,freesans,liberationsans", size, bold=bold)
    return _FONTS[key]


def draw_text(surface, text, size, color, pos, anchor="center", bold=False) -> pygame.Rect:
    image = get_font(size, bold).render(str(text), True, color)
    rect = image.get_rect(**{anchor: pos})
    surface.blit(image, rect)
    return rect


def draw_bevel(surface, rect, fill, theme, raised=True, width=2) -> None:
    """Об'ємна рамка: піднята (кнопки, закриті клітинки) або втиснута (екран, поле)."""
    rect = pygame.Rect(rect)
    top, bottom = (theme["light"], theme["shadow"]) if raised else (theme["shadow"], theme["light"])
    pygame.draw.rect(surface, fill, rect)
    for i in range(width):
        pygame.draw.line(surface, top, (rect.left + i, rect.top + i), (rect.right - 1 - i, rect.top + i))
        pygame.draw.line(surface, top, (rect.left + i, rect.top + i), (rect.left + i, rect.bottom - 1 - i))
        pygame.draw.line(surface, bottom, (rect.left + i, rect.bottom - 1 - i), (rect.right - 1 - i, rect.bottom - 1 - i))
        pygame.draw.line(surface, bottom, (rect.right - 1 - i, rect.top + i), (rect.right - 1 - i, rect.bottom - 1 - i))


class Button:
    def __init__(self, rect, text, callback, enabled=True, size=22, active=False):
        self.rect = pygame.Rect(rect)
        self.text, self.callback, self.enabled, self.size, self.active = text, callback, enabled, size, active

    def handle_event(self, event) -> bool:
        if (event.type == pygame.MOUSEBUTTONDOWN and event.button == 1
                and self.enabled and self.rect.collidepoint(event.pos)):
            self.callback()
            return True
        return False

    def draw(self, surface, theme) -> None:
        hover = self.enabled and self.rect.collidepoint(pygame.mouse.get_pos())
        fill = theme["button_hover"] if hover else theme["button"]
        draw_bevel(surface, self.rect, fill, theme, raised=not self.active)
        color = theme["text"] if self.enabled else theme["disabled"]
        if self.active:
            color = theme["accent"]
        draw_text(surface, self.text, self.size, color, self.rect.center, bold=self.active)


def handle_buttons(buttons, event) -> bool:
    for button in list(buttons):
        if button.handle_event(event):
            return True
    return False


class TextInput:
    def __init__(self, rect, text="", max_len=MAX_NAME_LENGTH):
        self.rect, self.text, self.max_len, self.active = pygame.Rect(rect), text, max_len, False

    def handle_event(self, event) -> None:
        if event.type == pygame.MOUSEBUTTONDOWN and event.button == 1:
            self.active = self.rect.collidepoint(event.pos)
        elif event.type == pygame.KEYDOWN and self.active:
            if event.key == pygame.K_BACKSPACE:
                self.text = self.text[:-1]
            elif event.key in (pygame.K_RETURN, pygame.K_KP_ENTER, pygame.K_ESCAPE):
                self.active = False
            elif event.unicode and event.unicode.isprintable() and len(self.text) < self.max_len:
                self.text += event.unicode

    def draw(self, surface, theme) -> None:
        draw_bevel(surface, self.rect, theme["open"], theme, raised=False)
        caret = "|" if self.active and (pygame.time.get_ticks() // 500) % 2 == 0 else ""
        draw_text(surface, self.text + caret, 20, theme["text"], (self.rect.x + 10, self.rect.centery), "midleft")


class Stepper:
    """Рядок «підпис ‹ значення ›»: вибір із списку значень; big — додаткові кнопки «/»."""

    VALUE_X, BTN_W, VALUE_W = 370, 36, 130

    def __init__(self, y, label, values, current, on_change, fmt=str, big=0):
        self.y, self.label, self.values, self.on_change, self.fmt = y, label, list(values), on_change, fmt
        self.index = self.values.index(current) if current in self.values else 0
        x, w = self.VALUE_X, self.BTN_W
        specs = [(x - w - 4, "‹", -1), (x + self.VALUE_W + 4, "›", 1)]
        if big:
            specs += [(x - 2 * w - 8, "«", -big), (x + self.VALUE_W + w + 8, "»", big)]
        self.buttons = [Button((bx, y, w, 32), text, lambda d=delta: self.move(d), size=20)
                        for bx, text, delta in specs]

    @property
    def value(self):
        return self.values[self.index]

    def move(self, delta: int) -> None:
        new = max(0, min(len(self.values) - 1, self.index + delta))
        if new != self.index:
            self.index = new
            self.on_change(self.value)

    def handle_event(self, event) -> bool:
        return handle_buttons(self.buttons, event)

    def draw(self, surface, theme) -> None:
        draw_text(surface, self.label, 20, theme["text"], (60, self.y + 16), "midleft")
        box = pygame.Rect(self.VALUE_X, self.y, self.VALUE_W, 32)
        draw_bevel(surface, box, theme["open"], theme, raised=False)
        draw_text(surface, self.fmt(self.value), 20, theme["text"], box.center)
        for button in self.buttons:
            button.draw(surface, theme)
