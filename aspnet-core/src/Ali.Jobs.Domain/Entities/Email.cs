using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace Ali.Jobs.Entities
{
    public class Email : FullAuditedEntity<Guid>
    {

        public string Name { get; set; } = null!;
        public string EmailAddress { get; set; } = null!;

        // Foreign key
        public EmailCategory EmailCategory { get; set; } = new();
        public Guid EmailCategoryId { get; set; }


    }
}
