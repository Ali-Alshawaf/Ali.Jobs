using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Identity;

namespace Ali.Jobs.Entities
{
    public class CV : FullAuditedEntity<Guid>
    {
        public string FileName { get; set; } = null!;
        public string FilePath { get; set; } = null!;

        // Foreign key
        public IdentityUser User { get; set; } = null!;
        public Guid UserId { get; set; }


    }
}
