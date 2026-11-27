using System;

namespace WindowsFormsApp2.Models
{
    public class Club
    {
        public int ClubId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string LogoPath { get; set; }
        public int CategoryId { get; set; }
        public int? ManagerId { get; set; }      // null = no manager assigned (US9)
        public string Status { get; set; }       // Pending / Approved / Rejected / Suspended
        public DateTime CreatedAt { get; set; }
        public string ReviewComment { get; set; } // administrator's comment (US7)
        // Filled by joins (display only)
        public string CategoryName { get; set; }
        public string ManagerName { get; set; }
        public override string ToString() { return Name; }
    }
}
