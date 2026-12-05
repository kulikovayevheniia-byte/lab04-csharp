# ЛР04 — Успадкування та поліморфізм (C#)

## Індивідуальний варіант
Варіант № 7. Навчальні завдання: `QuizTask` / `ProjectTask`.
Поліморфна операція `Score(points)`: тест — `min(points, 100)`; проєкт — `min(20 + points, 100)`.
Еквівалентна реалізація на Java — в окремому репозиторії `lab04-java`.

## Предметна модель
- `LearningTask` — абстрактний базовий тип (`Name`, `Completed`, `Score`).
- `QuizTask`, `ProjectTask` — підтипи з варіанта; `ExamTask` — третій підтип (потрібно щонайменше три): `points < 40 ? points / 2 : points`.
- `IResubmittable` — окрема можливість повторної здачі зі штрафом (`max(Score - penalty, 0)`), реалізується лише `ProjectTask`.
- Зв'язок has-a у мінімальній моделі не потрібен.

## Контракт та обмеження
- `0 <= points <= 100` (інакше `ArgumentOutOfRangeException`);
- результат `Score` завжди в діапазоні `0..100`;
- `Completed >= 0` і змінюється лише через `MarkCompleted()`;
- `penalty >= 0`;
- підтипи допустимі всюди, де очікується `LearningTask` (LSP).
- Усі значення цілі; для `ExamTask` — цілочисельне ділення.

## Вимоги до середовища
.NET SDK 8.0 або новіший.

## Збирання та запуск
`cd TasksApp && dotnet run`

## Перевірки
`cd TasksTests && dotnet test` — 8 тестів xUnit (шість сценаріїв + 2 додаткові).

## Архітектура та UML
Див. `docs/tasks.puml` і `docs/tasks.png`.

## Результати
Вхід `points = 70`: Quiz: 70; Project: 90; Exam: 70; Completed: 1; Resubmitted (70, штраф 15): 75.

## Розробка
1. Об'єктна модель. 2. Поліморфізм (`Program`). 3. Модульні тести. 4. UML і README.
