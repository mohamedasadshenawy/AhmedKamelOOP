namespace Entities;

public abstract class Question
{
    public string Header { get; set; }
    public string body { get; set; }
    public int mark { get; set; }
    public Answer[] Answers { get; set; }
    public int RightAnswerId { get; set; }

    public abstract override string ToString();
}
