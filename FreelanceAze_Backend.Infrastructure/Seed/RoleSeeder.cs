using FreelanceAze_Backend.Application.Common.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Infrastructure.Seed;

public static class RoleSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        var roles = new[] { RoleConstants.Admin, RoleConstants.Client, RoleConstants.LegacyMember };

        foreach (var role in roles)
        {
            var normalizedRoleName = role.ToUpperInvariant();
            var existingRole = await roleManager.Roles
                .FirstOrDefaultAsync(item =>
                    item.NormalizedName == normalizedRoleName ||
                    item.Name == role);

            if (existingRole is null)
            {
                var createResult = await roleManager.CreateAsync(new IdentityRole(role));

                if (!createResult.Succeeded)
                {
                    var errors = string.Join(" | ", createResult.Errors.Select(error => error.Description));
                    throw new InvalidOperationException($"Unable to seed role '{role}'. {errors}");
                }

                continue;
            }

            var needsRepair =
                !string.Equals(existingRole.Name, role, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(existingRole.NormalizedName, normalizedRoleName, StringComparison.Ordinal);

            if (!needsRepair)
            {
                continue;
            }

            existingRole.Name = role;
            existingRole.NormalizedName = normalizedRoleName;
            existingRole.ConcurrencyStamp = Guid.NewGuid().ToString();

            var updateResult = await roleManager.UpdateAsync(existingRole);

            if (!updateResult.Succeeded)
            {
                var errors = string.Join(" | ", updateResult.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Unable to repair role '{role}'. {errors}");
            }
        }
    }
}
