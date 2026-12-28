namespace BuildingBlocks.Infrastructure.Persistence;

public interface IUnitOfWork
{
  Task<int> SaveChangesAsync(CancellationToken ct = default);
}
