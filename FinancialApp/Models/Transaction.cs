namespace FinancialApp.Models
{
    /// <summary>
    /// Модель транзакции (расхода)
    /// </summary>
    public class Transaction
    {
        /// <summary>
        /// Уникальный идентификатор транзакции
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Дата совершения расхода
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Сумма расхода (в рублях)
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Комментарий к трате
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// ID статьи расхода
        /// </summary>
        public int ExpenseItemId { get; set; }

        /// <summary>
        /// Статья расхода (навигационное свойство)
        /// </summary>
        public ExpenseItem ExpenseItem { get; set; }
    }
}
