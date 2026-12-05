using System;
using TasksApp.Contracts;
using TasksApp.Model;

namespace TasksApp;

public static class Program
{
    public static void Main()
    {
        LearningTask[] tasks =
        {
            new QuizTask("Quiz"),
            new ProjectTask("Project"),
            new ExamTask("Exam")
        };
        foreach (LearningTask task in tasks)
            Console.WriteLine($"{task.Name}: {task.Score(70)}");
        tasks[0].MarkCompleted();
        Console.WriteLine($"Completed: {tasks[0].Completed}");
        IResubmittable resubmittable = new ProjectTask("Project resubmit");
        Console.WriteLine($"Resubmitted: {resubmittable.ResubmitScore(70, 15)}");
    }
}
