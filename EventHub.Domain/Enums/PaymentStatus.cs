

namespace EventHub.Domain.Enums
{
    public enum PaymentStatus
    {
        Pending = 1,
        Succeeded,
        Failed,
        Refunded,
        RefundPending
    }
}
