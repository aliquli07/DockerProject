using JwtWithIdentity_Domain.Common;
using JwtWithIdentity_Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JwtWithIdentity_Domain.Entities;

public class PricingPackage : BaseEntity
{
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }

    public PackageStatus Status { get; set; } = PackageStatus.Active;
    public string? Badge { get; set; }

    public ICollection<PricingPackageFeature> Features { get; set; } = new List<PricingPackageFeature>();
}