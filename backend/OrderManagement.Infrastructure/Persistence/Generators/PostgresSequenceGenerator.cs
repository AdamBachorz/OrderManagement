using Microsoft.EntityFrameworkCore;
using OrderManagement.Application.Abstractions.Generators;
using OrderManagement.Persistence;

namespace OrderManagement.Infrastructure.Persistence.Generators
{
    public sealed class PostgresSequenceGenerator(AppDbContext db) : ISequenceGenerator
    {
        public async Task<long> NextAsync(
            string sequenceName,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(sequenceName);

            return await db.Database
                .SqlQuery<long>($"""SELECT nextval({sequenceName}::regclass) AS "Value" """)
                .SingleAsync(cancellationToken);
        }
    }
}
