using NotificationKeyedDI.Interfaces;

namespace NotificationKeyedDI.Sender;

public class SMSSender : IMessageSender
{
    public void Send(string message)
    {
        Console.WriteLine($"[SMS]: {message}");
    }
}