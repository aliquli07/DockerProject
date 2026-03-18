using JwtWithIdentity_Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JwtWithIdentity_Domain.Entities;

public class PricingPackageFeature : BaseEntity
{
    public Guid PricingPackageId { get; set; }
    public PricingPackage PricingPackage { get; set; } = null!;

    public string Text { get; set; } = null!;
    public int SortOrder { get; set; } = 0;
}
