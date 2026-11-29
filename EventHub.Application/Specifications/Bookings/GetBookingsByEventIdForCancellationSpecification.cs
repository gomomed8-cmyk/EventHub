using EventHub.Domain.Entities;

namespace EventHub.Application.Specifications.Bookings
{
    public sealed class GetBookingsByEventIdForCancellationSpecification : Specification<Booking, Guid>
    {
        public GetBookingsByEventIdForCancellationSpecification(Guid eventId) : base(b => b.EventId == eventId)
        {
            AddInclude(b => b.Payments);
            AddInclude(b => b.BookingItems);
            AddIncludePath("BookingItems.Tickets");
        }
    }
}