using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace Ali.Jobs.Entities
{
    public class EmailCategory : FullAuditedEntity<Guid>
    {

        public Guid UserId { get; set; }
        public string Name { get; set; } = null!;
        public ICollection<Email> Companies { get; set; } = new List<Email>();
    }
}
