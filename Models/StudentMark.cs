using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBFIRSTDEMO.Models
{
    public class StudentMark
    {
        [Key]
        public int Id { get; set; }//maps to id column

        [Required]
        public int StudentRoll { get; set; }//maps to the roll number of student

        [Required]
        [StringLength(50)]
        public string Subject { get; set; }//maps to the subject

        [Required]
        [Range(0, 100)]
        public decimal MarksObtained { get; set; }//maps to the marks obtained

        [Required]
        [Range(0, 100)]
        public decimal TotalMarks { get; set; }//maps to the total marks
    }
}
