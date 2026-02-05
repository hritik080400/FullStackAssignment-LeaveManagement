using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FullStackAssignment.Models
{
    public class LeaveType
    {
        public int LeaveTypeId { get; set; }
        public string Name { get; set; }
        public int DefaultEntitlementDaysPerYear { get; set; }
    }

}