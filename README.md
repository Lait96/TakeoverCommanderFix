# TakeoverCommanderFix
## EN

### Description

A small mod for Mount & Blade II: Bannerlord that allows you to continue commanding your army after your main character is knocked out.

### What it does

Vanilla behavior:
- when the main agent (player) is down → control is lost or becomes limited

This mod:
- transfers control to another soldier
- assigns that soldier as commander
- restores full control over formations

### How it works

The mod:
- detects when `MainAgent` is removed
- listens for player control transfer
- reassigns `OrderController` owner
- forces formations under player control

No Harmony patches — implemented via `MissionBehavior`.

### Installation
1. Copy the mod folder into:
Mount & Blade II Bannerlord/Modules/
2. Ensure structure:
Modules/TakeoverCommanderFix/
bin/Win64_Shipping_Client/TakeoverCommanderFix.dll
SubModule.xml
3. Enable the mod in the launcher

### Compatibility

✔ Field battles  
✔ Large battles  
✔ Sieges  

⚠ Hideouts:
- vanilla mission ends immediately when the player is down
- this mod does not override that behavior

### Limitations

- does not change win/lose conditions  
- does not modify AI  
- does not override hardcoded mission logic  

### Development

- Built using `MissionBehavior`
- No Harmony dependencies
- Core logic in `TakeoverCommanderBehavior`

---

## RU

### Описание

Небольшой мод для Mount & Blade II: Bannerlord, позволяющий продолжить управление армией после того, как главный герой выведен из боя.

### Что делает

В ваниле:
- при выбытии ГГ управление теряется или работает ограниченно

Этот мод:
- передаёт управление другому бойцу
- делает его командиром
- возвращает полный контроль над формациями

### Как работает

Мод:
- отслеживает удаление `MainAgent`
- перехватывает передачу управления
- переназначает `OrderController`
- переводит формации под управление игрока

Без использования Harmony — только `MissionBehavior`.

### Установка

1. Скопировать папку мода в:
Mount & Blade II Bannerlord/Modules/
2. Убедиться в структуре:
Modules/TakeoverCommanderFix/
bin/Win64_Shipping_Client/TakeoverCommanderFix.dll
SubModule.xml
3. Включить мод в лаунчере

### Совместимость

✔ Обычные бои  
✔ Массовые сражения  
✔ Осады  

⚠ Убежища:
- миссия завершается сразу после выбытия ГГ
- мод это поведение не изменяет

### Ограничения

- не меняет условия победы/поражения  
- не влияет на AI  
- не обходит жёстко заданную логику миссий  

### Разработка

- Используется `MissionBehavior`
- Без зависимостей от Harmony
- Основная логика в `TakeoverCommanderBehavior`
