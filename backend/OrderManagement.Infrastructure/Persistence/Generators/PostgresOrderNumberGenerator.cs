using OrderManagement.Application.Abstractions.Generators;

namespace OrderManagement.Infrastructure.Persistence.Generators
{
    public sealed class PostgresOrderNumberGenerator(ISequenceGenerator sequences) : IOrderNumberGenerator
    {
        public const string SequenceName = "order_number_seq";

        public async Task<string> NextAsync(CancellationToken cancellationToken = default)
        {
            var next = await sequences.NextAsync(SequenceName, cancellationToken);
            return $"ORD-{next:D6}";
        }
    }
}
