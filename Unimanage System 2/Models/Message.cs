namespace Unimanage_System_2.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Message")]
    public partial class Message
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Message()
        {
            Message1 = new HashSet<Message>();
        }

        public int MessageID { get; set; }

        public int SenderUserID { get; set; }

        public int ReceiverUserID { get; set; }

        [Required]
        [StringLength(300)]
        public string Subject { get; set; }

        [Required]
        [StringLength(4000)]
        public string MessageBody { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime SentDate { get; set; }

        public bool IsRead { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime? ReadAt { get; set; }

        public bool IsDeletedBySender { get; set; }

        public bool IsDeletedByReceiver { get; set; }

        [Required]
        [StringLength(10)]
        public string Priority { get; set; }

        public int? CourseID { get; set; }

        public int? ParentMessageID { get; set; }

        public bool HasAttachment { get; set; }

        [StringLength(500)]
        public string AttachmentPath { get; set; }

        [Column(TypeName = "datetime2")]
        public DateTime CreatedAt { get; set; }

        public virtual Course Course { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Message> Message1 { get; set; }

        public virtual Message Message2 { get; set; }

        public virtual User User { get; set; }

        public virtual User User1 { get; set; }
    }
}
