using EventHub.Application.Common.Errors;
using EventHub.Application.Contracts;
using EventHub.Application.Specifications.Bookings;
using EventHub.Domain.Entities;
using EventHub.Domain.Enums;
using MediatR;

namespace EventHub.Application.Features.Events.Commands.CancelEvent
{
    public sealed class CancelEventCommandHandler
        : IRequestHandler<CancelEventCommand, Result<Unit>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        private readonly IPublicEventsCacheVersionService _cacheVersionService;

        public CancelEventCommandHandler(
            IUnitOfWork unitOfWork,
            ICurrentUserService currentUserService,
            IPublicEventsCacheVersionService cacheVersionService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _cacheVersionService = cacheVersionService;
        }

        public async Task<Result<Unit>> Handle(
            CancelEventCommand request,
            CancellationToken cancellationToken)
        {
            var eventRepository =
                _unitOfWork.GetRepository<Event, Guid>();

            var bookingRepository =
                _unitOfWork.GetRepository<Booking, Guid>();

            var categoryRepository =
                _unitOfWork.GetRepository<TicketCategory, Guid>();

            var @event = await eventRepository.GetByIdAsync(
                request.EventId,
                cancellationToken);

            if (@event is null)
            {
                return Result<Unit>.Fail(
                    new Error(
                        "Event not found",
                        "Event.NotFound",
                        ErrorType.NotFound));
            }

            if (!_currentUserService.IsInRole("Admin") &&
                @event.OrganizerId != _currentUserService.UserId)
            {
                return Result<Unit>.Fail(
                    new Error(
                        "You are not authorized to cancel this event",
                        "Event.Unauthorized",
                        ErrorType.Unauthorized));
            }

            if (@event.Status == EventStatus.Cancelled)
            {
                return Result<Unit>.Fail(
                    new Error(
                        "Event is already cancelled",
                        "Event.AlreadyCancelled",
                        ErrorType.Conflict));
            }

            if (@event.Status != EventStatus.Published)
            {
                return Result<Unit>.Fail(
                    new Error(
                        "Only published events can be cancelled",
                        "Event.InvalidStatus",
                        ErrorType.Conflict));
            }

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var specification =
                    new GetBookingsByEventIdForCancellationSpecification(
                        @event.Id);

                var bookings = await bookingRepository.GetAllAsync(
                    specification,
                    cancellationToken);

                foreach (var booking in bookings)
                {
                    if (booking.Status != BookingStatus.Pending &&
                        booking.Status != BookingStatus.Confirmed)
                    {
                        continue;
                    }

                    if (booking.BookingItems.Count == 0)
                    {
                        throw new InvalidOperationException(
                            $"Booking {booking.Id} has no booking items.");
                    }

                    // Restore inventory reserved by this booking.
                    foreach (var item in booking.BookingItems)
                    {
                        if (item.Quantity <= 0)
                        {
                            throw new InvalidOperationException(
                                $"Booking item {item.Id} has an invalid quantity.");
                        }

                        var newEventQuantity = checked(
                            @event.AvailableQuantity + item.Quantity);

                        if (newEventQuantity > @event.Capacity)
                        {
                            throw new InvalidOperationException(
                                "Restoring inventory would exceed event capacity.");
                        }

                        if (@event.TicketMode == TicketMode.Categorized)
                        {
                            if (!item.TicketCategoryId.HasValue)
                            {
                                throw new InvalidOperationException(
                                    "A categorized booking item must have a ticket category.");
                            }

                            var category = await categoryRepository.GetByIdAsync(
                                item.TicketCategoryId.Value,
                                cancellationToken);

                            if (category is null ||
                                category.EventId != @event.Id)
                            {
                                throw new InvalidOperationException(
                                    "The ticket category does not belong to this event.");
                            }

                            var newCategoryQuantity = checked(
                                category.AvailableQuantity + item.Quantity);

                            if (newCategoryQuantity > category.Capacity)
                            {
                                throw new InvalidOperationException(
                                    "Restoring inventory would exceed ticket category capacity.");
                            }

                            category.AvailableQuantity = newCategoryQuantity;
                        }
                        else if (@event.TicketMode == TicketMode.GeneralAdmission)
                        {
                            if (item.TicketCategoryId.HasValue)
                            {
                                throw new InvalidOperationException(
                                    "General Admission booking items must not have a ticket category.");
                            }
                        }
                        else
                        {
                            throw new InvalidOperationException(
                                "The event has an unsupported ticket mode.");
                        }

                        @event.AvailableQuantity = newEventQuantity;
                    }

                    var hasSucceededPayment = booking.Payments.Any(
                        p => p.Status == PaymentStatus.Succeeded);

                    foreach (var payment in booking.Payments)
                    {
                        if (payment.Status == PaymentStatus.Succeeded)
                        {
                            payment.Status = PaymentStatus.RefundPending;
                            payment.UpdatedAt = DateTime.UtcNow;
                        }
                    }

                    if (booking.Status == BookingStatus.Confirmed ||
                        hasSucceededPayment)
                    {
                        booking.Status = BookingStatus.RefundPending;
                    }
                    else
                    {
                        booking.Status = BookingStatus.Cancelled;
                    }

                    foreach (var item in booking.BookingItems)
                    {
                        foreach (var ticket in item.Tickets)
                        {
                            if (ticket.Status == TicketStatus.Issued)
                            {
                                ticket.Status = TicketStatus.Cancelled;
                            }
                        }
                    }
                }

                @event.Status = EventStatus.Cancelled;

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(
                    CancellationToken.None);

                throw;
            }

            await _cacheVersionService.RefreshVersionAsync();

            return Result<Unit>.Ok(Unit.Value);
        }
    }
}
