using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api__Atividade.Context;
using Api__Atividade.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api__Atividade.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MusicasController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly string _uploadPath;

        public MusicasController(AppDbContext context)
        {
            _context = context;
            _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

            if (!Directory.Exists(_uploadPath))
            {
                Directory.CreateDirectory(_uploadPath);
            }
        }

        // POST: api/Musicas
        // Cria uma nova música e faz o upload dos arquivos
        [HttpPost]
        public async Task<ActionResult<Musica>> PostMusica([FromForm] MusicaFormDto musicaDto)
        {
            // Salvar a imagem no servidor
            var imagemCaminho = Path.Combine(_uploadPath, musicaDto.Imagem.FileName);
            using (var stream = new FileStream(imagemCaminho, FileMode.Create))
            {
                await musicaDto.Imagem.CopyToAsync(stream);
            }

            // Salvar a música MP3 no servidor
            var musicaCaminho = Path.Combine(_uploadPath, musicaDto.MusicaArquivo.FileName);
            using (var stream = new FileStream(musicaCaminho, FileMode.Create))
            {
                await musicaDto.MusicaArquivo.CopyToAsync(stream);
            }

            // Criar o objeto Musica com os caminhos dos arquivos
            var musica = new Musica
            {
                Nome = musicaDto.Nome,
                Artista = musicaDto.Artista,
                Duracao = musicaDto.Duracao,
                Genero = musicaDto.Genero,
                ImagemCaminho = $"~/uploads/{musicaDto.Imagem.FileName}",
                MusicaCaminho = $"~/uploads/{musicaDto.MusicaArquivo.FileName}"
            };

            // Salvar a música no banco de dados
            _context.Musicas.Add(musica);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMusica), new { id = musica.Id }, musica);
        }

        // GET: api/Musicas
        // Retorna a lista completa de todas as músicas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Musica>>> GetMusicas()
        {
            return await _context.Musicas.ToListAsync();
        }

        // GET: api/Musicas/5
        // Retorna uma música específica pelo seu ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Musica>> GetMusica(int id)
        {
            var musica = await _context.Musicas.FindAsync(id);

            if (musica == null)
            {
                return NotFound();
            }

            return musica;
        }

        // PUT: api/Musicas/5
        // Atualiza uma música existente
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMusica(int id, Musica musica)
        {
            if (id != musica.Id)
            {
                return BadRequest();
            }

            _context.Entry(musica).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Musicas.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Musicas/5
        // Exclui uma música pelo seu ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMusica(int id)
        {
            var musica = await _context.Musicas.FindAsync(id);
            if (musica == null)
            {
                return NotFound();
            }

            _context.Musicas.Remove(musica);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
