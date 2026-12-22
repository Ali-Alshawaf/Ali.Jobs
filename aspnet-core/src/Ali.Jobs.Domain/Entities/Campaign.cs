using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;
using Ali.Jobs.Enum;
using Volo.Abp.Identity;
namespace Ali.Jobs.Entities
{
    public class Campaign : FullAuditedEntity<Guid>
    {

        public Guid CvId { get; set; }
        public Guid EmailAccountId { get; set; }
        public Guid ContactListId { get; set; }
        public string Subject { get; set; } = null!;
        public string Body { get; set; } = null!;
        public ICollection<CampaignRecipient> Recipients { get; set; } = new List<CampaignRecipient>();

        // Foreign key
        public IdentityUser User { get; set; } = null!;
        public Guid UserId { get; set; }

        // Enum
        public CampaignStatus Status { get; set; }

    }
}
