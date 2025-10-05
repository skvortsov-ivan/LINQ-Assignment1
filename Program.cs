namespace LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var movies = MovieRepository.GetMovies();

            MovieSorting.MoviesAbove8(movies);
            MovieSorting.MoviesAbove8v2(movies);
            MovieSorting.FirstDicaprio(movies);
            MovieSorting.GroupByGenre(movies);
            MovieSorting.FindRomance(movies);
            MovieSorting.HighestRatedGenre(movies);
        }
    }
}
