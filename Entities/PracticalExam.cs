namespace Entities;

public class PracticalExam : Exam
{
    public override void ShowExam()
    {
        Console.WriteLine($"Practical Exam: Time - {Time} minutes, Number of Questions - {NumberOfQuestions}");
        foreach (var question in Questions)
        {
            Console.WriteLine(question.ToString());
        }
    }
}
