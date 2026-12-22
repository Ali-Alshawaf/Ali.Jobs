using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;
using Ali.Jobs.Enum;

namespace Ali.Jobs.Entities
{
    public class CampaignRecipient : FullAuditedEntity<Guid>
    {

        public string Email { get; set; } = null!;
        public string? CompanyName { get; set; }
        public DateTime? SentAt { get; set; }
        public string? Error { get; set; }


        // Foreign key
        public Guid CampaignId { get; set; }
        public Campaign Campaign { get; set; } = null!;

        // Enum
        public RecipientStatus Status { get; set; }

    }
}
