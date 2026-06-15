using System;

namespace Ticketing.Entities
{
    /// <summary>Payment record for a booking. Only the last 4 card digits are ever stored.</summary>
    public class Payment
    {
        public int PaymentId { get; set; }
        public int BookingId { get; set; }
        public string CardholderName { get; set; }
        public string CardLast4 { get; set; }
        public decimal Subtotal { get; set; }
        public decimal BookingFee { get; set; }
        public decimal Vat { get; set; }
        public decimal Total { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime PaidAt { get; set; }
    }
}
