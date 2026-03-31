using FreelanceAze_Backend.Domain.Common;
using FreelanceAze_Backend.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FreelanceAze_Backend.Domain.Entities;

public class JobPostMedia : BaseEntity
{
    public Guid JobPostId { get; set; }
    public JobPost JobPost { get; set; } = null!;

    public string FileUrl { get; set; } = null!;
    public string FileName { get; set; } = null!;
    public MediaType FileType { get; set; } = MediaType.Image;

    public bool IsPrimary { get; set; } = false;
    public int SortOrder { get; set; } = 0;
}
