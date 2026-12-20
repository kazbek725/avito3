using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Threading.Tasks;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using AvitoDesktop.Services;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvitoDesktop.Models;

/// <summary>Объявление в списке и в карточке товара.</summary>
public class Ad : ObservableObject
{
    public int Id { get; init; }
    public string Title { get; init; } = "";
    public string Description { get; init; } = "";
    public decimal Price { get; init; }
    public string City { get; init; } = "";
    public int CategoryId { get; init; }
    public string CategoryName { get; init; } = "";
    public string Status { get; init; } = "active";
    public DateTime CreatedAt { get; init; } = DateTime.Now;
    public int Views { get; init; }

    public int SellerId { get; init; }
    public string SellerName { get; init; } = "";
    public double SellerRating { get; init; }
    public int SellerReviews { get; init; }
    public int SellerAdsCount { get; init; }
    public string SellerPhone { get; set; } = "";
    public bool IsMine { get; init; }

    public string? MainImageUrl { get; init; }
    public int ImagesCount { get; init; }

    public ObservableCollection<AdImage> Images { get; } = new();
    public ObservableCollection<AdAttribute> Attributes { get; } = new();

    private bool _isFavorite;
    public bool IsFavorite
    {
        get => _isFavorite;
        set => SetProperty(ref _isFavorite, value);
    }

    private bool _phoneRevealed;
    public bool PhoneRevealed
    {
        get => _phoneRevealed;
        set
        {
            if (SetProperty(ref _phoneRevealed, value))
                OnPropertyChanged(nameof(PhoneButtonText));
        }
    }

    private Bitmap? _mainImage;
    public Bitmap? MainImage
    {
        get => _mainImage;
        private set
        {
            if (SetProperty(ref _mainImage, value))
            {
                OnPropertyChanged(nameof(HasImage));
                OnPropertyChanged(nameof(HasNoImage));
            }
        }
    }

    public bool HasImage => MainImage is not null;
    public bool HasNoImage => MainImage is null;
    public bool HasAttributes => Attributes.Count > 0;
    public bool HasPhone => !string.IsNullOrWhiteSpace(SellerPhone);
    public bool HasSeveralImages => ImagesCount > 1;
    public bool IsActive => Status == "active";
    public bool IsSold => Status == "sold";
    public bool IsArchived => Status == "archived";

    private IBrush? _avatarBrush;
    public IBrush AvatarBrush => _avatarBrush ??= Palette.AvatarFor(SellerName);

    public string PriceText => Price.ToString("N0", CultureInfo.GetCultureInfo("ru-RU")) + " ₽";
    public string SellerInitial => SellerName.Length > 0 ? SellerName[0].ToString().ToUpperInvariant() : "?";
    public string RatingText => SellerRating.ToString("0.0", CultureInfo.InvariantCulture);
    public string ReviewsText => $"отзывов: {SellerReviews}";
    public string SellerAdsText => $"объявлений: {SellerAdsCount}";
    public string PhotosText => ImagesCount.ToString();
    public string ViewsText => $"{Views} просмотров";
    public string PhoneButtonText => PhoneRevealed ? SellerPhone : "Показать телефон";
    public string CategoryIcon => CategoryName switch
    {
        "Телефоны" or "Ноутбуки" or "Игры и приставки" or "Электроника" => "📱",
        "Легковые автомобили" or "Запчасти" or "Авто" => "🚗",
        "Велосипеды" or "Мотоциклы" or "Транспорт" => "🚲",
        "Квартиры" or "Дома" or "Недвижимость" => "🏠",
        "Работа" => "💼",
        "Услуги" => "🔧",
        "Мебель" or "Техника для дома" or "Дом и сад" => "🛋️",
        "Одежда и обувь" => "👕",
        "Книги" or "Спорт и туризм" or "Хобби и отдых" => "📚",
        "Животные" => "🐾",
        _ => "📦",
    };

    public string StatusText => Status switch
    {
        "sold" => "Продано",
        "archived" => "В архиве",
        _ => "Активно",
    };

    /// <summary>«только что», «5 мин назад», «2 ч назад»...</summary>
    public string TimeAgo
    {
        get
        {
            TimeSpan d = DateTime.Now - CreatedAt;
            if (d.TotalMinutes < 1) return "только что";
            if (d.TotalMinutes < 60) return $"{(int)d.TotalMinutes} мин назад";
            if (d.TotalHours < 24) return $"{(int)d.TotalHours} ч назад";
            if (d.TotalDays < 7) return $"{(int)d.TotalDays} дн назад";
            return CreatedAt.ToString("dd.MM.yyyy");
        }
    }

    /// <summary>Загружает главное фото и галерею (для карточки товара).</summary>
    public async Task LoadImagesAsync()
    {
        if (MainImageUrl is not null)
            MainImage = await ImageCache.GetAsync(MainImageUrl, 480);

        foreach (AdImage image in Images)
            await image.LoadAsync(1200);
    }
}

/// <summary>Фотография объявления.</summary>
public class AdImage : ObservableObject
{
    public int Id { get; init; }
    public string Url { get; init; } = "";
    public int SortOrder { get; init; }

    private Bitmap? _bitmap;
    public Bitmap? Bitmap
    {
        get => _bitmap;
        private set
        {
            if (SetProperty(ref _bitmap, value))
                OnPropertyChanged(nameof(HasBitmap));
        }
    }

    private bool _isSelected;
    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }

    public bool HasBitmap => Bitmap is not null;

    public async Task LoadAsync(int decodeWidth) => Bitmap = await ImageCache.GetAsync(Url, decodeWidth);
}

/// <summary>Характеристика товара: ключ — значение.</summary>
public class AdAttribute
{
    public string Key { get; init; } = "";
    public string Value { get; init; } = "";
}
