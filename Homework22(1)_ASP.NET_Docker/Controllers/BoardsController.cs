using Homework22_1__ASP.NET_Docker.Data;
using Homework22_1__ASP.NET_Docker.Models;
using Homework22_1__ASP.NET_Docker.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Homework22_1__ASP.NET_Docker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BoardsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly RedisCacheService _cache;

        private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(60);

        public BoardsController(AppDbContext db, RedisCacheService cache)
        {
            _db = db;
            _cache = cache;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _db.Boards.AsNoTracking().ToListAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var key = $"board:{id}";
            var cached = await _cache.GetAsync<Board>(key);
            if (cached != null) return Ok(cached);

            var board = await _db.Boards
                .Include(b => b.Lists)
                    .ThenInclude(l => l.Cards)
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id);

            if (board == null) return NotFound();
            await _cache.SetAsync(key, board, CacheTtl);
            return Ok(board);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Board dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title)) return BadRequest("Title required");
            _db.Boards.Add(dto);
            await _db.SaveChangesAsync();
            // no specific cache to remove (no id yet)
            return CreatedAtAction(nameof(Get), new { id = dto.Id }, dto);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Board dto)
        {
            if (id != dto.Id) return BadRequest();
            var existing = await _db.Boards.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Title = dto.Title;
            existing.Description = dto.Description;
            await _db.SaveChangesAsync();

            // invalidate cache
            await _cache.RemoveAsync($"board:{id}");
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _db.Boards.FindAsync(id);
            if (existing == null) return NotFound();
            _db.Boards.Remove(existing);
            await _db.SaveChangesAsync();
            await _cache.RemoveAsync($"board:{id}");
            return NoContent();
        }

        [HttpGet("cache/stats")]
        public IActionResult CacheStats() => Ok(new { hits = _cache.Stats().hits, misses = _cache.Stats().misses });
    }

}
