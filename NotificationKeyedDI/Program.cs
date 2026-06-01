using Microsoft.Extensions.DependencyInjection;
using NotificationKeyedDI.Interfaces;
using NotificationKeyedDI.Sender;
using NotificationKeyedDI.Services;

Console.WriteLine("Notification Center : ");


var services = new ServiceCollection();

services.AddKeyedTransient<IMessageSender,EmailSender>("email");
services.AddKeyedTransient<IMessageSender,SMSSender>("sms");
services.AddTransient<NotificationService>();

using var serviceProvider = services.BuildServiceProvider();

var notificationService = serviceProvider.GetRequiredService<NotificationService>();
notificationService.Send("Ahmed sent you +5 messages");