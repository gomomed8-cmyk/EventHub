using AutoMapper;
using EventHub.Application.Common.Errors;
using EventHub.Application.Contracts;
using EventHub.Application.DTOs.Booking;
using EventHub.Application.Features.Bookings.Commands.CreateBooking;
using EventHub.Domain.Entities;
using EventHub.Domain.Enums;
using Moq;



namespace EventHub.UnitTests.Features.Bookings
{
    public class CreateBookingCommandHandlerTests
    {
        [Fact]
        public async Task Handle_WhenUserIdIsEmpty_ReturnsUnauthorized()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.Empty);

            var mockMapper = new Mock<IMapper>();

            var handler = new CreateBookingCommandHandler(
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object);

            var command = new CreateBookingCommand(
                new CreateBookingRequest(),
                "test-idempotency-key");

            var result =await handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);

            Assert.Contains(result.Errors, error => error.Code == "User.Unauthorized");

            mockUnitOfWork.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_WhenIdempotencyKeyIsEmpty_ReturnsValidation()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handler = new CreateBookingCommandHandler(
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object);

            var command = new CreateBookingCommand(
                new CreateBookingRequest(),
                string.Empty
                );

            var result =await handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);

            Assert.Contains(result.Errors, error => error.Code == "Booking.IdempotencyKeyRequired");

            mockUnitOfWork.VerifyNoOtherCalls();

        }

        [Fact]
        public async Task Handle_WhenIdempotencyKeyLengthMoreThan100_ReturnsValidationError()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();


            var handler = new CreateBookingCommandHandler(
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object);

            var command = new CreateBookingCommand(
                new CreateBookingRequest(),
                new string('a',101)
                );

            var result =await handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);

            Assert.Contains(result.Errors, error => error.Code == "Booking.IdempotencyKeyTooLong");

            mockUnitOfWork.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_WhenBookingItemsEmpty_ReturnsValidation()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();


            var handler = new CreateBookingCommandHandler(
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object);

            var command = new CreateBookingCommand(
                new CreateBookingRequest(),
                "test-idempotency-key"
                );

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);

            Assert.Contains(result.Errors, error => error.Code == "Booking.ItemsEmpty");

            mockUnitOfWork.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_WhenItemQuantityIsZero_ReturnsValidation()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();


            var handler = new CreateBookingCommandHandler(
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object);

            var request = new CreateBookingRequest();

            request.Items.Add(
                    new CreateBookingItemRequest
                    {
                        Quantity = 0,
                        TicketCategoryId = Guid.NewGuid()
                    });

            var command = new CreateBookingCommand
                (
                 request,
                "test-idempotency-key"
                );

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);

            Assert.Contains(result.Errors, error => error.Code == "Booking.InvalidItems");

            mockUnitOfWork.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_WhenItemQuantityIsNegative_ReturnsValidation()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();


            var handler = new CreateBookingCommandHandler(
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object);

            var request = new CreateBookingRequest();

            request.Items.Add(
                    new CreateBookingItemRequest
                    {
                        Quantity = -1,
                        TicketCategoryId = Guid.NewGuid()
                    });

            var command = new CreateBookingCommand
                (
                 request,
                "test-idempotency-key"
                );

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);

            Assert.Contains(result.Errors, error => error.Code == "Booking.InvalidItems");

            mockUnitOfWork.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_WhenItemTicketCategoryIdIsEmpty_ReturnsValidation()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();


            var handler = new CreateBookingCommandHandler(
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object);

            var request = new CreateBookingRequest();

            request.Items.Add(
                    new CreateBookingItemRequest
                    {
                        Quantity = 1,
                        TicketCategoryId = Guid.Empty
                    });

            var command = new CreateBookingCommand
                (
                 request,
                "test-idempotency-key"
                );

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);

            Assert.Contains(result.Errors, error => error.Code == "Booking.InvalidItems");

            mockUnitOfWork.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_WhenSameIdempotencyKeyUsedWithDifferentRequest_ReturnsConflict()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking,Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);
            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handler = new CreateBookingCommandHandler(
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object);

            var eventId = Guid.NewGuid();

            var ticketCategoryId = Guid.NewGuid();

            var existingBooking = new Booking
            {
                EventId = eventId,
                BookingItems = new List<BookingItem>
                {
                    new BookingItem
                    {
                        TicketCategoryId=ticketCategoryId,
                        Quantity=2
                    },
                   
                }
            };

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
                {
                      new CreateBookingItemRequest
                      {
                          TicketCategoryId=ticketCategoryId,
                          Quantity=3
                      }
                }
            };

            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingBooking);


            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);

            Assert.Contains(result.Errors, error => error.Code == "Booking.IdempotencyKeyConflict");

            mockBookingRepository.Verify(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()),
                    Times.Once);
                
        }

        [Fact]
        public async Task Handle_WhenSameIdempotencyKeyUsedWithSameRequest_ReturnsExistingBooking()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepositor = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepositor.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handler = new CreateBookingCommandHandler(
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object);

            var eventId = Guid.NewGuid();

            var ticketCategoryId = Guid.NewGuid();
           

            var existingBooking = new Booking
            {
                EventId=eventId,
                BookingItems=new List<BookingItem>
                {
                  new BookingItem
                  {
                      TicketCategoryId=ticketCategoryId,
                      Quantity=1

                  }
                }
            };

            var eventEntity = new Event
            {
                Id = eventId,
                TicketCategories = new List<TicketCategory>
                {
                    new TicketCategory
                    {
                        Id=ticketCategoryId,
                        AvailableQuantity=1
                    }
                }
                
            };

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
                {
                      new CreateBookingItemRequest
                      {
                          TicketCategoryId=ticketCategoryId,
                          Quantity=1
                      }
                }
            };

            mockBookingRepositor
            .Setup(x => x.GetByIdAsync(
                It.IsAny<ISpecification<Booking, Guid>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingBooking);

            mockEventRepository
            .Setup(x => x.GetByIdAsync(
                It.IsAny<ISpecification<Event, Guid>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(eventEntity);

            var expectedResponse = new CreateBookingResponse();

            mockMapper
                .Setup(x => x.Map<CreateBookingResponse>(existingBooking))
                .Returns(expectedResponse);

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Value);
            Assert.Same(expectedResponse, result.Value);

            mockBookingRepositor.Verify(x => x.GetByIdAsync(
                     It.IsAny<ISpecification<Booking, Guid>>(),
                     It.IsAny<CancellationToken>()),
                     Times.Once);

            mockEventRepository.Verify(x => x.GetByIdAsync(
                     It.IsAny<ISpecification<Event, Guid>>(),
                     It.IsAny<CancellationToken>()),
                     Times.Once);
        }

        [Fact]
        public async Task Handle_WhenSameIdempotencyKeyUsedWithSameItemsInDifferentOrder_ReturnsExistingBooking()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
              .Setup(x => x.GetRepository<Event, Guid>())
              .Returns(mockEventRepository.Object);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handler = new CreateBookingCommandHandler(
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object);

            var eventId = Guid.NewGuid();

            var categoryAId =Guid.NewGuid();

            var categoryBId = Guid.NewGuid();

            var existingBooking = new Booking
            {
                EventId = eventId,
                BookingItems = new List<BookingItem>
                {
                   new  BookingItem
                    {
                       TicketCategoryId=categoryAId,
                       Quantity=2
                    },
                   new BookingItem
                   {
                       TicketCategoryId=categoryBId,
                       Quantity=3
                   }
                }
            };

            var eventEntity = new Event
            {
                Id = eventId,
                TicketCategories = new List<TicketCategory>
                {
                    new TicketCategory
                    {
                        Id=categoryAId,
                        AvailableQuantity=10
                    },
                    new TicketCategory
                    {
                        Id=categoryBId,
                        AvailableQuantity=10
                    }
                }

            };
            var newRequest = new CreateBookingRequest
            {
                EventId=eventId,
                Items = new List<CreateBookingItemRequest>
                {
                    new CreateBookingItemRequest
                    {
                        TicketCategoryId=categoryBId,
                        Quantity=3
                    },
                    new CreateBookingItemRequest
                    {
                        TicketCategoryId=categoryAId,
                        Quantity=2
                    }
                }
            };
            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingBooking);

            mockEventRepository
           .Setup(x => x.GetByIdAsync(
               It.IsAny<ISpecification<Event, Guid>>(),
               It.IsAny<CancellationToken>()))
           .ReturnsAsync(eventEntity);

            var expectedResponse = new CreateBookingResponse();

            mockMapper
                .Setup(x => x.Map<CreateBookingResponse>(existingBooking))
                .Returns(expectedResponse);

            var command = new CreateBookingCommand
                (newRequest,"test-idempotency-key");

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Value);
            Assert.Same(expectedResponse, result.Value);

            mockBookingRepository.Verify(x => x.GetByIdAsync(
                     It.IsAny<ISpecification<Booking, Guid>>(),
                     It.IsAny<CancellationToken>()),
                     Times.Once);

            mockEventRepository.Verify(x => x.GetByIdAsync(
                     It.IsAny<ISpecification<Event, Guid>>(),
                     It.IsAny<CancellationToken>()),
                     Times.Once);
        }

        [Fact]
        public async Task Handle_WhenEventDoesNotExist_ReturnsNotFound()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockEventRepository = new Mock<IGenericRepository<Event,Guid>>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);


            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handler = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );
            var eventId = Guid.NewGuid();

            var categoryAId = Guid.NewGuid();

            var categoryBId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
                {
                    new CreateBookingItemRequest
                    {
                        TicketCategoryId=categoryBId,
                        Quantity=3
                    },
                    new CreateBookingItemRequest
                    {
                        TicketCategoryId=categoryAId,
                        Quantity=2
                    }
                }
            };
            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking?)null);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Event?)null);

            var command = new CreateBookingCommand
                (
               newRequest,
                "test-idempotency-key"
                );
            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);

            Assert.Contains(result.Errors, error => error.Code == "Event.NotFound");

            mockBookingRepository.Verify(x => x.GetByIdAsync(
                     It.IsAny<ISpecification<Booking, Guid>>(),
                     It.IsAny<CancellationToken>()),
                     Times.Once);

            mockEventRepository.Verify(x => x.GetByIdAsync(
                     It.IsAny<ISpecification<Event, Guid>>(),
                     It.IsAny<CancellationToken>()),
                     Times.Once);
        }

        [Fact]
        public async Task Handle_WhenEventIsNotPublished_ReturnsConflict()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();

            var categoryAId = Guid.NewGuid();

            var categoryBId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
                {
                    new CreateBookingItemRequest
                    {
                        TicketCategoryId=categoryBId,
                        Quantity=3
                    },
                    new CreateBookingItemRequest
                    {
                        TicketCategoryId=categoryAId,
                        Quantity=2
                    }
                }
            };
            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Draft
            };

            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking?)null);

            mockEventRepository
                .Setup(x => x.GetByIdAsync
                (It.IsAny<ISpecification<Event, Guid>>(),
                It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key");

            var result = await handle.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);

            Assert.Contains(result.Errors, error => error.Code == "Event.NotPublished"
            && error.ErrorType==ErrorType.Conflict);

            mockBookingRepository
                .Verify(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()),
                   Times.Once);

            mockEventRepository
           .Verify(x => x.GetByIdAsync(
               It.IsAny<ISpecification<Event, Guid>>(),
               It.IsAny<CancellationToken>()),
              Times.Once);

            mockBookingRepository.VerifyNoOtherCalls();
            mockEventRepository.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_WhenEventStartDateIsThePast_ReturnsConflict()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();

            var categoryAId = Guid.NewGuid();

            var categoryBId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
                {
                    new CreateBookingItemRequest
                    {
                        TicketCategoryId=categoryBId,
                        Quantity=3
                    },
                    new CreateBookingItemRequest
                    {
                        TicketCategoryId=categoryAId,
                        Quantity=2
                    }
                }
            };

            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Published,
                StartDate = DateTime.UtcNow.AddDays(-1),
                EndDate = DateTime.UtcNow.AddDays(1)
            };

            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking?) null);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handle.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Contains(result.Errors, error => error.Code == "Event.BookingClosed"
            &&error.ErrorType==ErrorType.Conflict);

            mockBookingRepository.Verify(
                x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>())
                , Times.Once);

            mockEventRepository.Verify(
               x => x.GetByIdAsync(
                   It.IsAny<ISpecification<Event, Guid>>(),
                   It.IsAny<CancellationToken>())
               , Times.Once);

            mockBookingRepository.VerifyNoOtherCalls();
            mockEventRepository.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_WhenEventEndDateIsInThePast_ReturnsConflict()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();

            var categoryAId = Guid.NewGuid();

            var categoryBId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
                {
                    new CreateBookingItemRequest
                    {
                        TicketCategoryId=categoryBId,
                        Quantity=3
                    },
                    new CreateBookingItemRequest
                    {
                        TicketCategoryId=categoryAId,
                        Quantity=2
                    }
                }
            };

            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Published,
                StartDate = DateTime.UtcNow.AddDays(-3),
                EndDate = DateTime.UtcNow.AddDays(-2)
            };

            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking?)null);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handle.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Contains(result.Errors, error => error.Code == "Event.BookingClosed"
            && error.ErrorType == ErrorType.Conflict);

            mockBookingRepository.Verify(
                x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>())
                , Times.Once);

            mockEventRepository.Verify(
               x => x.GetByIdAsync(
                   It.IsAny<ISpecification<Event, Guid>>(),
                   It.IsAny<CancellationToken>())
               , Times.Once);

            mockBookingRepository.VerifyNoOtherCalls();
            mockEventRepository.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_WhenCategorizedTicketHasNoCategory_ReturnsValidation()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
    {
        new CreateBookingItemRequest
        {
            TicketCategoryId=null,
            Quantity=2
        }
    }
            };

            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Published,
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(2),
                TicketMode=TicketMode.Categorized
            };

            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking?)null);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handle.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);

            Assert.Contains(result.Errors, error => error.Code == "Booking.CategoryRequired"
            && error.ErrorType == ErrorType.Validation);

            mockBookingRepository.Verify(
                x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>())
                , Times.Once);

            mockEventRepository.Verify(
               x => x.GetByIdAsync(
                   It.IsAny<ISpecification<Event, Guid>>(),
                   It.IsAny<CancellationToken>())
               , Times.Once);

            mockBookingRepository.VerifyNoOtherCalls();
            mockEventRepository.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_WhenRequestContainsDuplicateTicketCategories_ReturnsValidation()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();
            var ticketCategoryId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
                {
        new CreateBookingItemRequest
        {
            TicketCategoryId=ticketCategoryId,
            Quantity=2
        },
        new CreateBookingItemRequest
        {
            TicketCategoryId=ticketCategoryId,
            Quantity=3
        }
                }
            };

            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Published,
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(2),
                TicketMode = TicketMode.Categorized
            };

            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking?)null);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handle.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);

            Assert.Contains(result.Errors, error => error.Code == "Booking.DuplicateCategory"
            && error.ErrorType == ErrorType.Validation);

            mockBookingRepository.Verify(
                x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>())
                , Times.Once);

            mockEventRepository.Verify(
               x => x.GetByIdAsync(
                   It.IsAny<ISpecification<Event, Guid>>(),
                   It.IsAny<CancellationToken>())
               , Times.Once);

            mockBookingRepository.VerifyNoOtherCalls();
            mockEventRepository.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_WhenTicketCategoryDoesNotBelongToEvent_ReturnsValidation()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();
            var ticketCategoryId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
                {
        new CreateBookingItemRequest
        {
            TicketCategoryId=ticketCategoryId,
            Quantity=2
        }
                }
            };

            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Published,
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(2),
                TicketMode = TicketMode.Categorized,
                TicketCategories = new List<TicketCategory>()
            };

            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking?)null);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handle.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);

            Assert.Contains(result.Errors, error => error.Code == "Booking.InvalidCategory"
            && error.ErrorType == ErrorType.Validation);

            mockBookingRepository.Verify(
                x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>())
                , Times.Once);

            mockEventRepository.Verify(
               x => x.GetByIdAsync(
                   It.IsAny<ISpecification<Event, Guid>>(),
                   It.IsAny<CancellationToken>())
               , Times.Once);

            mockBookingRepository.VerifyNoOtherCalls();
            mockEventRepository.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_WhenTicketCategoryQuantityExceedsAvailableQuantity_ReturnsConflict()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();
            var ticketCategoryId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
                {
        new CreateBookingItemRequest
        {
            TicketCategoryId=ticketCategoryId,
            Quantity=7
        }
                }
            };

            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Published,
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(2),
                TicketMode = TicketMode.Categorized,
                TicketCategories = new List<TicketCategory>()
                {
                    new TicketCategory
                    {
                        Id=ticketCategoryId,
                        AvailableQuantity=5
                    }
                }
            };

            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking?)null);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handle.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);

            Assert.Contains(result.Errors, error => error.Code == "Booking.InsufficientQuantity"
            && error.ErrorType == ErrorType.Conflict);

            mockBookingRepository.Verify(
                x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>())
                , Times.Once);

            mockEventRepository.Verify(
               x => x.GetByIdAsync(
                   It.IsAny<ISpecification<Event, Guid>>(),
                   It.IsAny<CancellationToken>())
               , Times.Once);

            mockBookingRepository.VerifyNoOtherCalls();
            mockEventRepository.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_WhenTicketCategoryIsValid_CreatesBookingSuccessfully()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();
            var ticketCategoryId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
                {
        new CreateBookingItemRequest
        {
            TicketCategoryId=ticketCategoryId,
            Quantity=2,
        }
                }
            };

            var category = new TicketCategory
            {
                Id = ticketCategoryId,
                AvailableQuantity = 5,
                Price = 50
            };

            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Published,
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(2),
                TicketMode = TicketMode.Categorized,
                TicketCategories = new List<TicketCategory>()
                {
                    category
                }
            };

            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking?)null);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);

            var expectedBookingItem = new BookingItem();

            mockMapper
                .Setup(x => x.Map<BookingItem>(
                    It.IsAny<CreateBookingItemRequest>()))
                .Returns(expectedBookingItem);

            mockMapper
                .Setup(x => x.Map<CreateBookingResponse>(
                    It.IsAny<Booking>()))
                .Returns(new CreateBookingResponse());

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handle.Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccess);

            Assert.Equal(ticketCategoryId, expectedBookingItem.TicketCategoryId);
            
            Assert.Same(category, expectedBookingItem.TicketCategory);

            Assert.Equal(2,expectedBookingItem.Quantity);
            Assert.Equal(50,expectedBookingItem.UnitPrice);
            Assert.Equal(100,expectedBookingItem.TotalPrice);

            mockBookingRepository.Verify(
                x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>())
                , Times.Once);

            mockEventRepository.Verify(
               x => x.GetByIdAsync(
                   It.IsAny<ISpecification<Event, Guid>>(),
                   It.IsAny<CancellationToken>())
               , Times.Once);

            mockMapper.Verify(
                x => x.Map<BookingItem>(
                    It.IsAny<CreateBookingItemRequest>()),
                Times.Once);

            
        }

        [Fact]
        public async Task Handle_WhenGeneralAdmissionHasInvalidItems_ReturnsValidation()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();
            var ticketCategoryId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
                {
                   new CreateBookingItemRequest
                   {
                         TicketCategoryId=ticketCategoryId,
                          Quantity=7
                   }
                }
            };

            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Published,
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(2),
                TicketMode = TicketMode.GeneralAdmission,
                TicketCategories = new List<TicketCategory>()
                {
                    new TicketCategory
                    {
                        Id=ticketCategoryId,
                        AvailableQuantity=5
                    }
                }
            };

            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking?)null);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handle.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);

            Assert.Contains(result.Errors, error => error.Code == "Booking.InvalidGeneralAdmissionItems"
            && error.ErrorType == ErrorType.Validation);

            mockBookingRepository.Verify(
                x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>())
                , Times.Once);

            mockEventRepository.Verify(
               x => x.GetByIdAsync(
                   It.IsAny<ISpecification<Event, Guid>>(),
                   It.IsAny<CancellationToken>())
               , Times.Once);

            mockBookingRepository.VerifyNoOtherCalls();
            mockEventRepository.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_WhenGeneralAdmissionHasMultipleItems_ReturnsValidation()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
                {
                   new CreateBookingItemRequest
                   {
                         TicketCategoryId=null,
                          Quantity=7
                   },
                   new CreateBookingItemRequest
                   {
                       TicketCategoryId=null,
                       Quantity=3
                   }
                }
            };

            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Published,
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(2),
                TicketMode = TicketMode.GeneralAdmission,
                
            };

            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking?)null);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handle.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);

            Assert.Contains(result.Errors, error => error.Code == "Booking.InvalidGeneralAdmissionItems"
            && error.ErrorType == ErrorType.Validation);

            mockBookingRepository.Verify(
                x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>())
                , Times.Once);

            mockEventRepository.Verify(
               x => x.GetByIdAsync(
                   It.IsAny<ISpecification<Event, Guid>>(),
                   It.IsAny<CancellationToken>())
               , Times.Once);

            mockBookingRepository.VerifyNoOtherCalls();
            mockEventRepository.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_WhenGeneralAdmissionQuantityExceedsAvailableQuantity_ReturnsConflict()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
                {
                   new CreateBookingItemRequest
                   {
                         TicketCategoryId=null,
                          Quantity=7
                   }
                }
            };

            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Published,
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(2),
                TicketMode = TicketMode.GeneralAdmission,
                AvailableQuantity=5
            };

            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking?)null);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handle.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);

            Assert.Contains(result.Errors, error => error.Code == "Booking.InsufficientQuantity"
            && error.ErrorType == ErrorType.Conflict);

            mockBookingRepository.Verify(
                x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>())
                , Times.Once);

            mockEventRepository.Verify(
               x => x.GetByIdAsync(
                   It.IsAny<ISpecification<Event, Guid>>(),
                   It.IsAny<CancellationToken>())
               , Times.Once);

            mockBookingRepository.VerifyNoOtherCalls();
            mockEventRepository.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_WhenGeneralAdmissionQuantityIsAvailable_CreatesBookingSuccessfully()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
                {
                   new CreateBookingItemRequest
                   {
                         TicketCategoryId=null,
                          Quantity=2
                   }
                }
            };

            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Published,
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(2),
                TicketMode = TicketMode.GeneralAdmission,
                AvailableQuantity = 5,
                Price=100
            };

            var expectedBookingItem = new BookingItem();

            mockMapper
               .Setup(x => x.Map<BookingItem>(
                   It.IsAny<CreateBookingItemRequest>()))
               .Returns(expectedBookingItem);

            mockMapper
                .Setup(x => x.Map<CreateBookingResponse>(
                    It.IsAny<Booking>()))
                .Returns(new CreateBookingResponse());

            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking?)null);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handle.Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccess);

            Assert.Null(expectedBookingItem.TicketCategory);
            Assert.Null(expectedBookingItem.TicketCategoryId);

            Assert.Equal(2, expectedBookingItem.Quantity);
            Assert.Equal(100, expectedBookingItem.UnitPrice);
            Assert.Equal(200, expectedBookingItem.TotalPrice);

            mockBookingRepository.Verify(
                x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>())
                , Times.Once);

            mockEventRepository.Verify(
               x => x.GetByIdAsync(
                   It.IsAny<ISpecification<Event, Guid>>(),
                   It.IsAny<CancellationToken>())
               , Times.Once);

            mockMapper.Verify(
               x => x.Map<BookingItem>(
                   It.IsAny<CreateBookingItemRequest>()),
               Times.Once);
        }

        [Fact]
        public async Task Handle_WhenTicketModeIsUnsupported_ReturnsConflict()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
                {
                   new CreateBookingItemRequest
                   {
                         TicketCategoryId=null,
                          Quantity=7
                   }
                }
            };

            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Published,
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(2),
                TicketMode =(TicketMode)99,
                AvailableQuantity = 5
            };

            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking?)null);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handle.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);

            Assert.Contains(result.Errors, error => error.Code == "Booking.UnsupportedTicketMode"
            && error.ErrorType == ErrorType.Conflict);

            mockBookingRepository.Verify(
                x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>())
                , Times.Once);

            mockEventRepository.Verify(
               x => x.GetByIdAsync(
                   It.IsAny<ISpecification<Event, Guid>>(),
                   It.IsAny<CancellationToken>())
               , Times.Once);

            mockBookingRepository.VerifyNoOtherCalls();
            mockEventRepository.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Handle_WhenBookingDataIsValid_CreatesBookingSuccessfully()
        {
         
                var mockUnitOfWork = new Mock<IUnitOfWork>();

                var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

                var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

                mockUnitOfWork
                    .Setup(x => x.GetRepository<Booking, Guid>())
                    .Returns(mockBookingRepository.Object);

                mockUnitOfWork
                    .Setup(x => x.GetRepository<Event, Guid>())
                    .Returns(mockEventRepository.Object);

                var userId = Guid.NewGuid();

                var mockCurrentUser = new Mock<ICurrentUserService>();

                mockCurrentUser
                    .Setup(x => x.UserId)
                    .Returns(userId);

                var mockMapper = new Mock<IMapper>();

                var handle = new CreateBookingCommandHandler
                (
                    mockUnitOfWork.Object,
                    mockCurrentUser.Object,
                    mockMapper.Object
                );

                var eventId = Guid.NewGuid();

                var newRequest = new CreateBookingRequest
                {
                    EventId = eventId,
                    Items = new List<CreateBookingItemRequest>
                   {
                    new CreateBookingItemRequest
                    {
                        TicketCategoryId = null,
                        Quantity = 2
                    }
                   }
                };

                var eventEntity = new Event
                {
                    Id = eventId,
                    Status = EventStatus.Published,
                    StartDate = DateTime.UtcNow.AddDays(1),
                    EndDate = DateTime.UtcNow.AddDays(2),
                    TicketMode = TicketMode.GeneralAdmission,
                    AvailableQuantity = 5,
                    Price = 100
                };

                var expectedBookingItem = new BookingItem();

                mockMapper
                    .Setup(x => x.Map<BookingItem>(
                        It.IsAny<CreateBookingItemRequest>()))
                    .Returns(expectedBookingItem);

                Booking? capturedBooking = null;

                mockMapper
                    .Setup(x => x.Map<CreateBookingResponse>(
                        It.IsAny<Booking>()))
                    .Callback<object>(booking => capturedBooking = (Booking)booking)
                    .Returns(new CreateBookingResponse());

                mockBookingRepository
                    .Setup(x => x.GetByIdAsync(
                        It.IsAny<ISpecification<Booking, Guid>>(),
                        It.IsAny<CancellationToken>()))
                    .ReturnsAsync((Booking?)null);

                mockEventRepository
                    .Setup(x => x.GetByIdAsync(
                        It.IsAny<ISpecification<Event, Guid>>(),
                        It.IsAny<CancellationToken>()))
                    .ReturnsAsync(eventEntity);

                var command = new CreateBookingCommand
                (
                    newRequest,
                    "test-idempotency-key"
                );

                var result = await handle.Handle(command, CancellationToken.None);

                Assert.True(result.IsSuccess);

                Assert.NotNull(capturedBooking);

                Assert.Equal(userId, capturedBooking.UserId);
                Assert.Equal(eventId, capturedBooking.EventId);
                Assert.Same(eventEntity, capturedBooking.Event);
                Assert.Equal(BookingStatus.Pending, capturedBooking.Status);
                Assert.Equal(200, capturedBooking.TotalAmount);
                Assert.Equal("test-idempotency-key", capturedBooking.IdempotencyKey);

                Assert.Single(capturedBooking.BookingItems);
                Assert.Same(expectedBookingItem, capturedBooking.BookingItems.First());

                Assert.Null(expectedBookingItem.TicketCategory);
                Assert.Null(expectedBookingItem.TicketCategoryId);
                Assert.Equal(2, expectedBookingItem.Quantity);
                Assert.Equal(100, expectedBookingItem.UnitPrice);
                Assert.Equal(200, expectedBookingItem.TotalPrice);

                mockMapper.Verify(
                    x => x.Map<BookingItem>(
                        It.IsAny<CreateBookingItemRequest>()),
                    Times.Once);

                mockMapper.Verify(
                    x => x.Map<CreateBookingResponse>(
                        It.IsAny<Booking>()),
                    Times.Once);
            
        }

        [Fact]
        public async Task Handle_WhenCategorizedBookingSucceeds_DecreasesCategoryAvailableQuantity()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();
            var ticketCategoryId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
                {
        new CreateBookingItemRequest
        {
            TicketCategoryId=ticketCategoryId,
            Quantity=2,
        }
                }
            };

            var category = new TicketCategory
            {
                Id = ticketCategoryId,
                AvailableQuantity = 5,
                Price = 50
            };

            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Published,
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(2),
                TicketMode = TicketMode.Categorized,
                TicketCategories = new List<TicketCategory>()
                {
                    category
                }
            };

            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking?)null);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);

            var expectedBookingItem = new BookingItem();

            mockMapper
                .Setup(x => x.Map<BookingItem>(
                    It.IsAny<CreateBookingItemRequest>()))
                .Returns(expectedBookingItem);

            mockMapper
                .Setup(x => x.Map<CreateBookingResponse>(
                    It.IsAny<Booking>()))
                .Returns(new CreateBookingResponse());

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handle.Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccess);

            Assert.Equal(3, category.AvailableQuantity);

            Assert.Equal(3, eventEntity.AvailableQuantity);

            Assert.Equal(ticketCategoryId, expectedBookingItem.TicketCategoryId);

            Assert.Same(category, expectedBookingItem.TicketCategory);

            Assert.Equal(2, expectedBookingItem.Quantity);

            Assert.Equal(50, expectedBookingItem.UnitPrice);

            Assert.Equal(100, expectedBookingItem.TotalPrice);

            mockBookingRepository.Verify(
                x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>())
                , Times.Once);

            mockEventRepository.Verify(
               x => x.GetByIdAsync(
                   It.IsAny<ISpecification<Event, Guid>>(),
                   It.IsAny<CancellationToken>())
               , Times.Once);

            mockMapper.Verify(
                x => x.Map<BookingItem>(
                    It.IsAny<CreateBookingItemRequest>()),
                Times.Once);
        }

        [Fact]
        public async Task Handle_WhenMultipleTicketCategoriesAreValid_DecreasesAvailableQuantities()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();

            var categoryAId = Guid.NewGuid();
            var categoryBId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
                {
                   new CreateBookingItemRequest
                   {
                          TicketCategoryId=categoryAId,
                          Quantity=3,
                   },
                   new CreateBookingItemRequest
                   {
                       TicketCategoryId=categoryBId,
                       Quantity=5
                   }
                }
            };

            var categoryA = new TicketCategory
            {
                Id = categoryAId,
                AvailableQuantity = 10,
                Price = 250
            };

            var categoryB = new TicketCategory
            {
                Id = categoryBId,
                AvailableQuantity = 20,
                Price = 500
            };

            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Published,
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(2),
                TicketMode = TicketMode.Categorized,
                TicketCategories = new List<TicketCategory>()
                {
                    categoryA,
                    categoryB
                }
            };

            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking?)null);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);


            mockMapper
                .Setup(x => x.Map<BookingItem>(
                    It.IsAny<CreateBookingItemRequest>()))
                .Returns((CreateBookingItemRequest request)=> new BookingItem
                {
                    TicketCategoryId=request.TicketCategoryId,
                    Quantity=request.Quantity
                });

            mockMapper
                .Setup(x => x.Map<CreateBookingResponse>(
                    It.IsAny<Booking>()))
                .Returns(new CreateBookingResponse());

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handle.Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccess);

            Assert.Equal(7, categoryA.AvailableQuantity);

            Assert.Equal(15, categoryB.AvailableQuantity);

            Assert.Equal(22, eventEntity.AvailableQuantity);           

            mockBookingRepository.Verify(
                x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>())
                , Times.Once);

            mockEventRepository.Verify(
               x => x.GetByIdAsync(
                   It.IsAny<ISpecification<Event, Guid>>(),
                   It.IsAny<CancellationToken>())
               , Times.Once);

            mockMapper.Verify(
                x => x.Map<BookingItem>(
                    It.IsAny<CreateBookingItemRequest>()),
                Times.Exactly(2));
        }

        [Fact]
        public async Task Handle_WhenGeneralAdmissionBookingSucceeds_DecreasesAvailableQuantity()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
                {
                   new CreateBookingItemRequest
                   {
                          Quantity=3,
                   }
                 
                }
            };

            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Published,
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(2),
                TicketMode = TicketMode.GeneralAdmission,
                AvailableQuantity=10,
                Price=250
            };

            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking?)null);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);


            mockMapper
                .Setup(x => x.Map<BookingItem>(
                    It.IsAny<CreateBookingItemRequest>()))
                .Returns((CreateBookingItemRequest request) => new BookingItem
                {
                    TicketCategoryId = request.TicketCategoryId,
                    Quantity = request.Quantity
                });

            mockMapper
                .Setup(x => x.Map<CreateBookingResponse>(
                    It.IsAny<Booking>()))
                .Returns(new CreateBookingResponse());

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handle.Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccess);

            Assert.Equal(7, eventEntity.AvailableQuantity);

            mockBookingRepository.Verify(
                x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>())
                , Times.Once);

            mockEventRepository.Verify(
               x => x.GetByIdAsync(
                   It.IsAny<ISpecification<Event, Guid>>(),
                   It.IsAny<CancellationToken>())
               , Times.Once);

            mockMapper.Verify(
                x => x.Map<BookingItem>(
                    It.IsAny<CreateBookingItemRequest>()),
                Times.Once);
        }

        [Fact]
        public async Task Handle_WhenBookingIsValid_AddsBookingToRepository()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            mockUnitOfWork
                .Setup(x => x.BeginTransactionAsync(
                    It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            mockUnitOfWork
                .Setup(x => x.SaveChangesAsync(
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            mockUnitOfWork
               .Setup(x => x.CommitTransactionAsync(
                   It.IsAny<CancellationToken>()))
               .Returns(Task.CompletedTask);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
                {
                   new CreateBookingItemRequest
                   {
                          Quantity=3,
                   }

                }
            };

            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Published,
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(2),
                TicketMode = TicketMode.GeneralAdmission,
                AvailableQuantity = 10,
                Price = 250
            };

            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking?)null);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);


            Booking? capturedBooking = null;

            mockBookingRepository
                .Setup(x => x.Add(It.IsAny<Booking>()))
                .Callback<Booking>(booking => capturedBooking = booking);

            mockMapper
               .Setup(x => x.Map<BookingItem>(
                   It.IsAny<CreateBookingItemRequest>()))
               .Returns((CreateBookingItemRequest request) => new BookingItem
               {
                   TicketCategoryId = request.TicketCategoryId,
                   Quantity = request.Quantity
               });

            mockMapper
                .Setup(x => x.Map<CreateBookingResponse>(
                    It.IsAny<Booking>()))
                .Returns(new CreateBookingResponse());

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handle.Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccess);

            Assert.NotNull(capturedBooking);

            mockUnitOfWork
                .Verify(
                x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);

            mockUnitOfWork
                .Verify(
                x => x.CommitTransactionAsync(It.IsAny<CancellationToken>()),
                Times.Once);

            mockBookingRepository.Verify(
                x => x.Add(It.IsAny<Booking>())
                ,Times.Once);

            mockEventRepository.Verify(
               x => x.GetByIdAsync(
                   It.IsAny<ISpecification<Event, Guid>>(),
                   It.IsAny<CancellationToken>())
               , Times.Once);

            mockMapper.Verify(
                x => x.Map<BookingItem>(
                    It.IsAny<CreateBookingItemRequest>()),
                Times.Once);
        }

        [Fact]
        public async Task Handle_WhenSaveChangesFails_RollsBackTransaction()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            mockUnitOfWork
                .Setup(x => x.BeginTransactionAsync(
                    It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            mockUnitOfWork
                .Setup(x => x.SaveChangesAsync(
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database error"));

            mockUnitOfWork
               .Setup(x => x.RollbackTransactionAsync(
                   It.IsAny<CancellationToken>()))
               .Returns(Task.CompletedTask);

            mockUnitOfWork
               .Setup(x => x.CommitTransactionAsync(
                   It.IsAny<CancellationToken>()))
               .Returns(Task.CompletedTask);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,
                Items = new List<CreateBookingItemRequest>
                {
                   new CreateBookingItemRequest
                   {
                          Quantity=3,
                   }

                }
            };

            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Published,
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(2),
                TicketMode = TicketMode.GeneralAdmission,
                AvailableQuantity = 10,
                Price = 250
            };

            mockBookingRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync((Booking?)null);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);


            Booking? capturedBooking = null;

            mockBookingRepository
                .Setup(x => x.Add(It.IsAny<Booking>()))
                .Callback<Booking>(booking => capturedBooking = booking);

            mockMapper
               .Setup(x => x.Map<BookingItem>(
                   It.IsAny<CreateBookingItemRequest>()))
               .Returns((CreateBookingItemRequest request) => new BookingItem
               {
                   TicketCategoryId = request.TicketCategoryId,
                   Quantity = request.Quantity
               });

            mockMapper
                .Setup(x => x.Map<CreateBookingResponse>(
                    It.IsAny<Booking>()))
                .Returns(new CreateBookingResponse());

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var exception = await Assert.ThrowsAsync<Exception>(
              () => handle.Handle(command, CancellationToken.None));

            Assert.Equal("Database error", exception.Message);

            mockUnitOfWork
                .Verify(
                x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);

            mockUnitOfWork
                .Verify(
                x => x.RollbackTransactionAsync(CancellationToken.None),
                Times.Once);

            mockUnitOfWork
                .Verify(
                x => x.CommitTransactionAsync(It.IsAny<CancellationToken>()),
                Times.Never);

            mockBookingRepository.Verify(
                x => x.Add(It.IsAny<Booking>())
                , Times.Once);

            mockEventRepository.Verify(
               x => x.GetByIdAsync(
                   It.IsAny<ISpecification<Event, Guid>>(),
                   It.IsAny<CancellationToken>())
               , Times.Once);

            mockMapper.Verify(
                x => x.Map<BookingItem>(
                    It.IsAny<CreateBookingItemRequest>()),
                Times.Once);
        }

        [Fact]
        public async Task Handle_WhenConcurrentBookingExists_ReturnsExistingBooking()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            mockUnitOfWork
                .Setup(x => x.BeginTransactionAsync(
                    It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            mockUnitOfWork
                .Setup(x => x.SaveChangesAsync(
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database error"));

            mockUnitOfWork
               .Setup(x => x.RollbackTransactionAsync(
                   It.IsAny<CancellationToken>()))
               .Returns(Task.CompletedTask);

            mockUnitOfWork
               .Setup(x => x.CommitTransactionAsync(
                   It.IsAny<CancellationToken>()))
               .Returns(Task.CompletedTask);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();

            var ticketCategoryId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,

                Items = new List<CreateBookingItemRequest>
                {
                   new CreateBookingItemRequest
                   {
                       TicketCategoryId=ticketCategoryId,
                          Quantity=3
                   }
                }
            };

            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Published,
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(2),
                TicketMode = TicketMode.Categorized,
                TicketCategories = new List<TicketCategory>
                {
                    new TicketCategory
                    {
                        Id=ticketCategoryId,
                        AvailableQuantity=10
                    }
                }
            };

            var existingBooking = new Booking
            {
                Id = Guid.NewGuid(),
                EventId=eventId,
                IdempotencyKey = "test-idempotency-key",
                BookingItems=new List<BookingItem>
                { 
                    new BookingItem
                    {
                        TicketCategoryId=ticketCategoryId,
                        Quantity=3
                    }
                }
            };

            mockBookingRepository
                  .SetupSequence(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                  .ReturnsAsync((Booking?)null)
                  .ReturnsAsync(existingBooking);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);

            mockMapper
               .Setup(x => x.Map<BookingItem>(
                   It.IsAny<CreateBookingItemRequest>()))
               .Returns((CreateBookingItemRequest request) => new BookingItem
               {
                   TicketCategoryId = request.TicketCategoryId,
                   Quantity = request.Quantity
               });

            mockMapper
                .Setup(x => x.Map<CreateBookingResponse>(
                    It.IsAny<Booking>()))
                .Returns(new CreateBookingResponse());

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handle.Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccess);

            Assert.NotNull(result.Value);

            mockUnitOfWork
                .Verify(
                x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);

            mockUnitOfWork
                .Verify(
                x => x.RollbackTransactionAsync(CancellationToken.None),
                Times.Once);

            mockUnitOfWork
                .Verify(
                x => x.CommitTransactionAsync(It.IsAny<CancellationToken>()),
                Times.Never);

            mockBookingRepository.Verify(
                x => x.Add(It.IsAny<Booking>())
                , Times.Once);

            mockEventRepository.Verify(
               x => x.GetByIdAsync(
                   It.IsAny<ISpecification<Event, Guid>>(),
                   It.IsAny<CancellationToken>())
               , Times.Exactly(2));

            mockMapper.Verify(
                x => x.Map<BookingItem>(
                    It.IsAny<CreateBookingItemRequest>()),
                Times.Once);

            mockMapper.Verify(
               x => x.Map<CreateBookingResponse>(
                   It.IsAny<Booking>()),
               Times.Once);
        }

        [Fact]
        public async Task Handle_WhenConcurrentBookingExistsWithDifferentRequest_ReturnsIdempotencyConflict()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            mockUnitOfWork
                .Setup(x => x.BeginTransactionAsync(
                    It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            mockUnitOfWork
                .Setup(x => x.SaveChangesAsync(
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database error"));

            mockUnitOfWork
               .Setup(x => x.RollbackTransactionAsync(
                   It.IsAny<CancellationToken>()))
               .Returns(Task.CompletedTask);

            mockUnitOfWork
               .Setup(x => x.CommitTransactionAsync(
                   It.IsAny<CancellationToken>()))
               .Returns(Task.CompletedTask);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();

            var ticketCategoryId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,

                Items = new List<CreateBookingItemRequest>
                {
                   new CreateBookingItemRequest
                   {
                       TicketCategoryId=ticketCategoryId,
                          Quantity=3
                   }
                }
            };

            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Published,
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(2),
                TicketMode = TicketMode.Categorized,
                TicketCategories = new List<TicketCategory>
                {
                    new TicketCategory
                    {
                        Id=ticketCategoryId,
                        AvailableQuantity=10
                    }
                }
            };

            var existingBooking = new Booking
            {
                Id = Guid.NewGuid(),
                EventId = eventId,
                IdempotencyKey = "test-idempotency-key",
                BookingItems = new List<BookingItem>
                {
                    new BookingItem
                    {
                        TicketCategoryId=ticketCategoryId,
                        Quantity=5
                    }
                }
            };

            mockBookingRepository
                  .SetupSequence(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                  .ReturnsAsync((Booking?)null)
                  .ReturnsAsync(existingBooking);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);

            mockMapper
               .Setup(x => x.Map<BookingItem>(
                   It.IsAny<CreateBookingItemRequest>()))
               .Returns((CreateBookingItemRequest request) => new BookingItem
               {
                   TicketCategoryId = request.TicketCategoryId,
                   Quantity = request.Quantity
               });

            mockMapper
                .Setup(x => x.Map<CreateBookingResponse>(
                    It.IsAny<Booking>()))
                .Returns(new CreateBookingResponse());

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handle.Handle(command, CancellationToken.None);

            Assert.False(result.IsSuccess);

            Assert.Contains(result.Errors, error => error.Code == "Booking.IdempotencyKeyConflict"
            && error.ErrorType==ErrorType.Conflict);


            mockUnitOfWork
                .Verify(
                x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);

            mockUnitOfWork
                .Verify(
                x => x.RollbackTransactionAsync(CancellationToken.None),
                Times.Once);

            mockUnitOfWork
                .Verify(
                x => x.CommitTransactionAsync(It.IsAny<CancellationToken>()),
                Times.Never);

            mockBookingRepository.Verify(
                x => x.Add(It.IsAny<Booking>())
                , Times.Once);

            mockEventRepository.Verify(
               x => x.GetByIdAsync(
                   It.IsAny<ISpecification<Event, Guid>>(),
                   It.IsAny<CancellationToken>())
               , Times.Once);

            mockMapper.Verify(
                x => x.Map<BookingItem>(
                    It.IsAny<CreateBookingItemRequest>()),
                Times.Once);

            mockMapper.Verify(
               x => x.Map<CreateBookingResponse>(
                   It.IsAny<Booking>()),
               Times.Never);
        }

        [Fact]
        public async Task Handle_WhenConcurrentBookingExistsWithSameRequest_ReturnsExistingBooking()
        {
            var mockUnitOfWork = new Mock<IUnitOfWork>();

            var mockBookingRepository = new Mock<IGenericRepository<Booking, Guid>>();

            var mockEventRepository = new Mock<IGenericRepository<Event, Guid>>();

            mockUnitOfWork
                .Setup(x => x.GetRepository<Booking, Guid>())
                .Returns(mockBookingRepository.Object);

            mockUnitOfWork
                .Setup(x => x.GetRepository<Event, Guid>())
                .Returns(mockEventRepository.Object);

            mockUnitOfWork
                .Setup(x => x.BeginTransactionAsync(
                    It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            mockUnitOfWork
                .Setup(x => x.SaveChangesAsync(
                    It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database error"));

            mockUnitOfWork
               .Setup(x => x.RollbackTransactionAsync(
                   It.IsAny<CancellationToken>()))
               .Returns(Task.CompletedTask);

            mockUnitOfWork
               .Setup(x => x.CommitTransactionAsync(
                   It.IsAny<CancellationToken>()))
               .Returns(Task.CompletedTask);

            var mockCurrentUser = new Mock<ICurrentUserService>();

            mockCurrentUser
                .Setup(x => x.UserId)
                .Returns(Guid.NewGuid());

            var mockMapper = new Mock<IMapper>();

            var handle = new CreateBookingCommandHandler
                (
                mockUnitOfWork.Object,
                mockCurrentUser.Object,
                mockMapper.Object
                );

            var eventId = Guid.NewGuid();

            var ticketCategoryId = Guid.NewGuid();

            var newRequest = new CreateBookingRequest
            {
                EventId = eventId,

                Items = new List<CreateBookingItemRequest>
                {
                   new CreateBookingItemRequest
                   {
                       TicketCategoryId=ticketCategoryId,
                          Quantity=3
                   }
                }
            };

            var eventEntity = new Event
            {
                Id = eventId,
                Status = EventStatus.Published,
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(2),
                TicketMode = TicketMode.Categorized,
                TicketCategories = new List<TicketCategory>
                {
                    new TicketCategory
                    {
                        Id=ticketCategoryId,
                        AvailableQuantity=10
                    }
                }
            };

            var existingBooking = new Booking
            {
                Id = Guid.NewGuid(),
                EventId = eventId,
                IdempotencyKey = "test-idempotency-key",
                BookingItems = new List<BookingItem>
                {
                    new BookingItem
                    {
                        TicketCategoryId=ticketCategoryId,
                        Quantity=3
                    }
                }
            };

            mockBookingRepository
                  .SetupSequence(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Booking, Guid>>(),
                    It.IsAny<CancellationToken>()))
                  .ReturnsAsync((Booking?)null)
                  .ReturnsAsync(existingBooking);

            mockEventRepository
                .Setup(x => x.GetByIdAsync(
                    It.IsAny<ISpecification<Event, Guid>>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(eventEntity);

            mockMapper
               .Setup(x => x.Map<BookingItem>(
                   It.IsAny<CreateBookingItemRequest>()))
               .Returns((CreateBookingItemRequest request) => new BookingItem
               {
                   TicketCategoryId = request.TicketCategoryId,
                   Quantity = request.Quantity
               });

            mockMapper
                .Setup(x => x.Map<CreateBookingResponse>(
                    It.IsAny<Booking>()))
                .Returns(new CreateBookingResponse());

            var command = new CreateBookingCommand
                (
                newRequest,
                "test-idempotency-key"
                );

            var result = await handle.Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccess);

            Assert.NotNull(result.Value);

            mockUnitOfWork
                .Verify(
                x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Once);

            mockUnitOfWork
                .Verify(
                x => x.RollbackTransactionAsync(CancellationToken.None),
                Times.Once);

            mockUnitOfWork
                .Verify(
                x => x.CommitTransactionAsync(It.IsAny<CancellationToken>()),
                Times.Never);

            mockBookingRepository.Verify(
                x => x.Add(It.IsAny<Booking>())
                , Times.Once);

            mockEventRepository.Verify(
               x => x.GetByIdAsync(
                   It.IsAny<ISpecification<Event, Guid>>(),
                   It.IsAny<CancellationToken>())
               , Times.Exactly(2));

            mockMapper.Verify(
                x => x.Map<BookingItem>(
                    It.IsAny<CreateBookingItemRequest>()),
                Times.Once);

            mockMapper.Verify(
               x => x.Map<CreateBookingResponse>(
                   It.IsAny<Booking>()),
               Times.Once);
        }
    }
}
