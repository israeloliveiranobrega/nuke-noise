using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection.Emit;
using SkiaSharp;


namespace NukeNoise.Presentation;

public static class Program
{
    public static string Path = @"D:\Projetos\C Sharp\Disafios\Github\nuke-noise\Exports\noise.png";

    public static void Main(string[] args)
    {
        DrawImage(Noise.GerateNoiseMap(2552323));
    }

    public static void DrawCmdGrafh(int[][] noise)
    {
        for (int i = 0; i < noise.Length; i++)
        {
            for (int j = 0; j < noise[i].Length; j++)
            {
                int value = noise[i][j];

                WriteColoredBlock(value);
            }
            Console.WriteLine();
        }
    }

    public static void WriteColoredBlock(int level)
    {
        // Mapeia o nível para 0-255 (Escala de cinza)
        //int gray = (int)((double)level / maxLevel * 255);

        // \x1b[38;2;R;G;Bm -> 38 indica cor da fonte (Foreground)
        // \x1b[0m -> Reseta a cor para o padrão do console
        Console.Write($"\x1b[38;2;{level};{level};{level}m█\x1b[0m");
    }

    public static void DrawImage(int[][] noise)
    {
        SKBitmap bitmap = new(noise.Length + 1, noise.Length + 1);

        for (int y = 0; y < noise.Length; y++)
        {
            for (int x = 0; x < noise[y].Length; x++)
            {
                byte color = Convert.ToByte(noise[y][x]);

                //byte color;

                //if (noise[y][x] == 0)
                //{
                //    color = Convert.ToByte(0);
                //}
                //else
                //{
                //    color = Convert.ToByte(255);
                //}

                bitmap.SetPixel(x, y, new SKColor(color, color, color));
            }
        }
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        using var stream = File.OpenWrite(Path);
        data.SaveTo(stream);
    }
}