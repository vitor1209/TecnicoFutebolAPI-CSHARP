using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TecnicoFutebol.Context;
using TecnicoFutebol.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace TecnicoFutebol.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ElencoController : ControllerBase
    {
        private readonly TecnicoFutebolContext _context;
        public ElencoController(TecnicoFutebolContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Jogador>>> Get()
        {
            if (_context.jogadores is null)
            {
                return NotFound();
            }

            var jogadores = await _context.jogadores.ToListAsync();

            return Ok(jogadores);
        }

        [HttpGet("{id:int}/{camisa:int}/{nome}")]
        public async Task<ActionResult<IEnumerable<Jogador>>> Get(int? id, int? camisa, string? nome)
        {

            if (_context.jogadores is null)
            {
                return NotFound();
            }

            IQueryable<Jogador> query = _context.jogadores;

            if (id.HasValue)
                query = query.Where(j => j.JogadorId == id);

            if (camisa.HasValue)
                query = query.Where(j => j.Camisa == camisa);

            if (!string.IsNullOrWhiteSpace(nome))
                query = query.Where(j => j.Nome.Contains(nome));

            var jogadores = await query.ToListAsync();

            return Ok(jogadores);
        }

        [HttpDelete("{camisa:int}")]
        public async Task<ActionResult<Jogador>> Delete(int camisa)
        {
            if (_context.jogadores is null)
                return NotFound("erro ao conectar com o Banco de dados...");

            var query = _context.jogadores
                .Where(j => j.Camisa == camisa);

            var jogador = await query.FirstOrDefaultAsync();

            if (jogador is null)
                return NotFound("jogador nao encontrado...");

            _context.jogadores.Remove(jogador);
            await _context.SaveChangesAsync();

            return Ok(jogador);
        }

        [HttpPut]
        public async Task<ActionResult<Jogador>> Put(int camisa, string Nome, string Posicao, float OVR)
        {

            if (_context.jogadores is null)
                return NotFound("erro ao conectar com o Banco de dados...");

            var query = _context.jogadores
                          .Where(j => j.Camisa == camisa);

            var jogador = await query.FirstOrDefaultAsync();

            if (jogador == null)
                return NotFound("Jogador não encontrado");

            jogador.Nome = Nome;
            jogador.Posicao = Posicao;
            jogador.OVR = OVR;

            await _context.SaveChangesAsync();

            return Ok(jogador);
        }

        [HttpPost]
        public async Task<ActionResult<Jogador>> Post(Jogador jogador)
        {
            if (_context.jogadores is null)
                return NotFound("erro ao conectar com o Banco de dados...");

            var query = _context.jogadores
                          .Where(j => j.Camisa == jogador.Camisa);

            var jogadorDB = await query.FirstOrDefaultAsync();

            if (jogadorDB != null)
                return NotFound("Já existe um jogador com essa camisa");


            _context.jogadores.Add(jogador);
            await _context.SaveChangesAsync();

            return Ok(jogador);
        }
    }
}
