using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamPreprationSystem.Models
{
    [Table("QuestionSet")]
    public class Question
    {
        [Column("Id")]
        [Key]
    public    int Id { get; set; }

        [Column("Title")]
        public String Title { get; set; }

        [Column("Option1")]
        public string Option1 { get; set; }

        [Column("Option2")]
        public string Option2 { get; set; }


        [Column("Option3")]
        public string Option3 { get; set; }


        [Column("Option4")]
        public string Option4 { get; set; }

        [Column("RightOption")]
        public String RightOption { get; set; }
    }
}
