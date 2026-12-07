namespace OrderManagement.Application.Abstractions.Generators
{
    public interface IOrderNumberGenerator
    {
        Task<string> NextAsync(CancellationToken cancellationToken = default);
    }
}
