namespace gadgetmart_backend.Server.Models
{
    public class OrderStatsDto
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenueNaira { get; set; }
        public int Orderslast7Days { get; set; }
        public decimal RevenueLast7Days { get; set; }
        public int OrdersLast30Days { get; set; }
        public decimal RevenueLast30Days    { get; set; }
        public int OrdersLast365Days { get; set; }
        public decimal RevenueLast365Days   { get; set; }
    }
}
