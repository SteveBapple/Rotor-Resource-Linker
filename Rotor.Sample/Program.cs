#pragma warning disable CA1416

using System.Drawing;
using System.Linker;
using System.Text;

Console.WriteLine("Lorem.txt");
Console.WriteLine(Encoding.UTF8.GetString(Resources.Lorem));
Console.WriteLine();

Console.WriteLine("People.json");
Console.WriteLine(Encoding.UTF8.GetString(Resources.People));
Console.WriteLine();

Console.WriteLine("Image.bmp");
using MemoryStream ms = new (Resources.Image);
Bitmap bitmap = new (ms);
for (int y = 0; y < bitmap.Height; ++y)
{
    for (int x = 0; x < bitmap.Width; ++x)
    {
        Color pixel = bitmap.GetPixel(x, y);
        Console.Write($"R{pixel.R:000}:G{pixel.G:000}:B{pixel.B:000}\t"); 
    }
    Console.WriteLine();
}
