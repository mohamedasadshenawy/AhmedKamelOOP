namespace Entities;

public abstract class Exam
{
    public int Time { get; set; }
    public int NumberOfQuestions { get; set; }
    public Question[] Questions { get; set; }

    public abstract void ShowExam();
}
