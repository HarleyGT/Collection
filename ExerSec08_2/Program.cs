using System;
using ExerSec08_2.Entities;
namespace ExerSec08_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Post p1 = new Post
            (
                DateTime.Parse("21/06/2018 13:05:44"),
                "Traveling to New Zealand",
                "I'm going to visit this wonderful country!",
                12);
            Comment c11 = new Comment("Have a nice trip!");
            p1.AddComment(c11);
            Comment c12 = new Comment("Wow that's awesome!");
            p1.AddComment(c12);

            Post p2 = new Post(
                DateTime.Parse("28/07/2018 23:14:19"),
                "Good night guys",
                "See you tomorrow",
                5);
            Comment c21 = new Comment("Good night");
            p2.AddComment(c21);
            Comment c22 = new Comment("May the Force be with you");
            p2.AddComment(c22);

            Console.WriteLine(p1);
            Console.WriteLine(p2);
        }
    }
}
