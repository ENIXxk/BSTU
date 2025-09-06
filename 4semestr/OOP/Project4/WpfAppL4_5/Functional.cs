//using System;
//using System.Collections.ObjectModel;
//using System.Data.SqlClient;
//using System.Threading.Tasks;

//namespace WpfAppL4_5.Services
//{
//    public static class Functional
//    {
//        public static async Task<ObservableCollection<Game>> GetGamesAsync(string connectionString)
//        {
//            var games = new ObservableCollection<Game>();

//            using (var connection = new SqlConnection(connectionString))
//            {
//                await connection.OpenAsync();

//                var query = "SELECT * FROM All_Games";
//                using (var command = new SqlCommand(query, connection))
//                {
//                    using (var reader = await command.ExecuteReaderAsync())
//                    {
//                        while (await reader.ReadAsync())
//                        {
//                            games.Add(ParseGame(reader));
//                        }
//                    }
//                }
//            }

//            return games;
//        }

//        public static async Task<ObservableCollection<Game>> SearchGamesAsync(string connectionString, string searchText)
//        {
//            var games = new ObservableCollection<Game>();

//            using (var connection = new SqlConnection(connectionString))
//            {
//                await connection.OpenAsync();

//                var query = @"SELECT * FROM All_Games WHERE FullName LIKE @Search OR Description LIKE @Search";
//                using (var command = new SqlCommand(query, connection))
//                {
//                    command.Parameters.AddWithValue("@Search", $"%{searchText}%");
//                    using (var reader = await command.ExecuteReaderAsync())
//                    {
//                        while (await reader.ReadAsync())
//                        {
//                            games.Add(ParseGame(reader));
//                        }
//                    }
//                }
//            }

//            return games;
//        }

//        private static Game ParseGame(SqlDataReader reader)
//        {
//            return new Game
//            {
//                Id = (int)reader["Id"],
//                FullName = reader["FullName"].ToString(),
//                Description = reader["Description"].ToString(),
//                Price = (decimal)reader["Price"],
//                Rating = reader["Rating"] != DBNull.Value ? (float?)Convert.ToDouble(reader["Rating"]) : null,
//                Category = reader["Category"].ToString(),
//                Size = reader["Size"].ToString(),
//                CountryOfOrigin = reader["CountryOfOrigin"].ToString(),
//                Discount = reader["Discount"] != DBNull.Value ? (float?)Convert.ToDouble(reader["Discount"]) : null,
//                IsAvailable = Convert.ToBoolean(reader["IsAvailable"]),
//                ImageUrls = reader["ImageUrls"].ToString()?.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries),
//                RelatedProducts = reader["RelatedProducts"].ToString()?.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries),
//                NumberOfPurchases = (int)reader["NumberOfPurchases"]
//            };
//        }
//    }
//}
