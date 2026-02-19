using Microsoft.Data.SqlClient;
using System.Text.Json;
using NASA_API_App.Models;
using System.Data;

namespace NASA_API_App.services
{
    public class ApodService
    {
        private readonly string _connectionString = "Server=.\\SQLEXPRESS;Database=NasaApodDB;Trusted_Connection=True;TrustServerCertificate=True;";
        private readonly string _apiKey = "XAulGze7TgJYOhJ8aZSUzrVVt8qxBEqNmRvgT0pJ";

        public async Task FetchAndSaveData()
        {
            using var client = new HttpClient();

            var url = $"https://api.nasa.gov/planetary/apod?api_key={_apiKey}&count=10";

            var response = await client.GetAsync(url);
            var json = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var apodData = JsonSerializer.Deserialize<List<NASA_APOD_Model>>(json, options);

            if (apodData != null)
            {
                foreach (var apod in apodData)
                {
                    SaveToDB(apod);
                }
            }
        }

        public void SaveToDB(NASA_APOD_Model dto)
        {
            SqlConnection connection = new SqlConnection(_connectionString);
            string query = "IF NOT EXISTS (SELECT 1 FROM ApodData WHERE ApodDate = @Date) " +
                           "INSERT INTO ApodData (ApodDate, Title, Explanation, Url, MediaType, ServiceVersion) " +
                           "VALUES (@Date, @Title, @Explanation, @Url, @MediaType, @ServiceVersion)";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.Add("@Date", SqlDbType.Date).Value = dto.Date ?? (object)DBNull.Value;
            command.Parameters.Add("@Title", SqlDbType.NVarChar, 255).Value = dto.Title ?? (object)DBNull.Value;
            command.Parameters.Add("@Explanation", SqlDbType.NVarChar, -1).Value = dto.Explanation ?? (object)DBNull.Value;
            command.Parameters.Add("@Url", SqlDbType.NVarChar, -1).Value = dto.URL ?? (object)DBNull.Value;
            command.Parameters.Add("@MediaType", SqlDbType.NVarChar, 50).Value = dto.MediaType ?? (object)DBNull.Value;
            command.Parameters.Add("@ServiceVersion", SqlDbType.NVarChar, 50).Value = dto.ServiceVersion ?? (object)DBNull.Value;

            connection.Open();
            command.ExecuteNonQuery();
        }

        public List<NASA_APOD_Model> GetAllDataFromDB()
        { 
            var apodList = new List<NASA_APOD_Model>();
            SqlConnection connection = new SqlConnection(_connectionString);
            string sql = "SELECT ApodDate, Title, Explanation, Url, MediaType, ServiceVersion FROM ApodData";
            SqlCommand command = new SqlCommand(sql, connection);

            connection.Open();
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                var apod = new NASA_APOD_Model
                {
                    Date = reader["ApodDate"].ToString(),
                    Title = reader["Title"].ToString(),
                    Explanation = reader["Explanation"].ToString(),
                    URL = reader["Url"].ToString(),
                    MediaType = reader["MediaType"].ToString(),
                    ServiceVersion = reader["ServiceVersion"].ToString()
                };
                apodList.Add(apod);
            }
            return apodList;
        }
    }
}
