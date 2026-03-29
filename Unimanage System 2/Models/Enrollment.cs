namespace Unimanage_System_2.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Enrollment")]
    public partial class Enrollment
    {
        public int EnrollmentID { get; set; }

        public int StudentID { get; set; }

        public int CourseID { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime EnrollmentDate { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; }

        public decimal? FinalGrade { get; set; }

        [StringLength(3)]
        public string LetterGrade { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? CompletedDate { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? WithdrawnDate { get; set; }

        [StringLength(300)]
        public string WithdrawReason { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime CreatedAt { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? UpdatedAt { get; set; }

        public virtual Course Course { get; set; }

        public virtual Student Student { get; set; }
    }
}
