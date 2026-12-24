def write(what: Literal['interact'], *,
    fields: list[str] = None,  # Keys to keep in each entry (dotted paths go deeper).
    id: str,  # One id, or "looking_at".
    interactable: str | int,  # Its name or index (inspect device include interactables). A name shared by switches that all do the same is enough.
    state: int = None,  # The state to leave it in; default what a click does.
    hand: Literal['empty', 'held'] = 'empty',  # held: press with what the player holds.
    force: bool = False,  # Press from out of reach or through a wall. Cheat.
    allow: list[Literal['danger']] = None,  # danger: a press that lights a grenade, dynamite or flare, arms or sets off a charge, lets a canister's or tank's gas out, or opens a worn helmet.
    as_player: str = None,  # The player who presses. Another than your own is a cheat.
) -> dict:
    """Press a thing's switch or button as the player does.
    Only with the host's setting "Agents may press switches" on (presses_off).
    The game is asked first whether the press works (not_accepted gives its own text); then it is made. Out of reach (3 m from the eye) is out_of_range, a wall between press_blocked: move player {to, stand} first.
    Cheat when force: true: ask the user first.
    Reply:
      thing: Thing
      interactable: {name: str, index: int}
      before: int
      after: int | None
      player: str
      message: str | None
    Types: Thing = {reference_id: str, prefab_name: str | None, display_name: str | None}
    Example: sg.write('interact', id='4860097', interactable='OnOff')
    """
