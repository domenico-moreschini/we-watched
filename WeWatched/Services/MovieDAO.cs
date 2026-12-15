using System.Collections.Generic;
using System.Threading.Tasks;
using WeWatched.Exceptions;

namespace WeWatched.Services;

public class MovieDAO
{
    public static Task<List<Movie>> FindMoviesByUser(User user)
    {
        throw new DependentClassCallDuringUnitTestException(
            "MovieDAO should not be invoked on an unit test.");
    }
}