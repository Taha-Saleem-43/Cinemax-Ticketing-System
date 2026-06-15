using System;

namespace Ticketing.BLL
{
    /// <summary>
    /// Raised by the BLL for validation / rule violations. The UI catches these and shows the
    /// message directly to the user (they are safe, user-facing messages).
    /// </summary>
    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message) { }
    }
}
