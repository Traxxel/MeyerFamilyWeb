namespace XXXYYYZZZ.Infrastructure.Persistence.Seed;

internal static class IdentitySeedData
{
    internal static readonly Guid AdminRoleId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    internal static readonly Guid ManagerRoleId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    internal static readonly Guid UserRoleId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    internal static readonly Guid AdminUserId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    internal static readonly Guid AdminUserRoleId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    internal static readonly DateTime SeededAtUtc = new(2026, 3, 27, 0, 0, 0, DateTimeKind.Utc);

    internal const string AdminPasswordHash = "PBKDF2$SHA256$100000$s0p3xJY9m4l2nQ6b8vW1cA==$Vpc0hQibjwldNuFFVtqc7N05+kAAl2HaPCZQAOXYB+c=";
}
