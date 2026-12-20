using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;

namespace AvitoDesktop.Models;

/// <summary>Палитра приложения: акцент, мягкие градиенты карточек и аватаров.</summary>
public static class Palette
{
    public static readonly Color Ink = Color.Parse("#0E1117");
    public static readonly Color Muted = Color.Parse("#6B7280");
    public static readonly Color Line = Color.Parse("#ECEEF3");

    public static readonly IBrush Accent = Solid("#0B7FF0");
    public static readonly IBrush AccentSoft = Solid("#EAF4FF");

    public static readonly LinearGradientBrush AccentGradient = Gradient("#12A0FF", "#0066E8");
    public static readonly LinearGradientBrush AccentGradientHover = Gradient("#0090F5", "#0054C9");
    public static readonly LinearGradientBrush ProfileGradient = Gradient("#0B84F3", "#00C2C7");

    private static readonly Dictionary<string, (string From, string To, string Icon)> CategoryTones = new()
    {
        ["Электроника"] = ("#E8F2FF", "#D3E6FF", "#2A6FD6"),
        ["Авто"] = ("#E3F6FB", "#C9EAF4", "#0E7E9E"),
        ["Транспорт"] = ("#E7F8EC", "#D0EFDC", "#15854A"),
        ["Недвижимость"] = ("#FFF4E3", "#FFE5C4", "#B06A0E"),
        ["Работа"] = ("#EFEBFF", "#DFD7FE", "#6247D8"),
        ["Услуги"] = ("#E5F7F4", "#CCEFE8", "#0B8A78"),
        ["Дом и сад"] = ("#FFF0E9", "#FBDBC8", "#C05A2A"),
        ["Одежда и обувь"] = ("#FDECF4", "#FAD7E7", "#BE3A79"),
        ["Хобби и отдых"] = ("#EDF0FF", "#DBE0FD", "#4350C4"),
        ["Животные"] = ("#EBF9E9", "#D5F0D1", "#3B8C37"),
    };

    private static readonly Dictionary<string, IBrush> GradientCache = new();

    private static readonly (string From, string To)[] AvatarTones =
    {
        ("#5AC8FA", "#0B7FF0"),
        ("#FFB199", "#FF5E62"),
        ("#9AE6B4", "#22B573"),
        ("#C4B5FD", "#7C5CE0"),
        ("#FFD36E", "#F2994A"),
        ("#8ED5FF", "#3A7BD5"),
    };

    public static IBrush Solid(string hex) => new SolidColorBrush(Color.Parse(hex));

    public static LinearGradientBrush Gradient(string from, string to, double angleX = 0, double angleY = 0,
        double toX = 1, double toY = 1)
    {
        return new LinearGradientBrush
        {
            StartPoint = new RelativePoint(angleX, angleY, RelativeUnit.Relative),
            EndPoint = new RelativePoint(toX, toY, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse(from), 0),
                new GradientStop(Color.Parse(to), 1),
            },
        };
    }

    public static LinearGradientBrush CategoryBackground(string category)
    {
        var tone = CategoryTones.TryGetValue(category, out var t) ? t : ("#F2F4F7", "#E5E9EF", "#5A6573");
        string key = tone.Item1 + tone.Item2;
        if (!GradientCache.TryGetValue(key, out var brush))
        {
            brush = Gradient(tone.Item1, tone.Item2);
            GradientCache[key] = brush;
        }
        return (LinearGradientBrush)brush;
    }

    public static IBrush CategoryIcon(string category)
    {
        var tone = CategoryTones.TryGetValue(category, out var t) ? t : ("#F2F4F7", "#E5E9EF", "#5A6573");
        return Solid(tone.Item3);
    }

    /// <summary>Стабильный градиент аватара по имени собеседника.</summary>
    public static IBrush AvatarFor(string name)
    {
        int hash = 0;
        foreach (char c in name) hash = unchecked(hash * 31 + c);
        var tone = AvatarTones[Math.Abs(hash) % AvatarTones.Length];
        return Gradient(tone.From, tone.To);
    }
}