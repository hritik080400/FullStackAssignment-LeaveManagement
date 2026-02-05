using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace FullStackAssignment.Models
{
    public class LeaveRequest
    {
        public int LeaveRequestId { get; set; }

        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public virtual User Employee { get; set; }

        public int LeaveTypeId { get; set; }

        [ForeignKey("LeaveTypeId")]
        public virtual LeaveType LeaveType { get; set; }

        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public decimal Days { get; set; }
        public string Reason { get; set; }

        public string Status { get; set; }

        public int? ManagerId { get; set; }

        public string ManagerComment { get; set; }

        public DateTime SubmittedOn { get; set; }
        public DateTime LastModifiedOn { get; set; }
    }


}