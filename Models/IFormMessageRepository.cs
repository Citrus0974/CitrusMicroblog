namespace CitrusMicroblog.Models
{
    public interface IFormMessageRepository
    {
        IEnumerable<FormMessage> messages { get; }
        void SaveMessage(FormMessage message);

        bool DeleteLastMessage();

        FormMessage GetLastMessage();

        FormMessage GetMessage(int id);

        bool UpdateMessage(FormMessage message);
    }
}
