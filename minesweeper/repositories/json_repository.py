"""Патерн Repository: уся робота з JSON-файлами інкапсульована тут."""
import copy
import json
import os
from pathlib import Path


class JsonRepository:
    def __init__(self, path: Path, default=None) -> None:
        self._path = Path(path)
        self._default = {} if default is None else default

    def load(self):
        try:
            with open(self._path, "r", encoding="utf-8") as file:
                return json.load(file)
        except (FileNotFoundError, json.JSONDecodeError, OSError):
            return copy.deepcopy(self._default)

    def save(self, data) -> None:
        self._path.parent.mkdir(parents=True, exist_ok=True)
        tmp = self._path.with_suffix(".tmp")
        with open(tmp, "w", encoding="utf-8") as file:
            json.dump(data, file, ensure_ascii=False, indent=2)
        os.replace(tmp, self._path)      # атомарний запис
