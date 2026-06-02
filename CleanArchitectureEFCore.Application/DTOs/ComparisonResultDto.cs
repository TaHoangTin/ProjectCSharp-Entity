namespace CleanArchitectureEFCore.Application.DTOs
{
    public class ComparisonResultDto
    {
        public string Title { get; set; } = "So sánh IEnumerable và IQueryable trong Entity Framework Core";
        public decimal MinPriceFilterUsed { get; set; }
        public ExecutionDetails EnumerableResult { get; set; } = new();
        public ExecutionDetails QueryableResult { get; set; } = new();
        public string CoreDifferencesSummary { get; set; } = string.Empty;
    }

    public class ExecutionDetails
    {
        public string QueryType { get; set; } = string.Empty;
        public string Explanation { get; set; } = string.Empty;
        public int TotalItemsInDbBeforeQuery { get; set; }
        public int ItemsLoadedIntoMemory { get; set; }
        public int FinalResultCount { get; set; }
        public double ExecutionTimeMs { get; set; }
        public string GeneratedSql { get; set; } = string.Empty;
        public string WhereExecuted { get; set; } = string.Empty; // "In-Memory (Client-side)" vs "Database (Server-side)"
    }
}
