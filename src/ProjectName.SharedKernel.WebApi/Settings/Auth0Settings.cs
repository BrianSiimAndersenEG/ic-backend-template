using System.Security.Claims;

namespace EG.Shared.WebApi.Settings;

public record Auth0Settings(
    string Authority,
    string Audience,
    string? RoleClaimType = "permissions",
    string? NameClaimType = ClaimTypes.NameIdentifier,
    bool RequireHttpsMetadata = true);
