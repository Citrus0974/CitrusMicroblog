using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.Json;
using System.Linq;
using System.Text.Json;
namespace CitrusMicroblog.Models
{
    public class EFFormMessageRepository : IFormMessageRepository
    {
        private AppDbContext DbContext;
        public EFFormMessageRepository(AppDbContext dbContext)
        {
            DbContext = dbContext;
        }
        public IEnumerable<FormMessage> messages
        {
            get
            {
                return DbContext.Messages;
                //return DbContext.messages.Reverse().Take(100);
            }
        }

        public bool DeleteLastMessage()
        {
            FormMessage last = DbContext.Messages.OrderByDescending(r => r.FormMessageID).FirstOrDefault();
            if (last == null) return false;
            DbContext.Messages.Remove(last);
            DbContext.SaveChanges();
            return true;
        }

        public void SaveMessage(FormMessage message)
        {
            if(message.FormMessageID == 0)
            {
                DbContext.Messages.Add(message);
                DbContext.SaveChanges();
            } 
        }

        public FormMessage GetLastMessage()
        {
            return messages.Last();
        }

        public FormMessage GetMessage(int id)
        {
            return messages.Where(m => m.FormMessageID == id).FirstOrDefault();
        }


        bool IFormMessageRepository.UpdateMessage(FormMessage message)
        {
            if (message == null) return false;
            DbContext.Update(message);
            DbContext.SaveChanges();
            return true;
        }
    }
}
