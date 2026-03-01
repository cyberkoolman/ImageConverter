using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using ImageMagick;

Console.WriteLine("=== WebP/HEIC to JPG Converter ===");
Console.Write("Enter image directory path: ");
string? directoryPath = Console.ReadLine();

if (string.IsNullOrWhiteSpace(directoryPath))
{
    Console.WriteLine("Error: Directory path cannot be empty.");
    return;
}

if (!Directory.Exists(directoryPath))
{
    Console.WriteLine($"Error: Directory '{directoryPath}' does not exist.");
    return;
}

string[] webpFiles = Directory.GetFiles(directoryPath, "*.webp");
string[] heicFiles = Directory.GetFiles(directoryPath, "*.heic");

int totalFiles = webpFiles.Length + heicFiles.Length;

if (totalFiles == 0)
{
    Console.WriteLine("No .webp or .heic files found in the directory.");
    return;
}

Console.WriteLine($"Found {webpFiles.Length} .webp and {heicFiles.Length} .heic file(s). Converting...");

int successCount = 0;
int failCount = 0;

foreach (string webpFile in webpFiles)
{
    string jpgFile = Path.ChangeExtension(webpFile, ".jpg");
    try
    {
        using var image = Image.Load(webpFile);
        image.Save(jpgFile, new JpegEncoder { Quality = 90 });
        Console.WriteLine($"Converted: {Path.GetFileName(webpFile)} -> {Path.GetFileName(jpgFile)}");
        successCount++;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Failed: {Path.GetFileName(webpFile)} - {ex.Message}");
        failCount++;
    }
}

foreach (string heicFile in heicFiles)
{
    string jpgFile = Path.ChangeExtension(heicFile, ".jpg");
    try
    {
        using var image = new MagickImage(heicFile);
        image.Format = MagickFormat.Jpeg;
        image.Quality = 90;
        image.Write(jpgFile);
        Console.WriteLine($"Converted: {Path.GetFileName(heicFile)} -> {Path.GetFileName(jpgFile)}");
        successCount++;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Failed: {Path.GetFileName(heicFile)} - {ex.Message}");
        failCount++;
    }
}

Console.WriteLine($"\nConversion complete. Success: {successCount}, Failed: {failCount}");
