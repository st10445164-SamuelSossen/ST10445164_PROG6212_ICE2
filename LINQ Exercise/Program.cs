using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_Exercise
{
    class Program
    {

        static void Main(string[] args)
        {
            var posts = PostRespository.GetSamplePosts();

            // Total number of posts
            int TotalPosts = posts.Count();
            Console.WriteLine($"Total Number of Posts: {TotalPosts} ");

            // Most liked post
            int maxLikes = posts.Max(p => p.Likes);
            var mostLikedPosts = posts.Where(p => p.Likes == maxLikes);
            Console.WriteLine($"\nPost with the most likes ({maxLikes}):");
            foreach (var post in mostLikedPosts)
            {
                Console.WriteLine($"- {post.Content}");
            }

            // Posts containing the word "morning"
            var morningPosts = posts.Where(p => p.Content.Contains("morning"));
            Console.WriteLine("\nPosts containing the word 'morning':");
            foreach (var post in morningPosts)
            {
                Console.WriteLine($"- {post.Content}");
            }

            // Average likes per post
            double averageLikes = posts.Average(p => p.Likes);
            Console.WriteLine($"\nAverage number of likes per post: {averageLikes:F2}");

            // Top 3 most liked posts in descending order
            var top3Posts = posts.OrderByDescending(p => p.Likes).Take(3);
            Console.WriteLine("\nTop 3 most liked posts:");
            foreach (var post in top3Posts)
            {
                Console.WriteLine($"- {post.Content} with {post.Likes} likes.");
            }
        }
    }
}
