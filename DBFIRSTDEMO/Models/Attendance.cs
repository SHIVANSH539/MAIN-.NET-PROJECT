using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBFIRSTDEMO.Models
{
    public class Attendance
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentRoll { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime AttendanceDate { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } // Present, Absent, Late

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("StudentRoll")]
        public virtual Student? Student { get; set; }
    }
}
