using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ
{
    public class Movie
    {
        public string Title { get; set; }
        public string Genre { get; set; }
        public List<string> Cast { get; set; }
        public double Rating { get; set; } // from 0.0 to 10.0

        public Movie(string title, string genre, List<string> cast, double rating)
        {
            Title = title;
            Genre = genre;
            Cast = cast;
            Rating = rating;
        }
    }


}
