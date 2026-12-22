using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Identity;
namespace Ali.Jobs.Entities
{
    public class EmailTemplate : FullAuditedEntity<Guid>
    {
        
        public string Name { get; set; } = null!;
        public string Subject { get; set; } = null!;
        public string Body { get; set; } = null!;


        // Foreign key
        public IdentityUser User { get; set; } = null!;
        public Guid UserId { get; set; }
    }
}
