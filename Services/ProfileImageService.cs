using System.IO;
using System.Buffers.Binary;

namespace тапсырма_6.Services;

public class ProfileImageService(IWebHostEnvironment environment)
{
    private const long MaximumFileSize = 2 * 1024 * 1024;
    private const ulong MaximumImagePixels = 40_000_000;
    private static readonly byte[] PngSignature = [137, 80, 78, 71, 13, 10, 26, 10];
    private static readonly byte[] PngHeader = [0, 0, 0, 13, 73, 72, 68, 82];
    private static readonly byte[] PngEnd = [0, 0, 0, 0, 73, 69, 78, 68, 174, 66, 96, 130];
    private readonly string _uploadDirectory = Path.Combine(environment.WebRootPath, "uploads");

    public async Task<string> SaveAsync(IFormFile file)
    {
        if (file.Length == 0 || file.Length > MaximumFileSize)
        {
            throw new InvalidDataException("Сурет бос болмауы және көлемі 2 МБ-тан аспауы керек.");
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var isJpeg = (extension is ".jpg" or ".jpeg") &&
            file.ContentType.Equals("image/jpeg", StringComparison.OrdinalIgnoreCase);
        var isPng = extension == ".png" && file.ContentType.Equals("image/png", StringComparison.OrdinalIgnoreCase);
        if (!isJpeg && !isPng)
        {
            throw new InvalidDataException("Тек JPG, JPEG немесе PNG форматындағы суретті жүктеңіз.");
        }

        await using var input = file.OpenReadStream();
        var header = new byte[8];
        var bytesRead = await input.ReadAsync(header);
        var validSignature = isJpeg
            ? bytesRead >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF &&
                file.Length >= 4 && await MatchesAtAsync(input, file.Length - 2, [0xFF, 0xD9])
            : bytesRead == PngSignature.Length && header.SequenceEqual(PngSignature);

        if (validSignature && isPng)
        {
            validSignature = file.Length >= 45 &&
                await MatchesAtAsync(input, 8, PngHeader) &&
                await MatchesAtAsync(input, file.Length - PngEnd.Length, PngEnd);

            if (validSignature)
            {
                var dimensions = new byte[8];
                validSignature = await ReadAtAsync(input, 16, dimensions);
                if (validSignature)
                {
                    var width = BinaryPrimitives.ReadUInt32BigEndian(dimensions.AsSpan(0, 4));
                    var height = BinaryPrimitives.ReadUInt32BigEndian(dimensions.AsSpan(4, 4));
                    validSignature = width > 0 && height > 0 && (ulong)width * height <= MaximumImagePixels;
                }
            }
        }

        if (!validSignature)
        {
            throw new InvalidDataException("Файл жарамды JPG немесе PNG суреті емес, не оның пішімі кеңейтіміне сәйкес келмейді.");
        }

        Directory.CreateDirectory(_uploadDirectory);
        var fileName = $"{Guid.NewGuid():N}{(isJpeg ? ".jpg" : ".png")}";
        var relativePath = $"uploads/{fileName}";
        input.Position = 0;
        await using var output = new FileStream(
            Path.Combine(_uploadDirectory, fileName),
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None);
        await input.CopyToAsync(output);
        return relativePath;
    }

    private static async Task<bool> MatchesAtAsync(Stream stream, long position, byte[] expected)
    {
        var actual = new byte[expected.Length];
        return await ReadAtAsync(stream, position, actual) && actual.SequenceEqual(expected);
    }

    private static async Task<bool> ReadAtAsync(Stream stream, long position, byte[] buffer)
    {
        stream.Position = position;
        var totalRead = 0;
        while (totalRead < buffer.Length)
        {
            var read = await stream.ReadAsync(buffer.AsMemory(totalRead));
            if (read == 0)
            {
                return false;
            }

            totalRead += read;
        }

        return true;
    }

    public void Delete(string relativePath)
    {
        var fileName = Path.GetFileName(relativePath);
        if (!string.Equals(Path.GetDirectoryName(relativePath)?.Replace('\\', '/'), "uploads", StringComparison.Ordinal))
        {
            return;
        }

        var path = Path.Combine(_uploadDirectory, fileName);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
