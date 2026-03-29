namespace Unimanage_System_2.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Lecturer")]
    public partial class Lecturer
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Lecturer()
        {
            Assignments = new HashSet<Assignment>();
            Courses = new HashSet<Course>();
            Grades = new HashSet<Grade>();
        }

        public int LecturerID { get; set; }

        public int UserID { get; set; }

        [Required]
        [StringLength(50)]
        public string EmployeeNo { get; set; }

        [Required]
        [StringLength(150)]
        public string Specialization { get; set; }

        [StringLength(100)]
        public string Department { get; set; }

        [StringLength(200)]
        public string Qualification { get; set; }

        public int MaxCourseLoad { get; set; }

        [StringLength(100)]
        public string OfficeLocation { get; set; }

        [StringLength(200)]
        public string OfficeHours { get; set; }

        public bool IsAvailable { get; set; }

        [Column(TypeName = "date")]
        public DateTime? JoinedDate { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime CreatedAt { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? UpdatedAt { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Assignment> Assignments { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Course> Courses { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Grade> Grades { get; set; }

        public virtual User User { get; set; }
    }
}
