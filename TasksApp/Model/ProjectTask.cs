using System;
using TasksApp.Contracts;

namespace TasksApp.Model;

public sealed class ProjectTask : LearningTask, IResubmittable
{
    public ProjectTask(string name) : base(name) { }

    public override int Score(int points)
    {
        CheckPoints(points);
        return Math.Min(20 + points, MaxPoints);
    }

    public int ResubmitScore(int points, int penalty)
    {
        if (penalty < 0) throw new ArgumentOutOfRangeException(nameof(penalty));
        return Math.Max(Score(points) - penalty, 0);
    }
}
