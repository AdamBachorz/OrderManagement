namespace OrderManagement.Application.Abstractions.Generators
{
    public interface ISequenceGenerator
    {
        Task<long> NextAsync(
            string sequenceName,
            CancellationToken cancellationToken = default);
    }
}
