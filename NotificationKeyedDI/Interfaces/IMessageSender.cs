namespace NotificationKeyedDI.Interfaces;

public interface IMessageSender
{
    void Send(string message);
}