namespace MarketPlace.Models;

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