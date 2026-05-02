namespace FinancialApp.Models
{
    /// <summary>
    /// Модель категории расходов
    /// </summary>
    public class Category
    {
        /// <summary>
        /// Уникальный идентификатор категории
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название категории
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Месячный бюджет на эту категорию (в рублях)
        /// </summary>
        public decimal MonthlyBudget { get; set; }

        /// <summary>
        /// Активна ли категория 
        /// </summary>
        public bool IsActive { get; set; }
    }
}
