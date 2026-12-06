using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinalProject.Data;
using FinalProject.Models;

namespace FinalProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoodsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FoodsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Read foods
        [HttpGet]
        public async Task<IActionResult> Get(int? id)
        {
            if (id == null || id == 0)
            {
                return Ok(await _context.Foods
                    .OrderBy(f => f.FoodId)
                    .Take(5)
                    .ToListAsync());
            }

            var food = await _context.Foods.FindAsync(id);

            if (food == null)
                return NotFound();
            
            return Ok(food);
        }

        // Create food
        [HttpPost]
        public async Task<IActionResult> Post(Food food)
        {
            _context.Foods.Add(food);
            await _context.SaveChangesAsync();

            return Ok(food);
        }

        // Update food
        [HttpPut]
        public async Task<IActionResult> Put(int id, Food food)
        {
            var existing = await _context.Foods.FindAsync(id);

            if (existing == null)
                return NotFound();

            existing.Name = food.Name;
            existing.Category = food.Category;
            existing.Cuisine = food.Cuisine;
            existing.Calories = food.Calories;
            existing.IsVegetarian = food.IsVegetarian;

            await _context.SaveChangesAsync();

            return Ok(existing);
        }

        // Delete food
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var food = await _context.Foods.FindAsync(id);

            if (food == null)
                return NotFound();

            _context.Foods.Remove(food);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
