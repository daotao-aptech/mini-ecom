using System;

namespace mini_ecom.Shared
{
    /// <summary>
    /// Represents the daily revenue data for reporting.
    /// </summary>
    public class DailyRevenue
    {
        /// <summary>
        /// Gets or sets the date for which the revenue is reported.
        /// </summary>
        public DateTime Date { get; set; }
        /// <summary>
        /// Gets or sets the total revenue for the specified date.
        /// </summary>
        public decimal TotalRevenue { get; set; }
    }
}