namespace Entities;

public class MCQ : Question
{
    public override string ToString()
    {
        return $"Header: {Header}, Body: {body}, Mark: {mark}, RightAnswerId: {RightAnswerId}";
    }
}
