namespace TasksApp.Model;

public sealed class ExamTask : LearningTask
{
    private const int PassThreshold = 40;

    public ExamTask(string name) : base(name) { }

    /// <summary>Нижче порогу 40 балів результат зменшується вдвічі (цілочисельно).</summary>
    public override int Score(int points)
    {
        CheckPoints(points);
        return points < PassThreshold ? points / 2 : points;
    }
}
