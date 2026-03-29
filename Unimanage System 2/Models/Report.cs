namespace Unimanage_System_2.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Report")]
    public partial class Report
    {
        public int ReportID { get; set; }

        public int GeneratedByUserID { get; set; }

        [Required]
        [StringLength(50)]
        public string ReportType { get; set; }

        [StringLength(200)]
        public string Title { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime GeneratedDate { get; set; }

        [StringLength(500)]
        public string FilePath { get; set; }

        [StringLength(10)]
        public string FileFormat { get; set; }

        [StringLength(1000)]
        public string Parameters { get; set; }

        public int? CourseID { get; set; }

        [StringLength(10)]
        public string AcademicYear { get; set; }

        [StringLength(20)]
        public string Semester { get; set; }

        public bool IsScheduled { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? ScheduledAt { get; set; }

        public virtual Course Course { get; set; }

        public virtual User User { get; set; }
    }
}
