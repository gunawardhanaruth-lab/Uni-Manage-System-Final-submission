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
    public class MessagesController : Controller
    {
        private UniManageDataModel db = new UniManageDataModel(); // Use your context name

        // GET: Messages
        // The '?contactId' lets us click different people in the sidebar to load their chats
        public ActionResult Index(int? contactId)
        {
            // ⚠️ DEV MODE OVERRIDE: Since you bypass login, we are pretending you are User #1
            // (When Member 1 finishes login, you will change this to find the real logged-in user)
            int currentUserId = 1;
            ViewBag.CurrentUserId = currentUserId;

            // 1. Get all unique users we have ever talked to
            var allMyMessages = db.Messages
                .Where(m => m.SenderUserID == currentUserId || m.ReceiverUserID == currentUserId)
                .ToList();

            var contactUserIds = allMyMessages
                .Select(m => m.SenderUserID == currentUserId ? m.ReceiverUserID : m.SenderUserID)
                .Distinct().ToList();

            // 2. Build the Contact List for the left sidebar
            var contacts = new List<ContactPreview>();
            foreach (var id in contactUserIds)
            {
                var user = db.Users.Find(id);
                var lastMsg = allMyMessages
                    .Where(m => m.SenderUserID == id || m.ReceiverUserID == id)
                    .OrderByDescending(m => m.SentDate).FirstOrDefault();

                if (user != null && lastMsg != null)
                {
                    contacts.Add(new ContactPreview
                    {
                        UserID = user.UserID,
                        FullName = user.FullName,
                        RoleName = user.Role.RoleName, // Assuming Role relationship exists
                        LastMessageText = lastMsg.MessageBody,
                        LastMessageDate = lastMsg.SentDate
                    });
                }
            }
            ViewBag.Contacts = contacts.OrderByDescending(c => c.LastMessageDate).ToList();

            // 3. Figure out who we are actively chatting with right now
            int activeContactId = contactId ?? (contacts.Any() ? contacts.First().UserID : 0);
            ViewBag.ActiveContactId = activeContactId;

            var activeContact = db.Users.Find(activeContactId);
            ViewBag.ActiveContactName = activeContact != null ? activeContact.FullName : "Select a contact";
            ViewBag.ActiveContactRole = activeContact != null ? activeContact.Role.RoleName : "";

            // 4. Get the actual chat bubbles for the right side
            var chatHistory = db.Messages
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
            if (!string.IsNullOrWhiteSpace(messageBody))
            {
                var newMessage = new Message
                {
                    SenderUserID = 1, // DEV MODE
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