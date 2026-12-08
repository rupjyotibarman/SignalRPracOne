using RealTimeNotificationDemo.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();

var app = builder.Build();

app.MapHub<NotificationHub>(
    "/notificationhub");

app.MapDefaultControllerRoute();

app.Run();