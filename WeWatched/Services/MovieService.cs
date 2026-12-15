using System.Collections.Generic;
using WeWatched.Exceptions;

namespace WeWatched.Services
{
    public class MovieService
    {
        public List<string> GetGenresWatchedByFriend(User searchedUser)
        {
            var currentUser = UserSession.GetInstance().GetCurrentLoggedUser();
            var isFriend = false;

            if (currentUser != null)
            {
                // check if friend is actually a friend of the logged user
                foreach(User currentFriend in currentUser.GetFriends())
                {
                    if (currentFriend.Equals(searchedUser))
                    {
                        isFriend = true;
                        break;
                    }
                }

                var genreList = new List<string>();
                // get the list of friend's watched genres without duplicates
                if (isFriend)
                {
                    var movies = MovieDAO.FindMoviesByUser(searchedUser).Result;
                    foreach (var movie in movies)
                    {
                        if (!genreList.Contains(movie.Genre))
                        {
                            genreList.Add(movie.Genre);
                        }
                    }
                }

                return genreList;
            }
            else
            {
                throw new UserNotLoggedInException();
            }
        }
    }
}
