using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Unimanage_System_2.Models;

namespace Unimanage_System_2.Controllers
{
    [Authorize]
    public class MessagesController : Controller
    {
        private UniManageDataModel db = new UniManageDataModel(); // Use your context name

        // GET: Messages
        // The '?contactId' lets us click different people in the sidebar to load their chats
        public ActionResult Index(int? contactId)
        {
            var userEmail = User.Identity.Name;
            var loggedInUser = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (loggedInUser == null)
                return RedirectToAction("Login", "Account");

            int currentUserId = loggedInUser.UserID;
            ViewBag.CurrentUserId = currentUserId;

            // 1. Get all unique users we HAVE talked to
            var allMyMessages = db.Messages
                .Where(m => m.SenderUserID == currentUserId || m.ReceiverUserID == currentUserId)
                .OrderByDescending(m => m.SentDate)
                .ToList();

            HashSet<int> contactUserIds = new HashSet<int>(allMyMessages
                .Select(m => m.SenderUserID == currentUserId ? m.ReceiverUserID : m.SenderUserID));

            // ➕ NEW: Add people they SHOULD be able to talk to (even if they haven't yet)
            if (User.IsInRole("Student"))
            {
                var myCourses = db.Enrollments.Where(e => e.Student.UserID == currentUserId).Select(e => e.CourseID).ToList();
                var lecturerIds = db.Courses.Where(c => myCourses.Contains(c.CourseID)).Select(c => c.Lecturer.UserID).Distinct();
                foreach (var lid in lecturerIds) contactUserIds.Add(lid);
            }
            else if (User.IsInRole("Lecturer"))
            {
                var lecturerProfile = db.Lecturers.FirstOrDefault(l => l.UserID == currentUserId);
                if (lecturerProfile != null)
                {
                    var myCourseIds = db.Courses.Where(c => c.LecturerID == lecturerProfile.LecturerID).Select(c => c.CourseID).ToList();
                    var studentUserIds = db.Enrollments.Where(e => myCourseIds.Contains(e.CourseID)).Select(e => e.Student.UserID).Distinct();
                    foreach (var sid in studentUserIds) contactUserIds.Add(sid);
                }
            }

            // 2. Build the Contact List for the left sidebar
            var contacts = new List<ContactPreview>();
            foreach (var id in contactUserIds)
            {
                var user = db.Users.Find(id);
                if (user == null) continue;

                var lastMsg = allMyMessages
                    .Where(m => m.SenderUserID == id || m.ReceiverUserID == id)
                    .OrderByDescending(m => m.SentDate).FirstOrDefault();

                contacts.Add(new ContactPreview
                {
                    UserID = user.UserID,
                    FullName = user.FullName,
                    RoleName = user.Role.RoleName,
                    LastMessageText = lastMsg != null ? lastMsg.MessageBody : "Start a conversation...",
                    LastMessageDate = lastMsg != null ? lastMsg.SentDate : (DateTime?)null
                });
            }
            ViewBag.Contacts = contacts.OrderByDescending(c => c.LastMessageDate ?? DateTime.MinValue).ThenBy(c => c.FullName).ToList();

            // 3. Figure out who we are actively chatting with right now
            int activeContactId = contactId ?? (contacts.Any() ? contacts.First().UserID : 0);
            ViewBag.ActiveContactId = activeContactId;

            var activeContact = db.Users.Find(activeContactId);
            ViewBag.ActiveContactName = activeContact != null ? activeContact.FullName : "Select a contact";
            ViewBag.ActiveContactRole = activeContact != null ? activeContact.Role.RoleName : "";

            // 4. Get the actual chat bubbles for the right side
            var chatHistory = allMyMessages
                .Where(m => (m.SenderUserID == currentUserId && m.ReceiverUserID == activeContactId) ||
                            (m.SenderUserID == activeContactId && m.ReceiverUserID == currentUserId))
                .OrderBy(m => m.SentDate) // Oldest to newest so chat flows downward
                .ToList();

            return View(chatHistory);
        }

        // POST: Messages/SendMessage
        // This makes the "Send" button actually work!
        [HttpPost]
        public ActionResult SendMessage(int receiverId, string messageBody)
        {
            var userEmail = User.Identity.Name;
            var loggedInUser = db.Users.FirstOrDefault(u => u.Email == userEmail);

            if (loggedInUser == null) return RedirectToAction("Login", "Account");

            if (!string.IsNullOrWhiteSpace(messageBody))
            {
                var newMessage = new Message
                {
                    SenderUserID = loggedInUser.UserID,
                    ReceiverUserID = receiverId,
                    Subject = "Chat Message",
                    MessageBody = messageBody,
                    SentDate = DateTime.Now,
                    IsRead = false,
                    Priority = "Normal"
                };

                db.Messages.Add(newMessage);
                db.SaveChanges();

                // 🟢 THE GREEN MAGIC LINE: This triggers the success popup!
                TempData["SuccessMessage"] = "Message sent successfully!";
            }
            else
            {
                // 🔴 THE RED MAGIC LINE: This triggers the error popup!
                TempData["ErrorMessage"] = "Cannot send an empty message.";
            }

            return RedirectToAction("Index", new { contactId = receiverId });
        }

        // Put this helper class at the bottom of your file!
        public class ContactPreview
        {
            public int UserID { get; set; }
            public string FullName { get; set; }
            public string RoleName { get; set; }
            public string LastMessageText { get; set; }
            public DateTime? LastMessageDate { get; set; }
        }
    }
}