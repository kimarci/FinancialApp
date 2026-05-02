using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FinancialApp.Data;
using FinancialApp.Models;

namespace FinancialApp.Controllers
{
    /// <summary>
    /// Контроллер для управления категориями расходов
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получить список всех категорий
        /// </summary>
        [HttpGet]
        public IActionResult GetAll()
        {
            var categories = _context.Categories.ToList();
            return Ok(categories);
        }

        /// <summary>
        /// Получить категорию по ID
        /// </summary>
        /// <param name="id">ID категории</param>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null) return NotFound();
            return Ok(category);
        }

        /// <summary>
        /// Создать новую категорию
        /// </summary>
        /// <param name="category">Данные категории</param>
        [HttpPost]
        public IActionResult Create([FromBody] Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
        }

        /// <summary>
        /// Обновить существующую категорию
        /// </summary>
        /// <param name="id">ID обновляемой категории</param>
        /// <param name="category">Новые данные</param>
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Category category)
        {
            if (id != category.Id) return BadRequest();
            var existing = _context.Categories.Find(id);
            if (existing == null) return NotFound();

            existing.Name = category.Name;
            existing.MonthlyBudget = category.MonthlyBudget;
            existing.IsActive = category.IsActive;

            _context.SaveChanges();
            return NoContent();
        }

        /// <summary>
        /// Удалить категорию по ID
        /// </summary>
        /// <param name="id">ID удаляемой категории</param>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var category = _context.Categories.Find(id);
            if (category == null) return NotFound();

            _context.Categories.Remove(category);
            _context.SaveChanges();
            return NoContent();
        }
    }
}