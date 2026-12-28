namespace BuildingBlocks.Security.Authorization;

public static class Policies
{
  public const string AdminOnly = "AdminOnly";

  public const string CatalogManagement = "CatalogManagement";

  public const string SupportOrAbove = "SupportOrAbove";

  public const string VerifiedSeller = "VerifiedSeller";
}
