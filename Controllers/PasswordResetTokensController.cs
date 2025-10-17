using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InstitutoApi.Data;
using InstitutoApi.Models;

namespace InstitutoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PasswordResetTokenController : ControllerBase
    {
        private readonly InstitutoDbContext _context;
        public PasswordResetTokenController(InstitutoDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _context.PasswordResetTokens.ToListAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var key = ConvertKey(id);
            var item = await _context.PasswordResetTokens.FindAsync(key);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PasswordResetToken obj)
        {
            _context.PasswordResetTokens.Add(obj);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = GetKey(obj) }, obj);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] PasswordResetToken obj)
        {
            var key = ConvertKey(id);
            var existing = await _context.PasswordResetTokens.FindAsync(key);
            if (existing == null) return NotFound();
            _context.Entry(obj).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var key = ConvertKey(id);
            var obj = await _context.PasswordResetTokens.FindAsync(key);
            if (obj == null) return NotFound();
            _context.PasswordResetTokens.Remove(obj);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private object ConvertKey(string id)
        {
            // numeric Id
            if (typeof(PasswordResetToken).GetProperty("Id") != null) return Convert.ChangeType(id, typeof(long));
            // string primary keys
            if (typeof(PasswordResetToken).GetProperty("Cue") != null) return id;
            if (typeof(PasswordResetToken).GetProperty("Anio") != null) return Convert.ChangeType(id, typeof(int));
            if (typeof(PasswordResetToken).GetProperty("Key") != null) return id;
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
