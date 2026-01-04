namespace ReservationSystem.DTOs
{
    public class ReservationStatsDto
    {
        public string ServiceObjectName { get; set; }
        public int PendingCount { get; set; }
        public int ConfirmedCount { get; set; }
        public int CancelledCount { get; set; }
        public int TotalCount { get; set; }
        public int TotalRevenue { get; set; }
    }
}
