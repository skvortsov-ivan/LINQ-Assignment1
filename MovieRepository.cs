using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LINQ;

namespace LINQ
{
    public static class MovieRepository
    {
        public static List<Movie> GetMovies() => new List<Movie>
        {
            new Movie ( "Skyfall", "Action", new List<string> { "Daniel Craig", "Judi Dench" }, 7.8 ),
            new Movie ( "The Notebook", "Romance", new List<string> { "Ryan Gosling", "Rachel McAdams" }, 7.9 ),
            new Movie ( "Inception", "Sci-Fi", new List<string> { "Leonardo DiCaprio", "Tom Hardy" }, 8.8 ),
            new Movie ( "Titanic", "Romance", new List<string> { "Leonardo DiCaprio", "Kate Winslet" }, 7.8 ),
            new Movie ( "Mad Max: Fury Road", "Action", new List<string> { "Tom Hardy", "Charlize Theron" }, 8.1 )
        };
    };


}
