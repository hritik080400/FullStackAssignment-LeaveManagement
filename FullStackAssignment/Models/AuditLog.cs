using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FullStackAssignment.Models
{
    public class AuditLog
    {
        [Key]
        public int AuditId { get; set; }

        public string Entity { get; set; }
        public int EntityId { get; set; }
        public string Action { get; set; }

        public int PerformedBy { get; set; }
        public DateTime PerformedOn { get; set; }

        public string Details { get; set; }
    }

}