namespace Unimanage_System_2.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Submission")]
    public partial class Submission
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Submission()
        {
            Grades = new HashSet<Grade>();
        }

        public int SubmissionID { get; set; }

        public int AssignmentID { get; set; }

        public int StudentID { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime SubmittedDate { get; set; }

        [StringLength(500)]
        public string FilePath { get; set; }

        [StringLength(255)]
        public string FileName { get; set; }

        public long? FileSize { get; set; }

        [StringLength(10)]
        public string FileExtension { get; set; }

        public bool IsLate { get; set; }

        public int? LateByMinutes { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; }

        public int AttemptNumber { get; set; }

        [StringLength(500)]
        public string Notes { get; set; }

        [StringLength(45)]
        public string IPAddress { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime CreatedAt { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? UpdatedAt { get; set; }

        public virtual Assignment Assignment { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Grade> Grades { get; set; }

        public virtual Student Student { get; set; }
    }
}
