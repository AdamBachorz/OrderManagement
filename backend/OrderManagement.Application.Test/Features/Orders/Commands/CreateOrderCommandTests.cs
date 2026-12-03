using Microsoft.EntityFrameworkCore;
using Moq;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Features.Orders.Commands;
using OrderManagement.Infrastructure.Persistence;

namespace OrderManagement.Application.Tests.Features.Orders.Commands
{
    public class CreateOrderCommandTests : BaseTests, IAsyncLifetime
    {
        private AppDbContext _db;
        private CreateOrderCommand _command;
        private CreateOrderCommandHandler _handler;

        private readonly Mock<IOrderNumberGenerator> _orderNumberGenerator = new();
        private readonly FakeTimeProvider _timeProvider = new(TestData.Now);

        private CreateOrderCommand ValidCommand() =>
            new(
                "Jan Kowalski",
                [
                    new OrderItemInput(
                        "Produkt A",
                        2,
                        10m)
                ]);


        public async Task InitializeAsync()
        {
            Setup();
            _db = _fixture.GetTestContext();
        }

        public async Task DisposeAsync()
        {
            await _db.Database.EnsureDeletedAsync();
        }

        [Fact]
        public async Task HandleAsync_ShouldThrowArgumentNullException_WhenCommandIsNull()
        {
            // Arrange
            _handler = new CreateOrderCommandHandler(
                _db,
                _orderNumberGenerator.Object,
                _timeProvider);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => _handler.HandleAsync(null!));
        }

        [Fact]
        public async Task HandleAsync_ShouldReturnCreatedOrderId()
        {
            // Arrange
            _orderNumberGenerator
                .Setup(x => x.NextAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync("ORD-000001");

            _command = ValidCommand();

            _handler = new CreateOrderCommandHandler(
                _db,
                _orderNumberGenerator.Object,
                _timeProvider);

            // Act
            var result = await _handler.HandleAsync(_command);

            // Assert
            Assert.NotEqual(Guid.Empty, result);
        }

        [Fact]
        public async Task HandleAsync_ShouldPersistOrder()
        {
            // Arrange
            _orderNumberGenerator
                .Setup(x => x.NextAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync("ORD-000001");

            _command = ValidCommand();

            _handler = new CreateOrderCommandHandler(
                _db,
                _orderNumberGenerator.Object,
                _timeProvider);

            // Act
            var id = await _handler.HandleAsync(_command);

            // Assert
            var order = await _db.Orders.FindAsync(id);

            Assert.NotNull(order);
        }

        [Fact]
        public async Task HandleAsync_ShouldUseGeneratedOrderNumber()
        {
            // Arrange
            const string orderNumber = "ORD-123456";

            _orderNumberGenerator
                .Setup(x => x.NextAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(orderNumber);

            _command = ValidCommand();

            _handler = new CreateOrderCommandHandler(
                _db,
                _orderNumberGenerator.Object,
                _timeProvider);

            // Act
            var id = await _handler.HandleAsync(_command);

            // Assert
            var order = await _db.Orders.FindAsync(id);

            Assert.Equal(orderNumber, order!.OrderNumber);
        }

        [Fact]
        public async Task HandleAsync_ShouldUseTimeFromTimeProvider()
        {
            // Arrange
            var now = new DateTimeOffset(
                2025,
                1,
                15,
                12,
                0,
                0,
                TimeSpan.Zero);

            var provider = new FakeTimeProvider(now);

            _orderNumberGenerator
                .Setup(x => x.NextAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync("ORD-000001");

            _command = ValidCommand();

            _handler = new CreateOrderCommandHandler(
                _db,
                _orderNumberGenerator.Object,
                provider);

            // Act
            var id = await _handler.HandleAsync(_command);

            // Assert
            var order = await _db.Orders.FindAsync(id);

            Assert.Equal(now, order!.CreatedAt);
        }

        [Fact]
        public async Task HandleAsync_ShouldCallOrderNumberGeneratorOnce()
        {
            // Arrange
            _orderNumberGenerator
                .Setup(x => x.NextAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync("ORD-000001");

            _command = ValidCommand();

            _handler = new CreateOrderCommandHandler(
                _db,
                _orderNumberGenerator.Object,
                _timeProvider);

            // Act
            await _handler.HandleAsync(_command);

            // Assert
            _orderNumberGenerator.Verify(
                x => x.NextAsync(It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task HandleAsync_ShouldPassCancellationTokenToGenerator()
        {
            // Arrange
            var token = new CancellationTokenSource().Token;

            _orderNumberGenerator
                .Setup(x => x.NextAsync(token))
                .ReturnsAsync("ORD-000001");

            _command = ValidCommand();

            _handler = new CreateOrderCommandHandler(
                _db,
                _orderNumberGenerator.Object,
                _timeProvider);

            // Act
            await _handler.HandleAsync(_command, token);

            // Assert
            _orderNumberGenerator.Verify(
                x => x.NextAsync(token),
                Times.Once);
        }

        [Fact]
        public async Task HandleAsync_ShouldPersistOrderItems()
        {
            // Arrange
            _orderNumberGenerator
                .Setup(x => x.NextAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync("ORD-000001");

            _command = new CreateOrderCommand(
                "Jan Kowalski",
                [
                    new OrderItemInput("A", 2, 10m),
            new OrderItemInput("B", 3, 20m)
                ]);

            _handler = new CreateOrderCommandHandler(
                _db,
                _orderNumberGenerator.Object,
                _timeProvider);

            // Act
            var id = await _handler.HandleAsync(_command);

            // Assert
            var order = await _db.Orders
                .Include(x => x.Items)
                .SingleAsync(x => x.Id == id);

            Assert.Equal(2, order.Items.Count);
        }

        [Fact]
        public async Task HandleAsync_ShouldPropagateException_WhenGeneratorFails()
        {
            // Arrange
            _orderNumberGenerator
                .Setup(x => x.NextAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("error"));

            _command = ValidCommand();

            _handler = new CreateOrderCommandHandler(
                _db,
                _orderNumberGenerator.Object,
                _timeProvider);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _handler.HandleAsync(_command));
        }
    }
}
