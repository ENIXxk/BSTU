using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Data;
using System.Threading.Tasks;
using System;
using WpfAppL4_5.Models;
using WpfAppL4_5.Repositories;

public class GameRepository : IGameRepository
{
    private readonly SqlConnection _connection;
    private readonly SqlTransaction _transaction;

    public GameRepository(SqlConnection connection, SqlTransaction transaction)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        _transaction = transaction;
    }

    public async Task<ObservableCollection<Game>> GetGamesAsync()
    {
        var games = new ObservableCollection<Game>();
        string query = "SELECT * FROM All_Games;";

        using (var command = new SqlCommand(query, _connection, _transaction))
        {
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    games.Add(ReadGame(reader));
                }
            }
        }

        return games;
    }

    public async Task<ObservableCollection<Game>> GetPopularGames()
    {
        var games = new ObservableCollection<Game>();
        string query = "SELECT TOP 4 * FROM All_Games ORDER BY NumberOfPurchases DESC, Rating ASC;";

        using (var command = new SqlCommand(query, _connection, _transaction))
        {
            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    games.Add(ReadGame(reader));
                }
            }
        }

        return games;
    }

    public async Task<ObservableCollection<Game>> SearchGamesAsync(string searchPattern)
    {
        var games = new ObservableCollection<Game>();

        using (var command = new SqlCommand("SearchGames", _connection, _transaction))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@SearchPattern", $"%{searchPattern}%");

            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    games.Add(ReadGame(reader));
                }
            }
        }
        return games;
    }

    public async Task<ObservableCollection<Game>> GetGamesAsync(string category, string country, string sortOrder)
    {
        var games = new ObservableCollection<Game>();

        string query = "SELECT * FROM All_Games WHERE 1=1";

        using (var command = new SqlCommand())
        {
            command.Connection = _connection;
            command.Transaction = _transaction;

            if (!string.IsNullOrEmpty(category) && category != "All")
            {
                query += " AND Category LIKE @Category";
                command.Parameters.AddWithValue("@Category", category);
            }
            if (!string.IsNullOrEmpty(country) && country != "All")
            {
                query += " AND CountryOfOrigin = @Country";
                command.Parameters.AddWithValue("@Country", country);
            }

            switch (sortOrder)
            {
                case "Цена (по возрастанию)":
                    query += " ORDER BY Price ASC";
                    break;
                case "Цена (по убыванию)":
                    query += " ORDER BY Price DESC";
                    break;
                case "Рейтинг (по возрастанию)":
                    query += " ORDER BY Rating ASC";
                    break;
                case "Рейтинг (по убыванию)":
                    query += " ORDER BY Rating DESC";
                    break;
                default:
                    query += " ORDER BY FullName ASC";
                    break;
            }

            command.CommandText = query;

            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    games.Add(ReadGame(reader));
                }
            }
        }

        return games;
    }


    public async Task<ObservableCollection<Game>> GetFavoriteGamesAsync(int userId)
    {
        var games = new ObservableCollection<Game>();

        string query = @"
            SELECT ag.* 
            FROM All_Games ag
            INNER JOIN FavoriteGames fg ON ag.Id = fg.GameId
            WHERE fg.UserID = @userId";

        using (var command = new SqlCommand(query, _connection, _transaction))
        {
            command.Parameters.AddWithValue("@userId", userId);

            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    games.Add(ReadGame(reader));
                }
            }
        }

        return games;
    }

    private Game ReadGame(SqlDataReader reader)
    {
        return new Game
        {
            Id = (int)reader["Id"],
            FullName = reader["FullName"].ToString(),
            Description = reader["Description"].ToString(),
            Price = (decimal)reader["Price"],
            Rating = reader["Rating"] != DBNull.Value ? (float?)Convert.ToDouble(reader["Rating"]) : null,
            Category = reader["Category"].ToString(),
            Size = reader["Size"].ToString(),
            CountryOfOrigin = reader["CountryOfOrigin"].ToString(),
            Discount = reader["Discount"] != DBNull.Value ? (float?)Convert.ToDouble(reader["Discount"]) : null,
            IsAvailable = Convert.ToBoolean(reader["IsAvailable"]),
            ImageUrls = reader["ImageUrls"]?.ToString().Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries),
            RelatedProducts = reader["RelatedProducts"]?.ToString().Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries),
            NumberOfPurchases = (int)reader["NumberOfPurchases"]
        };
    }
}
