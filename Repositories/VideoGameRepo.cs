using Dapper;
using DapperCourse.Models;
using Microsoft.Data.SqlClient;

namespace DapperCourse.Repositories;

public class VideoGameRepo : IVideoGameRepo
{
    private readonly IConfiguration _configuration;
    public VideoGameRepo(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    private SqlConnection GetConnection()
    {
        return new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
    }
    public async Task<List<VideoGame>> GetAllVideoGames()
    {
        using var connection = GetConnection();
        var VideoGamesList = await connection.QueryAsync<VideoGame>("SELECT * FROM VideoGames");
        return VideoGamesList.ToList();


    }

    public async Task<VideoGame> GetVideoGamebyId(int id)
    {

        using (var connection = GetConnection())
        {
            connection.Open();
            var videoGame = await connection.QueryFirstOrDefaultAsync<VideoGame>("SELECT * FROM VideoGames WHERE Id = @id", new { id = id });
            return videoGame!;
        }

    }

    public async Task CreateVideoGame(VideoGame videoGame)
    {
        using var connection = GetConnection();
        var query = "INSERT INTO VideoGames (Title, Publisher, Developer, ReleaseDate) VALUES (@Title, @Publisher, @Developer, @ReleaseDate); SELECT CAST(SCOPE_IDENTITY() as int)";
        int newid = await connection.QuerySingleAsync<int>(query, videoGame);
        videoGame.Id = newid;
        //return videoGame;
    }

    public async Task<VideoGame> UpdateVideoGame(VideoGame videoGame)
    {
        using var connection = GetConnection();
        await connection.ExecuteAsync("UPDATE VideoGames SET Title = @Title, Publisher = @Publisher, Developer = @Developer, ReleaseDate = @ReleaseDate WHERE Id = @Id", videoGame);
        return videoGame;
    }

    public async Task DeleteVideoGame(int id)
    {
        using var connection = GetConnection();
        await connection.ExecuteAsync("DELETE FROM VideoGames WHERE Id = @Id", new { Id = id });

    }


}
