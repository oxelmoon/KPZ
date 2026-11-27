import time


class GameTimer:
    def __init__(self, elapsed: float = 0.0) -> None:
        self._accumulated = elapsed
        self._started_at: float | None = None

    @property
    def running(self) -> bool:
        return self._started_at is not None

    @property
    def elapsed(self) -> float:
        extra = time.monotonic() - self._started_at if self._started_at is not None else 0.0
        return self._accumulated + extra

    def start(self) -> None:
        if self._started_at is None:
            self._started_at = time.monotonic()

    def stop(self) -> None:
        if self._started_at is not None:
            self._accumulated += time.monotonic() - self._started_at
            self._started_at = None

    pause = stop
