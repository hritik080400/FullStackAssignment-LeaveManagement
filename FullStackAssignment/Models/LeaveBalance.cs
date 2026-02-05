using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace FullStackAssignment.Models
{
    public class LeaveBalance
    {
        public int LeaveBalanceId { get; set; }

        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public virtual User Employee { get; set; }

        public int LeaveTypeId { get; set; }

        [ForeignKey("LeaveTypeId")]
        public virtual LeaveType LeaveType { get; set; }

        public int Year { get; set; }

        public decimal EntitlementDays { get; set; }
        public decimal UsedDays { get; set; }
    }

}