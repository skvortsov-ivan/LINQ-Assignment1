using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace LINQ
{
    public static class MovieSorting
    {
        public static void MoviesAbove8(List<Movie> movies)
        {
            Console.WriteLine("All movies with a rating above 8:\n");
            var filtered = movies.Where(m => m.Rating > 8);
            foreach (var movie in filtered)
            {
                Console.WriteLine($"{movie.Title} has a rating of {movie.Rating}");
            }
        }

        public static void MoviesAbove8v2(List<Movie> movies)
        {
            Console.WriteLine("\nAll movies with a rating above 8:\n");
            var filtered = movies.Where(m => m.Rating > 8).Select(m => m.Title);
            foreach (var movie in filtered)
            {
                Console.WriteLine($"{movie}");
            }
        }

        public static void FirstDicaprio(List<Movie> movies)
        {
            Console.WriteLine("\nFirst Dicaprio Movie:\n");
            var filtered = movies.Where(m => m.Cast.Contains("Leonardo DiCaprio")).FirstOrDefault();
            Console.WriteLine($"{filtered.Title}");
        }

        public static void GroupByGenre(List<Movie> movies)
        {
            Console.WriteLine("\nMovies in each category:");
            var filtered = movies.GroupBy(m => m.Genre);
            foreach (var group in filtered)
            {
                Console.WriteLine($"\nThe genre {group.Key} contains: {group.Count()} movies\n");
                //foreach (var movie in group)
                //{
                    //Console.WriteLine($"{movie.Title}");
                //}
            }
        }

        public static void FindRomance(List<Movie> movies)
        {
            Console.WriteLine("\nAll movies in the Romance genre\n");
            var filtered = movies.Where(m => m.Genre == "Romance").Select(m => m.Title).Distinct();
            foreach (var movie in filtered)
            {
                Console.WriteLine($"{movie}");
            }
            
        }

        public static void HighestRatedGenre(List<Movie> movies)
        {
            var genreRatings = new Dictionary<string, double>();
            var filtered = movies.GroupBy(m => m.Genre);
            foreach (var group in filtered)
            {
                genreRatings.Add(group.Key, group.Average(m => m.Rating));
            }

            var highest = genreRatings.MaxBy(r => r.Value);
            Console.WriteLine($"\nThe highest rated genre is {highest.Key} with an average rating of {highest.Value}");
        }

    }
}
