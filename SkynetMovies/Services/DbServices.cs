using Microsoft.Data.SqlClient;
using SkynetMovies.Models;

namespace SkynetMovies.Services
{
    public class DbServices
    {

        const string cstConnectionString = "Server=PC-TMZ\\SQLEXPRESS;user id=sa;Password=wrn6DnjF6sGmh3jDKBvH;Database=Movie;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";
        public List<Movie> GetMovies()
        {
            List<Movie> movies = new List<Movie>();

            string queryStringSelect = "SELECT M.Id_Movie, M.Name, M.DateSortie, M.Note, M.Description, M.CoversUrl, M.Time, M.Director, M.Path FROM Movies AS M";

            using (SqlConnection connection = new SqlConnection(
               cstConnectionString))
            {
                connection.Open();

                SqlCommand command = new SqlCommand(queryStringSelect, connection);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var movie = new Movie();

                        movie.ID = reader.GetGuid(0);
                        movie.Name = reader.GetString(1);
                        if (reader.IsDBNull(2))
                        {
                            movie.DateSortie = "N/A";
                        }
                        else
                        {
                            movie.DateSortie = reader.GetString(2);
                        }
                        if (reader.IsDBNull(3))
                        {
                            movie.Note = "N/A";
                        }
                        else
                        {
                            movie.Note = reader.GetString(3);
                        }
                        if (reader.IsDBNull(4))
                        {
                            movie.Description = "N/A";
                        }
                        else
                        {
                            movie.Description = reader.GetString(4);
                        }
                        if (reader.IsDBNull(5))
                        {
                            movie.CoversURL = "N/A";
                        }
                        else
                        {
                            movie.CoversURL = reader.GetString(5);
                        }
                        if (reader.IsDBNull(6))
                        {
                            movie.Time = "N/A";
                        }
                        else
                        {
                            movie.Time = reader.GetString(6);
                        }
                        if (reader.IsDBNull(7))
                        {
                            movie.Director = "N/A";
                        }
                        else
                        {
                            movie.Director = reader.GetString(7);
                        }
                        if (reader.IsDBNull(8))
                        {
                            movie.Path = "N/A";
                        }
                        else
                        {
                            movie.Path = reader.GetString(8);
                        }

                        movies.Add(movie);
                    }
                }
                connection.Close();

            }
            return movies;
        }

        public int getMoviesNumber(List<Movie> Movies)
        {
            return Movies.Count();
        }
    }
}
