using FreelanceAze_Backend.Domain.Enums;

namespace FreelanceAze_Backend.Application.Common.Subscription;

public sealed record SubscriptionPolicy(
    UserSubscriptionPlan Plan,
    string Key,
    string Name,
    int? MaxActivePublishedJobs,
    int? JobDurationDays,
    decimal MonthlyPrice,
    decimal YearlyPrice);

public static class SubscriptionPolicyCatalog
{
    public const int FreePlanDurationDays = 15;
    public const int FreePlanMaxJobs = 1;
    public const int StarterPlanDurationDays = 30;
    public const int StarterPlanMaxJobs = 5;

    private static readonly SubscriptionPolicy[] Policies =
    [
        new(
            UserSubscriptionPlan.Free,
            "free",
            "Free",
            FreePlanMaxJobs,
            FreePlanDurationDays,
            0m,
            0m),
        new(
            UserSubscriptionPlan.Starter,
            "starter",
            "Starter",
            StarterPlanMaxJobs,
            StarterPlanDurationDays,
            19m,
            190m),
        new(
            UserSubscriptionPlan.Growth,
            "growth",
            "Growth",
            null,
            null,
            49m,
            490m)
    ];

    public static IReadOnlyList<SubscriptionPolicy> GetAll()
    {
        return Policies;
    }

    public static SubscriptionPolicy GetPolicy(UserSubscriptionPlan plan)
    {
        return Policies.FirstOrDefault(policy => policy.Plan == plan) ?? Policies[0];
    }

    public static bool TryParsePlanKey(string? rawValue, out UserSubscriptionPlan plan)
    {
        var normalized = rawValue?.Trim().ToLowerInvariant();

        switch (normalized)
        {
            case "free":
                plan = UserSubscriptionPlan.Free;
                return true;
            case "starter":
                plan = UserSubscriptionPlan.Starter;
                return true;
            case "growth":
            case "boyume":
            case "boyume-plan":
            case "scale":
                plan = UserSubscriptionPlan.Growth;
                return true;
            default:
                plan = UserSubscriptionPlan.Free;
                return false;
        }
    }

    public static string NormalizeBillingPeriod(string? rawValue)
    {
        return string.Equals(rawValue?.Trim(), "yearly", StringComparison.OrdinalIgnoreCase)
            ? "yearly"
            : "monthly";
    }
}
