using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace MovieDesktop
{
    internal class Database
    {
        private const string ConnectionString = "Server=localhost;Database=moviedb;Uid=root;Pwd=;";

        public static List<Movie> GetMovies()
        {
            var movies = new List<Movie>();

            using (var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();

                string querry = "SELECT * FROM movies";

                using(var cmd = new MySqlCommand(querry, conn))
                {
                    using(var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32("id");
                            string title = reader.GetString("title");
                            string genre = reader.GetString("genre");
                            int year = reader.GetInt32("year");
                            double rating = reader.GetDouble("rating");

                            movies.Add(new Movie(id, title, genre, year, rating));
                        }
                    }
                }
            }
            return movies;
        }

        public static void UpdateMovie(int id, string title, string genre, int year, double rating)
        {
            using (var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();

                string querry = "UPDATE movies SET title=@title, genre=@genre, year=@year, rating=@rating WHERE id = @id";

                using (var cmd = new MySqlCommand(querry, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@title", title);
                    cmd.Parameters.AddWithValue("@genre", genre);
                    cmd.Parameters.AddWithValue("@year", year);
                    cmd.Parameters.AddWithValue("@rating", rating);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
