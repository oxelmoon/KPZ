from dataclasses import asdict, dataclass
from datetime import datetime


@dataclass
class GameResult:
    player: str
    difficulty: str
    seconds: float
    won: bool
    date: str = ""

    def __post_init__(self):
        self.seconds = round(float(self.seconds), 1)
        if not self.date:
            self.date = datetime.now().strftime("%Y-%m-%d")

    def to_dict(self) -> dict:
        return asdict(self)
