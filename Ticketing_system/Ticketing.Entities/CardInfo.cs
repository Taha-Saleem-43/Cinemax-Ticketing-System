namespace Ticketing.Entities
{
    /// <summary>
    /// Transport object carrying raw card input from the Payment form to the BLL.
    /// Never persisted as-is — the BLL keeps only the last 4 digits.
    /// </summary>
    public class CardInfo
    {
        public string CardholderName { get; set; }
        public string CardNumber { get; set; }
        public string Expiry { get; set; }   // "MM/YY"
        public string Cvv { get; set; }
    }
}
