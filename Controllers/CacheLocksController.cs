using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InstitutoApi.Data;
using InstitutoApi.Models;

namespace InstitutoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CacheLockController : ControllerBase
    {
        private readonly InstitutoDbContext _context;
        public CacheLockController(InstitutoDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _context.CacheLocks.ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var key = ConvertKey(id);
            var item = await _context.CacheLocks.FindAsync(key);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CacheLock obj)
        {
            _context.CacheLocks.Add(obj);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = GetKey(obj) }, obj);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] CacheLock obj)
        {
            var key = ConvertKey(id);
            var existing = await _context.CacheLocks.FindAsync(key);
            if (existing == null) return NotFound();
            _context.Entry(obj).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var key = ConvertKey(id);
            var obj = await _context.CacheLocks.FindAsync(key);
            if (obj == null) return NotFound();
            _context.CacheLocks.Remove(obj);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private object ConvertKey(string id)
        {
            // numeric Id
            if (typeof(CacheLock).GetProperty("Id") != null) return Convert.ChangeType(id, typeof(long));
            // string primary keys
            if (typeof(CacheLock).GetProperty("Cue") != null) return id;
            if (typeof(CacheLock).GetProperty("Anio") != null) return Convert.ChangeType(id, typeof(int));
            if (typeof(CacheLock).GetProperty("Key") != null) return id;
            return id;
        }

        private object GetKey(object obj)
        {
            var t = obj.GetType();
            if (t.GetProperty("Id") != null) return t.GetProperty("Id")!.GetValue(obj);
            if (t.GetProperty("Cue") != null) return t.GetProperty("Cue")!.GetValue(obj);
            if (t.GetProperty("Anio") != null) return t.GetProperty("Anio")!.GetValue(obj);
            if (t.GetProperty("Key") != null) return t.GetProperty("Key")!.GetValue(obj);
            return "";
        }
    }
}
