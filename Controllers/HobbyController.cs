using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinalProject.Data;
using FinalProject.Models;
 
namespace FinalProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HobbyController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
 
        public HobbyController(ApplicationDbContext context)
        {
            _context = context;
        }
 
        // Read hobbies
        [HttpGet]
        public async Task<IActionResult> Get(int? id)
        {
            if (id == null || id == 0)
            {
                return Ok(await _context.Hobby
                    .OrderBy(f => f.Id)
                    .Take(5)
                    .ToListAsync());
            }
 
            var hobby = await _context.Hobby.FindAsync(id);
 
            if (hobby == null)
                return NotFound();
 
            return Ok(hobby);
        }
 
        // Create hobby
        [HttpPost]
        public async Task<IActionResult> Post(Hobby hobby)
        {
            _context.Hobby.Add(hobby);
            await _context.SaveChangesAsync();
 
            return Ok(hobby);
        }
 
        // Update hobby
        [HttpPut]
        public async Task<IActionResult> Put(int id, Hobby hobby)
        {
            var existing = await _context.Hobby.FindAsync(id);
 
            if (existing == null)
                return NotFound();
 
            existing.Id = hobby.Id;
            existing.Name = hobby.Name;
            existing.Description = hobby.Description;
            existing.SkillLevel = hobby.SkillLevel;
 
            await _context.SaveChangesAsync();
 
            return Ok(existing);
        }
 
        // Delete hobby
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var hobby = await _context.Hobby.FindAsync(id);
 
            if (hobby == null)
                return NotFound();
 
            _context.Hobby.Remove(hobby);
            await _context.SaveChangesAsync();
 
            return Ok();
        }
    }
}