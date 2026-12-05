using System;

namespace TasksApp.Model;

public abstract class LearningTask
{
    public const int MaxPoints = 100;

    private readonly string name;
    private int completed;

    protected LearningTask(string name) : this(name, 0) { }

    protected LearningTask(string name, int completed)
    {
        if (string.IsNullOrWhiteSpace(name) || completed < 0)
            throw new ArgumentException("Invalid initial state");
        this.name = name;
        this.completed = completed;
    }

    public string Name => name;
    public int Completed => completed;

    public void MarkCompleted() { completed++; }

    /// <summary>Інваріант вхідних даних: 0 &lt;= points &lt;= 100.</summary>
    protected static void CheckPoints(int points)
    {
        if (points < 0 || points > MaxPoints)
            throw new ArgumentOutOfRangeException(nameof(points));
    }

    /// <summary>Поліморфна операція: результат завжди в діапазоні 0..100.</summary>
    public abstract int Score(int points);
}
