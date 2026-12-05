namespace TasksApp.Contracts;

/// <summary>Додаткова можливість: повторна здача зі штрафом.</summary>
public interface IResubmittable
{
    int ResubmitScore(int points, int penalty);
}
