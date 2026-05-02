using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinancialApp.Data;
using FinancialApp.Models;

namespace FinancialApp.Controllers
{
    /// <summary>
    /// Контроллер для управления статьями расходов
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ExpenseItemsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ExpenseItemsController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получить список всех статей расходов
        /// </summary>
        [HttpGet]
        public IActionResult GetAll()
        {
            var items = _context.ExpenseItems.Include(e => e.Category).ToList();
            return Ok(items);
        }

        /// <summary>
        /// Получить статью расхода по ID
        /// </summary>
        /// <param name="id">ID статьи расхода</param>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            // Ищем статью расхода вместе с категорией
            var item = _context.ExpenseItems.Include(e => e.Category).FirstOrDefault(e => e.Id == id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        /// <summary>
        /// Создать новую статью расхода
        /// </summary>
        /// <param name="dto">Данные для создания статьи расхода</param>
        [HttpPost]
        public IActionResult Create([FromBody] CreateExpenseItemDto dto)
        {
            // Проверяем, существует ли указанная категория
            var category = _context.Categories.Find(dto.CategoryId);
            if (category == null)
                return BadRequest("Категория не найдена");

            var item = new ExpenseItem
            {
                Name = dto.Name,
                CategoryId = dto.CategoryId,
                IsActive = dto.IsActive
            };

            _context.ExpenseItems.Add(item);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
        }

        /// <summary>
        /// Обновить существующую статью расхода
        /// </summary>
        /// <param name="id">ID обновляемой статьи расхода</param>
        /// <param name="dto">Новые данные</param>
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] CreateExpenseItemDto dto)
        {
            var existing = _context.ExpenseItems.Find(id);
            if (existing == null) return NotFound();

            var category = _context.Categories.Find(dto.CategoryId);
            if (category == null)
                return BadRequest("Категория не найдена");

            existing.Name = dto.Name;
            existing.CategoryId = dto.CategoryId;
            existing.IsActive = dto.IsActive;

            _context.SaveChanges();
            return NoContent();
        }

        /// <summary>
        /// Удалить статью расхода
        /// </summary>
        /// <param name="id">ID статьи расхода</param>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = _context.ExpenseItems.Find(id);
            if (item == null) return NotFound();

            _context.ExpenseItems.Remove(item);
            _context.SaveChanges();
            return NoContent();
        }
    }

    /// <summary>
    /// DTO для создания/обновления статьи расхода
    /// </summary>
    public class CreateExpenseItemDto
    {
        /// <summary>Название статьи расхода</summary>
        public string Name { get; set; }
        /// <summary>ID категории, к которой относится статья</summary>
        public int CategoryId { get; set; }
        /// <summary>Активна ли статья (можно ли использовать в транзакциях)</summary>
        public bool IsActive { get; set; }
    }
}