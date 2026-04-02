using System.ComponentModel.DataAnnotations;

namespace CodeFirstEFinAsp.netcoredemo.Models
{
    public class Employee
    {
        public int Id { set; get; }

        [Required(ErrorMessage = "Please eneter your first name ")]
        public string FirstName { set; get; }

        [Required(ErrorMessage = "Please eneter your last name ")]
        public string LastName { set; get; }

        [EmailAddress(ErrorMessage = "enter valid email")]
        public string Email { set; get; }

        [Required(ErrorMessage = "Enter your age ")]
        [Range(0,100,ErrorMessage = "please enter age between 1 to 100 only ")]

        public int Age { set; get; }

    }
}
