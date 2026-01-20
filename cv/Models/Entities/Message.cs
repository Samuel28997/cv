using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cv.Models
{
	public class Message
	{
		[Key]
		public int MessageId { get; set; }

		public int? SenderId { get; set; }

		public int RecipientId { get; set; }

		public string? SenderName { get; set; }

		public string Content { get; set; }

		public bool IsRead { get; set; }

		public bool Deleted { get; set; }

		[ForeignKey(nameof(SenderId))]
		public virtual User? Sender { get; set; }

		[ForeignKey(nameof(RecipientId))]
		public virtual User Recipient { get; set; }

	}
}
