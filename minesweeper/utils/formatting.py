def format_seconds(seconds) -> str:
    if seconds is None:
        return "—"
    if seconds < 60:
        return f"{seconds:.1f} с"
    return f"{int(seconds // 60)} хв {int(seconds % 60)} с"
