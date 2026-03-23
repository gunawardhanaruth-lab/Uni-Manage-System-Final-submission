namespace Unimanage_System_2.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Assignment")]
    public partial class Assignment
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Assignment()
        {
            Submissions = new HashSet<Submission>();
        }

        public int AssignmentID { get; set; }

        public int CourseID { get; set; }

        public int LecturerID { get; set; }

        [Required]
        [StringLength(300)]
        public string Title { get; set; }

        [StringLength(4000)]
        public string Description { get; set; }

        [StringLength(2000)]
        public string Instructions { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime Deadline { get; set; }

        public int TotalMarks { get; set; }

        public int? PassingMarks { get; set; }

        public bool IsPublished { get; set; }

        public bool AllowLateSubmit { get; set; }

        public int? LatePenaltyPct { get; set; }

        [Required]
        [StringLength(50)]
        public string AssignmentType { get; set; }

        public decimal? WeightPercent { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime CreatedAt { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? UpdatedAt { get; set; }

        [StringLength(500)]
        public string AttachmentPath { get; set; }

        [StringLength(255)]
        public string AttachmentName { get; set; }

        public long? AttachmentSize { get; set; }

        [StringLength(50)]
        public string AttachmentType { get; set; }

        [StringLength(500)]
        public string AttachmentURL { get; set; }

        public bool AttachmentVisible { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Submission> Submissions { get; set; }

        public virtual Course Course { get; set; }

        public virtual Lecturer Lecturer { get; set; }
    }
}
