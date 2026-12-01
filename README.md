# DisplayingFieldIntoConsole

Консольная утилита на C# (.NET 10) для визуализации паттернов движения и зон атаки на дискретном игровом поле (с поддержкой от 2D до 4D-пространств).

## Что делает

Отрисовывает в консоли доступные для перемещения и атаки клетки вокруг центральной точки, демонстрируя работу различных алгоритмов построения траекторий и областей:
- **`RelativeArea`** — радиусные области (квадратные и круговые) с настраиваемыми кольцами остановки.
- **`RelativeGraph`** — разреженный граф отрезков вдоль оси X со связями между соседними линиями.
- **`PatternStepBudget`** — зоны достижимости с ограничением по максимальному количеству шагов.
- **`Pattern`** — произвольные связные фигуры из набора относительных координат.
- **`PatternPathSet`** — направленные траектории на основе правил движения (`MoveRule`).
- **`DoubleSequence`** — комбинированные последовательности, разделяющие клетки движения и атаки (на примере хода и взятия пешки).

## Обозначения на поле

- **`X`** — клетка доступна и для остановки, и для атаки.
- **`+`** — клетка доступна только для остановки (хода).
- **`*`** — клетка доступна только для атаки.
- **`=`** — транзитная (проходимая) клетка, на которой нельзя остановиться.
- **`.`** — недоступная клетка поля.

## Технологии

- C# 14 / .NET 10
- Обобщённое программирование (Generics), неизменяемые структуры (`readonly record struct`)
- Разреженное хранение координат (`Dictionary<Square, ...>`) и послойный рендеринг 2D/3D/4D-срезов

## Как запустить

```bash
git clone https://github.com/BraveLittleMagician/DisplayingFieldIntoConsole.git
cd DisplayingFieldIntoConsole
dotnet run
```

## Пример вывода

<img width="583" height="668" alt="1" src="https://github.com/user-attachments/assets/b4447a48-d9cd-4906-8355-8dc1e64bfeaf" />
<img width="582" height="777" alt="2" src="https://github.com/user-attachments/assets/ddde4568-e50b-442b-b0ff-7816b369ffcd" />
<img width="583" height="679" alt="3" src="https://github.com/user-attachments/assets/d2d2f79b-d961-48a1-99e3-091969c7be8f" />
<img width="582" height="665" alt="4" src="https://github.com/user-attachments/assets/16d2a3cf-17e0-4385-aa27-3f5d181c577f" />
<img width="583" height="682" alt="5" src="https://github.com/user-attachments/assets/e2084d55-8631-45d8-b16e-29edafda3f56" />
<img width="582" height="695" alt="6" src="https://github.com/user-attachments/assets/3c8e91cd-4f3a-4d9c-86ea-8064f172a2e7" />
