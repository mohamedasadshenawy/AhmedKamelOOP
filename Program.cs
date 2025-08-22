using Entities;


#region Dynamic Exam Creation
System.Console.WriteLine("Enter subject name: ");
string subjectName = Console.ReadLine() ?? string.Empty;

Subject subject = new Subject
{
    SubjectId = Math.Abs(Guid.NewGuid().GetHashCode()),
    SubjectName = subjectName
};

// as user about exam type
Console.WriteLine("Enter exam type (Final/Practical): ");
string examType = Console.ReadLine();


Exam exam = examType switch
{
    "Final" => new FinalExam(),
    "Practical" => new PracticalExam(),
    _ => throw new ArgumentException("Invalid exam type selected.")
};

System.Console.WriteLine("Enter exam time in minutes: ");
exam.Time = int.Parse(Console.ReadLine() ?? "0");

System.Console.WriteLine("Enter number of questions: ");
exam.NumberOfQuestions = int.Parse(Console.ReadLine() ?? "0");

exam.Questions = new Question[exam.NumberOfQuestions];

foreach (var i in Enumerable.Range(0, exam.NumberOfQuestions))
{
    Console.WriteLine($"Enter details for question {i + 1}:");
    Console.WriteLine("Enter question type (TrueORFalse/MCQ): ");
    string questionType = Console.ReadLine()?.Trim();

    exam.Questions[i] = questionType switch
    {
        "TrueORFalse" => new TrueORFalse(),
        "MCQ" => new MCQ(),
        _ => throw new ArgumentException("Invalid question type selected.")
    };

    exam.Questions[i].Header = $"Question {i + 1}";
    Console.WriteLine($"Enter {exam.Questions[i].Header} body :");
    exam.Questions[i].body = Console.ReadLine() ?? string.Empty;

    Console.WriteLine($"Enter {exam.Questions[i].Header} mark: ");
    exam.Questions[i].mark = int.Parse(Console.ReadLine() ?? "0");

    Console.WriteLine("Enter number of answers: ");
    int answerCount = int.Parse(Console.ReadLine() ?? "0");

    exam.Questions[i].Answers = new Answer[answerCount];

    for (int j = 0; j < answerCount; j++)
    {
        Console.WriteLine($"Enter answer {j + 1}: ");
        exam.Questions[i].Answers[j] = new Answer
        {
            AnswerId = j + 1,
            AnswerText = Console.ReadLine() ?? string.Empty
        };
    }

    Console.WriteLine("Enter the index of the right answer: ");
    exam.Questions[i].RightAnswerId = int.Parse(Console.ReadLine() ?? "0");
}

subject.CreateExam(exam);
// Display the exam details
exam.ShowExam();
#endregion







#region Example Usage
// using Entities;

// Subject math = new Subject { SubjectId = 1, SubjectName = "Math" };

// Exam finalExam = new FinalExam
// {
//     Time = 60,
//     NumberOfQuestions = 2,
//     Questions = new Question[]
//             {
//                 new TrueORFalse
//                 {
//                     Header = "Q1",
//                     body = "Is 2+2=4?",
//                     mark = 5,
//                     Answers = new Answer[]
//                     {
//                         new Answer { AnswerId = 1, AnswerText = "True" },
//                         new Answer { AnswerId = 2, AnswerText = "False" }
//                     },
//                     RightAnswerId = 1
//                 },
//                 new MCQ
//                 {
//                     Header = "Q2",
//                     body = "What is 3+5?",
//                     mark = 5,
//                     Answers = new Answer[]
//                     {
//                         new Answer { AnswerId = 1, AnswerText = "6" },
//                         new Answer { AnswerId = 2, AnswerText = "8" },
//                         new Answer { AnswerId = 3, AnswerText = "9" }
//                     },
//                     RightAnswerId = 1
//                 }
//             }
// };
// math.CreateExam(finalExam);
// math.Exam.ShowExam();

#endregion