using NotificationKeyedDI.Interfaces;

namespace NotificationKeyedDI.Sender;

public class EmailSender : IMessageSender
{
    public void Send(string message)
    {
        Console.WriteLine($"[Email]: {message}");
    }
}