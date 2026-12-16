namespace SAXS.Domain.Enums
{
    /// <summary>
    /// Состояние задачи
    /// </summary>
    public enum TaskState
    {
        /// <summary>
        /// Состояние - готово
        /// </summary>
        Ready = 1,

        /// <summary>
        /// Состояние - в ходе выполнения
        /// </summary>
        InProgress = 2,

        /// <summary>
        /// Состояние - отменено
        /// </summary>
        Canceled = 3,

        /// <summary>
        /// Состояние - ошибка
        /// </summary>
        Faild = 4,
    }
}
