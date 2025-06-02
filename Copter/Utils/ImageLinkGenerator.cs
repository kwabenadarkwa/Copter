using System;
using System.Collections.Generic;
using System.Linq;

namespace Copter.Utils;


public static class ImageLinkGenerator
{
    private const string BaseUrl = "https://api.dicebear.com/9.x/bottts/svg";

    private static readonly string[] BaseColors =
    [
        "00acc1", "1e88e5", "5e35b1", "6d4c41", "7cb342", "8e24aa", "039be5",
        "43a047", "546e7a", "00897b", "3949ab", "757575", "c0ca33", "d81b60",
        "e53935", "f4511e", "fb8c00", "fdd835", "ffb300"
    ];

    private static readonly string[] Eyes =
    [
        "bulging", "dizzy", "eva", "frame1", "frame2", "glow", "happy",
        "hearts", "robocop", "round", "roundFrame01", "roundFrame02",
        "sensor", "shade01"
    ];

    private static readonly string[] Faces =
    [
        "round01", "round02", "square01", "square02", "square03", "square04"
    ];

    private static readonly string[] Mouths =
    [
        "bite", "diagram", "grill01", "grill02", "grill03", "smile01",
        "smile02", "square01", "square02"
    ];

    private static readonly string[] Sides =
    [
        "antenna01", "antenna02", "cables01", "cables02", "round",
        "square", "squareAssymetric"
    ];

    private static readonly string[] Textures =
    [
        "camo01", "camo02", "circuits", "dirty01", "dirty02",
        "dots", "grunge01", "grunge02"
    ];

    private static readonly string[] Tops =
    [
        "antenna", "antennaCrooked", "bulb01", "glowingBulb01",
        "glowingBulb02", "horns", "lights", "pyramid", "radar"
    ];

    private static readonly string[] SeedNames =
    [
        "Felix", "Aneka", "Bot", "Robbie", "Sparky", "Pixel", "Cog", "Bolt",
        "Circuit", "Gizmo", "Gear", "Cipher", "Binary", "Data", "Byte", "Widget",
        "Gadget", "Servo", "Neural", "Quantum", "Logic", "Cyber", "Digital", "Nano"
    ];

    private static readonly Random Random = new Random();

    /// <summary>
    /// Generates a random avatar URL using the DiceBear Bottts style
    /// </summary>
    /// <returns>A URL string for a random bot avatar</returns>
    /// 
    public static string GenerateRandomAvatarUrl()
    {
        const int maxProbability = 100;
        var parameters = new Dictionary<string, string>
        {
            { "seed", GenerateRandomSeed() },
            { "baseColor", GetRandomArrayItem(BaseColors) },
            { "eyes", GetRandomArrayItem(Eyes) },
            { "face", GetRandomArrayItem(Faces) }
        };

        if (Random.Next(maxProbability) < maxProbability - 20)
        {
            parameters.Add("mouth", GetRandomArrayItem(Mouths));
        }
        else
        {
            parameters.Add("mouthProbability", "0");
        }

        if (Random.Next(maxProbability) < maxProbability - 30)
        {
            parameters.Add("sides", GetRandomArrayItem(Sides));
        }
        else
        {
            parameters.Add("sidesProbability", "0");
        }

        if (Random.Next(maxProbability) < maxProbability - 20)
        {
            parameters.Add("texture", GetRandomArrayItem(Textures));
        }
        else
        {
            parameters.Add("textureProbability", "0");
        }

        if (Random.Next(maxProbability) < maxProbability - 10)
        {
            parameters.Add("top", GetRandomArrayItem(Tops));
        }
        else
        {
            parameters.Add("topProbability", "0");
        }

        return $"{BaseUrl}?{string.Join("&", parameters.Select(p => $"{p.Key}={p.Value}"))}";
    }


    private static string GenerateRandomSeed()
    {
        const int maxProbability = 100;
        if (Random.Next(maxProbability) < maxProbability - 50)
        {
            return GetRandomArrayItem(SeedNames);
        }

        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        var length = Random.Next(5, 12);

        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[Random.Next(s.Length)]).ToArray());
    }


    private static string GetRandomArrayItem(string[] array)
    {
        return array[Random.Next(array.Length)];
    }
}