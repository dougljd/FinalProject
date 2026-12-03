using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinalProject.Data;
using FinalProject.Models;

namespace FinalProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MembersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Read members
        [HttpGet]
        public async Task<IActionResult> Get(int? id)
        {
            if (id == null || id == 0)
            {
                return Ok(await _context.Members
                    .OrderBy(m => m.MemberId)
                    .Take(5)
                    .ToListAsync());
            }

            var member = await _context.Members.FindAsync(id);

            if (member == null)
                return NotFound();

            return Ok(member);
        }

        // Create member
        [HttpPost]
        public async Task<IActionResult> Post(Members member)
        {
            _context.Members.Add(member);
            await _context.SaveChangesAsync();

            return Ok(member);
        }

        // Update member
        [HttpPut]
        public async Task<IActionResult> Put(int id, Members member)
        {
            var existing = await _context.Members.FindAsync(id);

            if (existing == null)
                return NotFound();

            existing.FullName = member.FullName;
            existing.Birthdate = member.Birthdate;
            existing.CollegeProgram = member.CollegeProgram;
            existing.YearInProgram = member.YearInProgram;

            await _context.SaveChangesAsync();

            return Ok(existing);
        }

        // Delete member
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var member = await _context.Members.FindAsync(id);

            if (member == null)
                return NotFound();

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}