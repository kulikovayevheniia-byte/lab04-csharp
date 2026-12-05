using System;
using TasksApp.Contracts;
using TasksApp.Model;
using Xunit;

namespace TasksTests;

public class LearningTaskTests
{
    // 1. Перший підтип
    [Fact]
    public void QuizScoreEqualsPoints()
    {
        Assert.Equal(70, new QuizTask("Quiz").Score(70));
    }

    // 2. Другий підтип
    [Fact]
    public void ProjectAddsTwentyAndCapsAtHundred()
    {
        LearningTask project = new ProjectTask("Project");
        Assert.Equal(90, project.Score(70));
        Assert.Equal(100, project.Score(90));
    }

    // 3. Поліморфний виклик через базовий тип
    [Fact]
    public void DispatchViaBaseType()
    {
        LearningTask[] tasks =
        {
            new QuizTask("Quiz"), new ProjectTask("Project"), new ExamTask("Exam")
        };
        Assert.Equal(50, tasks[0].Score(50));
        Assert.Equal(70, tasks[1].Score(50));
        Assert.Equal(50, tasks[2].Score(50));
        Assert.Equal(10, tasks[2].Score(20));
    }

    // 4. Граничні дані
    [Fact]
    public void BoundaryPointsKeepInvariant()
    {
        Assert.Equal(0, new QuizTask("Quiz").Score(0));
        Assert.Equal(100, new QuizTask("Quiz").Score(100));
        Assert.Equal(20, new ProjectTask("Project").Score(0));
        Assert.Equal(100, new ProjectTask("Project").Score(80));
        Assert.Equal(100, new ProjectTask("Project").Score(100));
        Assert.Equal(0, new ExamTask("Exam").Score(0));
        Assert.Equal(19, new ExamTask("Exam").Score(39));
        Assert.Equal(40, new ExamTask("Exam").Score(40));
    }

    // 5. Некоректні дані: однозначна реакція, стан не пошкоджено
    [Fact]
    public void InvalidPointsDoNotChangeState()
    {
        LearningTask task = new QuizTask("Quiz");
        int before = task.Completed;
        Assert.Throws<ArgumentOutOfRangeException>(() => task.Score(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => task.Score(101));
        Assert.Equal(before, task.Completed);
        task.MarkCompleted();
        Assert.Equal(before + 1, task.Completed);
    }

    // 6. Спільний контракт / LSP: усі підтипи
    [Fact]
    public void AllSubtypesRespectBasicContract()
    {
        LearningTask[] tasks =
        {
            new QuizTask("Quiz"), new ProjectTask("Project"), new ExamTask("Exam")
        };
        foreach (LearningTask task in tasks)
        {
            for (int p = 0; p <= 100; p++)
            {
                int s = task.Score(p);
                Assert.True(s >= 0 && s <= 100);
            }
            Assert.Throws<ArgumentOutOfRangeException>(() => task.Score(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => task.Score(101));
        }
    }

    // Додатково: окремий інтерфейс
    [Fact]
    public void ResubmissionIsSeparateContract()
    {
        IResubmittable project = new ProjectTask("Project");
        Assert.Equal(75, project.ResubmitScore(70, 15));
        Assert.Equal(0, project.ResubmitScore(0, 100));
        Assert.Throws<ArgumentOutOfRangeException>(() => project.ResubmitScore(70, -1));
    }

    // Додатково: початковий стан
    [Fact]
    public void ConstructorRejectsInvalidName()
    {
        Assert.Throws<ArgumentException>(() => new QuizTask(" "));
        Assert.Throws<ArgumentException>(() => new QuizTask(null));
    }
}
