using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DBFIRSTDEMO.Models
{
    public class Student
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Roll { get; set; } //FOR AUTO GENERATED ROLL NO

        [Required(ErrorMessage = "Name is required")]//this required helps to give the field as mandatory
        [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces, not numbers.")]
        public string Name { get; set; } //MODEL LEVEL VALIDATIONS

        [Required(ErrorMessage = "Gender is required")]//required helps to give it as mandatory
        public string StuGender { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DOB { get; set; }

        [Required(ErrorMessage = "Email is required")]//this helps to keep it as mandatory
        [EmailAddress(ErrorMessage = "Invalid Email Format")]//must have @
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Please enter a valid email address.")]//must have gmail or yahoo at end
        public string Email { get; set; }//MODEL LEVEL VALIDATIONS

        public int? CountryId { get; set; }

        public int? StateId { get; set; }

        [ForeignKey("CountryId")]
        public virtual Country? Country { get; set; }

        [ForeignKey("StateId")]
        public virtual State? State { get; set; }

        [NotMapped]
        public int? Age
        {
            get                    //STUDENT AGE CALCULATED
            {
                if (!DOB.HasValue) return null;
                var today = DateTime.Today;
                var age = today.Year - DOB.Value.Year;
                if (DOB.Value.Date > today.AddYears(-age))
                    age--;
                return age;
            }
        }


    }
}
