using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FullStackAssignment.Models
{
    public class Notification
    {
        public int NotificationId { get; set; }
        public int UserId { get; set; }
        public string Message { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedOn { get; set; }
    }

}