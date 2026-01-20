using cv.Models;
using cv.Controllers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.ApplicationServices;
using System.Security.Claims;
using System.Windows.Forms;


namespace cv.Controllers
{
    public class MessageController : Controller
    {
        public MessageService _messageService { get; set; }
        public UserService _userService { get; set; }
       
        public MessageController(MessageService messageService,UserService userService)
        {
            _messageService = messageService;
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Inbox(int messageid)
        {
            var user = await LoggedInUser();
        

            if (user == null)
            {
                return Unauthorized();
            }

            var messages = await _messageService.GetAllMessagesForUser(user.Id);

            var inboxViewModel = new InboxViewModel

            {
                Messages = messages,
                SelectedMessage = await _messageService.GetMessage(messageid)
            };

            return View(inboxViewModel);
        }

        public IActionResult DeleteMessage(int messageId)
        {
            _messageService.DeleteMessage(messageId);
            return RedirectToAction("Inbox");
        }


        [HttpPost]
        public IActionResult SendMessage(UserProfileViewModel model)
        {
            var sendMessage = model.SendMessage;

            ModelState.Clear();
            if (!TryValidateModel(model.SendMessage))
            {
                TempData["MessageError"] = "Meddelande eller namn får inte vara tomma eller innehålla enbart blanksteg.";
            }
            else
            {
                _messageService.SendMessage
                (
                    senderId: sendMessage.SenderId,
                    senderName: sendMessage.SenderName,
                    recipientId: sendMessage.ReceiverId,
                    content: sendMessage.Content
                );

                TempData["MessageSent"] = "Ditt meddelande har skickats.";
            }

            return RedirectToAction("UserProfile", "User", new { id = sendMessage.ReceiverId });
        }

        [HttpPost]
        public async Task<IActionResult> ToggleIsRead(int messageId)
        {

            var success = await _messageService.ChangeReadStatus(messageId);

            if (!success)
            {
                return NotFound("Message not found.");

            }


            return RedirectToAction("Inbox", new { messageId });
        }
        public async Task<Models.User> LoggedInUser()
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value; //hämtar mail för den inloggade
            return await _userService.GetUserByEmailAsync(userEmail);
        }
    }

}

