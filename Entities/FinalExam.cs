namespace Entities;

public class FinalExam : Exam
    {
        public override void ShowExam()
        {
            Console.WriteLine($"Final Exam: Time = {Time} minutes, Number of Questions = {NumberOfQuestions}");
            foreach (var question in Questions)
            {
                Console.WriteLine(question.ToString());
            }
        }
    }
