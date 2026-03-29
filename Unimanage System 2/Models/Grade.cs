namespace Unimanage_System_2.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Grade")]
    public partial class Grade
    {
        public int GradeID { get; set; }

        public int SubmissionID { get; set; }

        public int LecturerID { get; set; }

        public decimal MarksAwarded { get; set; }

        [StringLength(3)]
        public string LetterGrade { get; set; }

        [StringLength(4000)]
        public string Feedback { get; set; }

        [StringLength(1000)]
        public string RubricScore { get; set; }

        public bool IsReleased { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? ReleasedAt { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime GradedDate { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? UpdatedAt { get; set; }

        public virtual Lecturer Lecturer { get; set; }

        public virtual Submission Submission { get; set; }
    }
}
