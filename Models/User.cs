using System;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvitoDesktop.Models;

/// <summary>Текущий авторизованный пользователь.</summary>
public class User : ObservableObject
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string Email { get; init; } = "";
    public string Phone { get; init; } = "";
    public string Avatar { get; init; } = "";
    public DateTime RegisteredAt { get; init; } = DateTime.Now;
    public double Rating { get; init; }
    public int ReviewsCount { get; init; }

    public string Initial => Name.Length > 0 ? Name[0].ToString().ToUpperInvariant() : "?";
    public string RatingText => Rating.ToString("0.0", CultureInfo.InvariantCulture);
    public string MemberSinceText => $"На площадке с {RegisteredAt:MM.yyyy}";
}

/// <summary>Пункт выпадающего списка категорий (с учётом вложенности).</summary>
public class CategoryItem
{
    public int? Id { get; init; }
    public string Name { get; init; } = "";
    public string Display { get; init; } = "";
    public string Icon { get; init; } = "";
    public int AdsCount { get; init; }

    public override string ToString() => Display;
}

/// <summary>Вариант сортировки списка объявлений.</summary>
public class SortOption
{
    public string Key { get; init; } = "";
    public string Title { get; init; } = "";

    public override string ToString() => Title;
}

/// <summary>Файл фотографии, выбранный для нового объявления.</summary>
public class PhotoDraft
{
    public string Path { get; init; } = "";
    public string Name { get; init; } = "";
}
