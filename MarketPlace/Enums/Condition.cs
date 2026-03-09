namespace MarketPlace.Enums;

public enum Condition
{
    New,
    LikeNew,
    Good,
    Fair
}

// Each condition has a corresponding description. We assign their values a switch statement. 
public static class ConditionExtensions
{
    public static string GetConditionDescription(Condition condition)
    {
        switch (condition)
        {
            case Condition.New:
                return "Unused, still in original packaging";
            case Condition.LikeNew:
                return "Used briefly, no visible wear";
            case Condition.Good:
                return "Some signs of use, fully functional";
            case Condition.Fair:
                return "Noticeable wear, but still works";
            default:
                return "Unknown condition";
        }
    }
}
