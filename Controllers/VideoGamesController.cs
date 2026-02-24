using DapperCourse.Models;
using DapperCourse.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DapperCourse.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoGamesController : ControllerBase
    {
        private readonly IVideoGameRepo _VideoGameRepo;

        public VideoGamesController(IVideoGameRepo VideoGameRepo)
        {
            _VideoGameRepo = VideoGameRepo;
        }
        [HttpGet]

        public async Task<ActionResult<List<VideoGame>>> GetAll()
        {
            var VideoGame = await _VideoGameRepo.GetAllVideoGames();
            return Ok(VideoGame);

        }

        [HttpGet("{id}")]
        public async Task<ActionResult<VideoGame>> GetById(int id)
        {
            var VideoGame = await _VideoGameRepo.GetVideoGamebyId(id);
            if (VideoGame == null)
            {
                return NotFound("VideoGame not found, please chech id and retry");
            }
            return Ok(VideoGame);
        }


        [HttpPost]
        public async Task<ActionResult<VideoGame>> Create(VideoGame videoGame)
        {
            await _VideoGameRepo.CreateVideoGame(videoGame);
            //return Ok();"
            return CreatedAtAction("GetById", new { id = videoGame.Id }, videoGame);

        }


        [HttpPut("{id}", Name = "GetById")]
        public async Task<ActionResult<VideoGame>> Update(int id, VideoGame videoGame)
        {
            var existingVideoGame = await _VideoGameRepo.GetVideoGamebyId(id);
            if (existingVideoGame == null)
                return NotFound("VideoGame not found, please chech id and retry");

            videoGame.Id = id;
            //var VideoGame = await _VideoGameRepo.UpdateVideoGame(videoGame);
            await _VideoGameRepo.UpdateVideoGame(videoGame);
            return NoContent();
            //return Ok(VideoGame);
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var existingVideoGame = await _VideoGameRepo.GetVideoGamebyId(id);
            if (existingVideoGame == null)
                return NotFound("VideoGame not found, please chech id and retry");
            await _VideoGameRepo.DeleteVideoGame(id);
            return Ok();
        }







    }
}
