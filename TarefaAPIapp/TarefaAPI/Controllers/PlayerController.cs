using TarefaAPI.Model;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace TarefaAPI.Controllers
{
    public class PlayerController : ControllerBase
    {
        public static List<Player> players = new()
        {
            new Player {Id = "1", Vida = "100", QuantidadedeItens = "0", PosicaoX = "0", PosicaoY = "0", PosicaoZ = "0" },
        };

        [HttpGet]
        [Route("api/player")]
        public IActionResult GetPlayers()
        {
            return Ok(players);
        }

        [HttpGet]
        [Route("api/player/{id}")]
        public IActionResult GetPlayerById (string id)
        {
            var player = players.FirstOrDefault(a => a.Id == id);
            if (player == null)
            {
                return NotFound();
            }
            return Ok(player);
        }
        [HttpPost]
        [Route("api/player")]
        public IActionResult AddPlayer([FromBody] Player novoPlayer)
        {
            players.Add(novoPlayer);
            return Ok(novoPlayer);
        }

        [HttpDelete]
        [Route("api/player/{id}")]
        public IActionResult DeletePlayer(string id)
        {
            var player = players.FirstOrDefault(a => a.Id == id);
            if (player == null)
            {
                return NotFound();
            }
            players.Remove(player);
            return Ok();
        }
        [HttpPut]
        [Route("api/player/{id}")]
        public IActionResult UpdatePlayer(string id, [FromBody] Player playerAtualizado)
        {
            var player = players.FirstOrDefault(a => a.Id == id);
            if (player == null)
            {
                return NotFound();
            }
            player.Vida = playerAtualizado.Vida;
            player.QuantidadedeItens = playerAtualizado.QuantidadedeItens;
            player.PosicaoX = playerAtualizado.PosicaoX;
            player.PosicaoY = playerAtualizado.PosicaoY;
            player.PosicaoZ = playerAtualizado.PosicaoZ;
            return Ok(player);
        }
    }
}
