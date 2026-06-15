using Service.Domain.Common;

namespace Service.API.Tests.TestSupport;

/// <summary>
/// No-op <see cref="IUnitOfWork"/> used by <see cref="ApiWebApplicationFactory"/> to avoid depending
/// on a real database in integration tests.
/// </summary>
public sealed class FakeUnitOfWork : IUnitOfWork
{
    /// <inheritdoc />
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(0);
}
