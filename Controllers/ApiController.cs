using System.Diagnostics;
using CitrusMicroblog.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CitrusMicroblog.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]
    public class ApiController : ControllerBase
    {
        private readonly INewsRepository _repositoryNews;
        private readonly IFormMessageRepository _repositoryMessages;

        public ApiController(INewsRepository repository, IFormMessageRepository repository2)
        {
            _repositoryNews = repository;
            _repositoryMessages = repository2;
        }

        [HttpDelete]
        public IActionResult DeleteLastMessage()
        {
            bool isDeleted = _repositoryMessages.DeleteLastMessage();
            if (isDeleted) return Ok();
            else return NotFound();
        }

        [HttpGet]
        public IActionResult GetLastMessage()
        {
            return Ok(_repositoryMessages.GetLastMessage());
            //return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult GetMessage(int id)
        {
            FormMessage message = _repositoryMessages.GetMessage(id);
            if (message == null) return StatusCode(404);
            return Ok(_repositoryMessages.GetMessage(id));
        }

        [HttpGet]
        public IActionResult AllMessages(int limit, int skip)
        {
            List<FormMessage> msg =  _repositoryMessages.messages.Skip(skip).Take(limit).ToList();
            
            return Ok(msg);
        }

        [HttpPut]
        public IActionResult UpdateLastMessage([FromBody] FormMessage newData)
        {
            FormMessage existed = _repositoryMessages.GetLastMessage();
            if (existed == null) return NotFound();

            existed.MessageText = newData.MessageText;
            existed.Name = newData.Name;
            existed.Contact = newData.Contact;

            _repositoryMessages.UpdateMessage(existed);
            return StatusCode(202);

        }

        [HttpPost]
        public IActionResult CreateMessage([FromBody] FormMessage newMessage)
        {
            _repositoryMessages.SaveMessage(newMessage);
            return StatusCode(201);
        }
    }
}
