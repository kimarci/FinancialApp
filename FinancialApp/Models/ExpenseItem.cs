namespace FinancialApp.Models
{

    /// <summary>
    /// Модель статьи расхода 
    /// </summary>
    public class ExpenseItem
    {
        /// <summary>
        /// Уникальный идентификатор статьи расхода
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название статьи расхода
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// ID категории
        /// </summary>
        public int CategoryId { get; set; }

        /// <summary>
        /// Категория
        /// </summary>
        public Category Category { get; set; }

        /// <summary>
        /// Активна ли статья
        /// </summary>
        public bool IsActive { get; set; }
    }
}
