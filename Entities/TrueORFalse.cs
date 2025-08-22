namespace Entities;

public class TrueORFalse : Question
{
    public override string ToString() {
     return $"Header: {Header}, Body: {body}, Mark: {mark}, RightAnswerId: {RightAnswerId}";
   } 
}