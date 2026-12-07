# Changelog

## 1.3.4

- Release keyboard blocking (`Blocking` and `FilterKey`) while another UI `InputField` is focused (`OtherFieldFocused`), so `Enter`/`Esc` and typing in game/mod input boxes are no longer swallowed while the calculator is open.
- Wrap `PassThrough = true` in `try/finally`, guard null `UIRoot.instance.uiGame`, `generatorWindow`, and `EventSystem.current`, and add `OnDestroy()` to unpatch global `UnityEngine.Input` hooks.
- Clip the display card with `RectMask2D` so 30+ character text never spills outside the well.
- `Expr.Eval`: guard `null` input and accept lowercase `'e'` scientific notation; enforce `MaxLength = 60` strictly on `"0."` and unary `'-'`.
- Dirty-flag `ShowState()` to avoid unnecessary per-frame string updates.
- Add assembly version metadata (`1.3.4.0`).

## 1.3.3

- Close button hover no longer sticks out of its frame: the box is 48 wide so the frame's slanted end stays clear of the button.

## 1.3.2

- The close button sits in a box of its own size: the window no longer shows an empty slot left of the X.

## 1.3.1

- Fixed the display number glowing in the new look.

## 1.3.0

- New look built from the game's own window colours and fonts: a deeper panel that stays readable on bright ground, glass keys, operators a step stronger than digits, and only the equals key in orange.
