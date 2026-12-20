using System;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using AvitoDesktop.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvitoDesktop.Models;

/// <summary>Диалог с собеседником по конкретному объявлению.</summary>
public class Conversation : ObservableObject
{
    public int AdId { get; init; }
    public string AdTitle { get; init; } = "";
    public string? AdImageUrl { get; init; }
    public int OtherUserId { get; init; }
    public string OtherUserName { get; init; } = "";
    public DateTime LastMessageAt { get; set; } = DateTime.Now;

    private string _lastMessage = "";
    public string LastMessage
    {
        get => _lastMessage;
        set => SetProperty(ref _lastMessage, value);
    }

    private int _unread;
    public int Unread
    {
        get => _unread;
        set
        {
            if (SetProperty(ref _unread, value))
            {
                OnPropertyChanged(nameof(HasUnread));
                OnPropertyChanged(nameof(UnreadText));
            }
        }
    }

    private Bitmap? _adImage;
    public Bitmap? AdImage
    {
        get => _adImage;
        private set
        {
            if (SetProperty(ref _adImage, value))
            {
                OnPropertyChanged(nameof(HasAdImage));
                OnPropertyChanged(nameof(HasNoAdImage));
            }
        }
    }

    public bool HasAdImage => AdImage is not null;
    public bool HasNoAdImage => AdImage is null;
    public bool HasUnread => Unread > 0;
    public string UnreadText => Unread > 9 ? "9+" : Unread.ToString();
    public string OtherInitial => OtherUserName.Length > 0 ? OtherUserName[0].ToString().ToUpperInvariant() : "?";

    private IBrush? _avatarBrush;
    public IBrush AvatarBrush => _avatarBrush ??= Palette.AvatarFor(OtherUserName);
    public string LastTimeText => LastMessageAt.Date == DateTime.Today
        ? LastMessageAt.ToString("HH:mm")
        : LastMessageAt.ToString("dd.MM");

    public async Task LoadImageAsync() => AdImage = await ImageCache.GetAsync(AdImageUrl, 160);

    public void NotifyChanged()
    {
        OnPropertyChanged(nameof(LastTimeText));
        OnPropertyChanged(nameof(HasUnread));
        OnPropertyChanged(nameof(UnreadText));
    }
}
