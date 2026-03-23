namespace Unimanage_System_2.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("User")]
    public partial class User
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public User()
        {
            Administrators = new HashSet<Administrator>();
            Lecturers = new HashSet<Lecturer>();
            Messages = new HashSet<Message>();
            Messages1 = new HashSet<Message>();
            Reports = new HashSet<Report>();
            Students = new HashSet<Student>();
        }

        public int UserID { get; set; }

        [Required]
        [StringLength(150)]
        public string FullName { get; set; }

        [Required]
        [StringLength(255)]
        public string Email { get; set; }

        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; }

        [StringLength(255)]
        public string PasswordSalt { get; set; }

        [StringLength(20)]
        public string Phone { get; set; }

        [StringLength(500)]
        public string ProfileImagePath { get; set; }

        public int RoleID { get; set; }

        public bool IsActive { get; set; }

        public bool IsEmailVerified { get; set; }

        [StringLength(255)]
        public string EmailVerifyToken { get; set; }

        public int FailedLoginCount { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? LockoutUntil { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? LastLoginAt { get; set; }

        [StringLength(45)]
        public string LastLoginIP { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? PasswordChangedAt { get; set; }

        [StringLength(255)]
        public string ResetToken { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? ResetTokenExpiry { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime CreatedAt { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? UpdatedAt { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? DeletedAt { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Administrator> Administrators { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Lecturer> Lecturers { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Message> Messages { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Message> Messages1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Report> Reports { get; set; }

        public virtual Role Role { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Student> Students { get; set; }
    }
}
