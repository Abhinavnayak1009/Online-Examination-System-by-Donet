using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamPreprationSystem.Models
{
    [Table("Admin")]
    public class Admin  : Human
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("Name")]
        public String Name { get; set; }

        [Column("Mobile")]
        public String Mobile { get; set; }

        [Column("Email")]
        public string Email { get; set; }

        [Column("Password")]
        public string Password { get; set; }
    }
}
