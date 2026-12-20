using System;
using Avalonia.Layout;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvitoDesktop.Models;

/// <summary>Одно сообщение в переписке.</summary>
public class Message : ObservableObject
{
    public int Id { get; init; }
    public int SenderId { get; init; }
    public string SenderName { get; init; } = "";
    public string Text { get; init; } = "";
    public DateTime SentAt { get; init; } = DateTime.Now;
    public bool IsMine { get; init; }
    public bool IsRead { get; init; }

    public string TimeText => SentAt.ToString("HH:mm");

    public HorizontalAlignment Alignment => IsMine ? HorizontalAlignment.Right : HorizontalAlignment.Left;
}
