using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Identity;

namespace Ali.Jobs.Entities
{
    public class EmailAccount : FullAuditedEntity<Guid>
    {
        public string Email { get; set; } = null!;
        public string Host { get; set; } = null!;
        public int Port { get; set; }
        public string EncryptedPassword { get; set; } = null!;



        // Foreign Key
        public Guid UserId { get; set; }
        public IdentityUser User { get; set; } = null!;
    }
}
