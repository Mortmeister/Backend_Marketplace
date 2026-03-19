namespace MarketPlace.Models;


/// <summary>
/// A review consists of a score between 1-6 and an optional string comment.
/// </summary>

public class Review
{
    public double Score; 
    public string Comment;

    public Review(double score, string? comment)
    {
        Score = score;
        Comment = comment ?? "No comment";
    }
}