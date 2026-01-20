using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace cv.Models
{
    public class MessageService
    {

        private readonly ApplicationDbContext _context;


        public MessageService(ApplicationDbContext context)
        {

            _context = context;
        }
        public void SendMessage(int? senderId, string senderName, int recipientId, string content)
        {

            var message = new Message
            {
                RecipientId = recipientId,
                SenderId = senderId,
                SenderName = senderId == null ? senderName : null,
                Content = content.Trim(),
                IsRead = false,
                Deleted = false,

            };

            _context.Messages.Add(message);
            _context.SaveChanges();
        }



        public void DeleteMessage(int messageId)
        {
            var message = _context.Messages.FirstOrDefault(m => m.MessageId == messageId);
            
            message.Deleted = true;
            _context.SaveChanges();
        }

        public async Task<IEnumerable<Message>> GetAllMessagesForUser(int reciverID)
        {

            return await _context.Messages
                .Include(m => m.Sender)
                .Where(m => m.RecipientId == reciverID)
                .ToListAsync();
        }
        public async Task<Message> GetMessage(int messageId)
        {
            var message = await _context.Messages
                .Include(m => m.Sender)
                .FirstOrDefaultAsync(m => m.MessageId == messageId);

            return message;
        }

        public bool HasUnreadMessages(int userId)
        {
            var message =  _context.Messages
                .Where(m => m.Recipient.Id == userId && m.IsRead==false && m.Deleted==false).ToList();

            if (message.Count>0) 
            {
                return true;
            }

            return false;
        }

        public int UnreadMessagesCounter(int userId)
        {
            var message = _context.Messages
                .Where(m => m.Recipient.Id == userId && m.IsRead == false && m.Deleted == false).ToList();

            return message.Count();
            
        }

        public async Task<bool> ChangeReadStatus(int messageId)
        {
            var message = await _context.Messages.FindAsync(messageId);
            if (message == null)
            {
                return false;
            }
            
            message.IsRead = !message.IsRead;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
