# Minesweeper — Сапер (Python + Pygame)

Графічна гра «Сапер»: потрібно відкрити всі безпечні клітинки, не натрапивши на міни.

## Можливості
- Головне меню, вибір складності: **Легка** 9×9/10, **Середня** 16×16/40, **Важка** 30×16/99, **Власна**.
- Відкриття клітинок із підрахунком мін поруч (flood fill), прапорці (ПКМ), «акорд» (СКМ або ЛКМ по числу).
- Перший клік завжди безпечний; таймер; лічильник мін, що залишилися.
- Перемога / поразка, звукові ефекти (генеруються програмно).
- Таблиця рекордів (топ-10 для кожної складності), статистика ігор.
- Продовження попередньої гри (автозбереження при виході в меню/закритті вікна).
- Налаштування: ім'я гравця, 3 теми, розмір клітинки, звук, параметри власної складності.

## Запуск
```bash
python -m venv .venv && .venv\Scripts\activate    # Linux/macOS: source .venv/bin/activate
pip install -r requirements.txt
python main.py
```
Тести: `python -m unittest discover -s tests`

## Керування
| Дія | Кнопка |
|---|---|
| Відкрити клітинку | ЛКМ |
| Прапорець | ПКМ |
| Відкрити сусідів числа | СКМ / ЛКМ по числу |
| Нова гра | `R`, `F2` або смайлик |
| Меню (з автозбереженням) | `Esc` |

## Структура
```
main.py, app.py          — точка входу, composition root, головний цикл
models/                  — Cell, GameBoard (логіка), GameSettings, GameResult, Player
views/                   — екрани Pygame: меню, гра, налаштування, рекорди, статистика, UI-віджети, теми
controllers/             — GameController, GameTimer
services/                — GameService, SaveService, StatisticsService, RecordsService, SettingsService, SoundService
strategies/              — DifficultyStrategy, CustomDifficultyStrategy
factories/               — GameFactory
repositories/            — JsonRepository
data/                    — settings.json, saves.json, records.json, statistics.json (створюються автоматично)
tests/                   — unittest
```

## Патерни проєктування
| Патерн | Де |
|---|---|
| Factory Method | `factories/game_factory.py` — створення стратегій і полів, відновлення гри зі збереження |
| Strategy | `strategies/` — рівні складності (`Easy/Medium/Hard/CustomDifficultyStrategy`) |
| Observer | `utils/observer.py`: `GameBoard → GameController → SoundService/екран` (події `started, revealed, flagged, won, lost`) |
| Singleton | `services/settings_service.py` — єдиний екземпляр налаштувань |
| Repository | `repositories/json_repository.py` — усе читання/запис JSON |

## Принципи програмування
- **SRP** — `GameBoard` лише логіка поля, `GameTimer` лише час, кожен екран — один екран, кожен сервіс — одна задача.
- **OCP** — нова складність = новий клас-стратегія, без змін у `GameBoard`/екранах.
- **Encapsulation** — стан `Cell` і `GameBoard` приховано, доступ через властивості й методи.
- **DRY** — спільні UI-компоненти (`Button`, `Stepper`, `draw_bevel`), один `JsonRepository` для всіх файлів.
- **KISS** — прості екрани-стани замість важкого UI-фреймворку; генерація звуків без зовнішніх файлів.
- **DIP** — `GameController` залежить від `GameService`, сервіси — від абстракції сховища, залежності збираються в `App`.

## Техніки рефакторингу
- **Extract Method** — `GameBoard._place_mines/_flood_reveal/_after_move`, `GameScreen._draw_*`.
- **Extract Class** — `GameTimer` виділено з контролера, `GameService` — з екрана/контролера.
- **Rename Method** — `open → reveal`, `check → _after_move`, `handle → left_click/right_click/middle_click`.
- **Move Method** — підрахунок мін навколо перенесено до `GameBoard`, збереження — до `SaveService`.
- **Replace Magic Number with Constant** — `constants.py`.
- **Encapsulate Field** — поля `Cell`/`GameBoard` лише через `property`.

## План роботи через Git
Гілки `feature/*` з Pull Request у `develop`/`main`:
`main-menu`, `game-board`, `mines-generation`, `cell-interaction`, `game-timer`, `difficulty`,
`save-system`, `leaderboard`, `statistics`, `settings`.

## Технології
Python 3.10+, Pygame 2, JSON, unittest, Git/GitHub.
