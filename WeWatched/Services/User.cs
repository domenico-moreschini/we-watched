using System.Collections.Generic;

namespace WeWatched.Services;

public class User
{
    private List<Movie> movies = new List<Movie>();
    private List<User> friends = new List<User>();

    public List<User> GetFriends()
    {
        return friends;
    }

    public void AddFriend(User user)
    {
        friends.Add(user);
    }

    public void AddMovie(Movie movie)
    {
        movies.Add(movie);
    }

    public List<Movie> Movies()
    {
        return movies;
    }
}