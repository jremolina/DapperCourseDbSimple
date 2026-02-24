using System;
using DapperCourse.Models;

namespace DapperCourse.Repositories;

public interface IVideoGameRepo
{
    Task<List<VideoGame>> GetAllVideoGames();
    Task<VideoGame> GetVideoGamebyId(int id);
    Task CreateVideoGame(VideoGame videoGame);
    Task<VideoGame> UpdateVideoGame(VideoGame videoGame);
    Task DeleteVideoGame(int id);

}
