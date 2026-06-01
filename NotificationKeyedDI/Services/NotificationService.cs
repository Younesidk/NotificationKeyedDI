using Microsoft.Extensions.DependencyInjection;
using NotificationKeyedDI.Interfaces;

namespace NotificationKeyedDI.Services;

public class NotificationService
{
    private readonly IMessageSender _messageSender;

    public NotificationService([FromKeyedServices("email")] IMessageSender messageSender)
    {
        _messageSender = messageSender;
    }

    public void Send(string message)
    {
        _messageSender.Send(message);
    }
}