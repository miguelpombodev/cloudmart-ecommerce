namespace Identity.Application.Features.RefreshTokens.Rotation;

/// <summary>
///   Request DTO to rotate user's refresh token
/// </summary>
/// <param name="OldRefreshToken"></param>
public record RefreshTokenRotationRequest(string OldRefreshToken);
