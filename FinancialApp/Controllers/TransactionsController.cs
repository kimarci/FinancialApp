using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinancialApp.Data;
using FinancialApp.Models;

namespace FinancialApp.Controllers
{
    /// <summary>
    /// Контроллер для управления транзакциями (расходами)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TransactionsController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получить список всех транзакций
        /// </summary>
        [HttpGet]
        public IActionResult GetAll()
        {
            var transactions = _context.Transactions
                .Include(t => t.ExpenseItem)
                .ThenInclude(e => e.Category)
                .OrderByDescending(t => t.Date)
                .ToList();
            return Ok(transactions);
        }

        /// <summary>
        /// Получить транзакции за конкретный день (со стикером)
        /// </summary>
        /// <param name="date">Дата в формате ГГГГ-ММ-ДД</param>
        [HttpGet("day")]
        public IActionResult GetByDay([FromQuery] DateTime date)
        {
            var transactions = _context.Transactions
                .Include(t => t.ExpenseItem)
                .Where(t => t.Date.Date == date.Date)
                .ToList();

            var totalAmount = transactions.Sum(t => t.Amount);
            string sticker = GetSticker(totalAmount);

            return Ok(new
            {
                date = date.Date,
                totalAmount,
                sticker,
                transactions
            });
        }

        /// <summary>
        /// Получить транзакции за конкретный месяц
        /// </summary>
        /// <param name="year">Год (например, 2025)</param>
        /// <param name="month">Месяц (1-12)</param>
        [HttpGet("month")]
        public IActionResult GetByMonth([FromQuery] int year, [FromQuery] int month)
        {
            var transactions = _context.Transactions
                .Include(t => t.ExpenseItem)
                .Where(t => t.Date.Year == year && t.Date.Month == month)
                .OrderBy(t => t.Date)
                .ToList();

            var totalAmount = transactions.Sum(t => t.Amount);

            return Ok(new
            {
                year,
                month,
                totalAmount,
                transactions
            });
        }

        /// <summary>
        /// Создать новую транзакцию (расход)
        /// </summary>
        /// <param name="dto">Данные транзакции</param>
        [HttpPost]
        public IActionResult Create([FromBody] CreateTransactionDto dto)
        {
            // Проверяем, существует ли статья расхода
            var expenseItem = _context.ExpenseItems.Find(dto.ExpenseItemId);
            if (expenseItem == null)
                return BadRequest("Статья расхода не найдена");

            // Неактивные статьи нельзя выбрать
            if (!expenseItem.IsActive)
                return BadRequest("Нельзя выбрать неактивную статью расхода");

            // Проверка суммы за день
            var todayTransactions = _context.Transactions
                .Where(t => t.Date.Date == dto.Date.Date)
                .Sum(t => t.Amount);

            if (todayTransactions + dto.Amount > 1_000_000)
                return BadRequest("Превышен лимит трат за день (1 000 000 руб.)");

            var transaction = new Transaction
            {
                Date = dto.Date.Date,
                Amount = dto.Amount,
                Comment = dto.Comment,
                ExpenseItemId = dto.ExpenseItemId
            };

            _context.Transactions.Add(transaction);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, transaction);
        }

        /// <summary>
        /// Получить транзакцию по ID
        /// </summary>
        /// <param name="id">ID транзакции</param>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var transaction = _context.Transactions
                .Include(t => t.ExpenseItem)
                .FirstOrDefault(t => t.Id == id);

            if (transaction == null)
                return NotFound();

            return Ok(transaction);
        }

        /// <summary>
        /// Обновить существующую транзакцию
        /// </summary>
        /// <param name="id">ID транзакции</param>
        /// <param name="dto">Новые данные</param>
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] CreateTransactionDto dto)
        {
            var existing = _context.Transactions.Find(id);
            if (existing == null)
                return NotFound();

            // Если статья стала неактивной, запрещаем редактирование
            var expenseItem = _context.ExpenseItems.Find(dto.ExpenseItemId);
            if (expenseItem != null && !expenseItem.IsActive)
                return BadRequest("Нельзя редактировать транзакцию с неактивной статьёй расхода");

            existing.Date = dto.Date.Date;
            existing.Amount = dto.Amount;
            existing.Comment = dto.Comment;
            existing.ExpenseItemId = dto.ExpenseItemId;

            _context.SaveChanges();
            return NoContent();
        }

        /// <summary>
        /// Удалить транзакцию по ID
        /// </summary>
        /// <param name="id">ID транзакции</param>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var transaction = _context.Transactions.Find(id);
            if (transaction == null)
                return NotFound();

            _context.Transactions.Remove(transaction);
            _context.SaveChanges();
            return NoContent();
        }

        /// <summary>
        /// Определяет цвет стикера на основе суммы трат за день
        /// </summary>
        /// <param name="totalAmount">Общая сумма трат за день</param>
        private string GetSticker(decimal totalAmount)
        {
            if (totalAmount < 500)
                return "green";
            else if (totalAmount >= 500 && totalAmount <= 2000)
                return "yellow";
            else
                return "red";
        }
    }

    /// <summary>
    /// DTO для создания и обновления транзакции
    /// </summary>
    public class CreateTransactionDto
    {
        /// <summary>Дата транзакции</summary>
        public DateTime Date { get; set; }

        /// <summary>Сумма расхода (руб.)</summary>
        public decimal Amount { get; set; }

        /// <summary>Комментарий к трате</summary>
        public string Comment { get; set; }

        /// <summary>ID статьи расхода</summary>
        public int ExpenseItemId { get; set; }
    }
}