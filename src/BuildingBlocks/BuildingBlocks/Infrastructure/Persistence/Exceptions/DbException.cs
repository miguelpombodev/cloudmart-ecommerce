namespace BuildingBlocks.Infrastructure.Persistence.Exceptions;

public sealed class DbException : Exception
{
  public DbException(string message) : base(message)
  {
  }
}
