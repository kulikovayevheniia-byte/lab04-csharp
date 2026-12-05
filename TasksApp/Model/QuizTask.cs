using System;

namespace TasksApp.Model;

public sealed class QuizTask : LearningTask
{
    public QuizTask(string name) : base(name) { }

    public override int Score(int points)
    {
        CheckPoints(points);
        return Math.Min(points, MaxPoints);
    }
}
