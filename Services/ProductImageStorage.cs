using Microsoft.AspNetCore.Components.Forms;

namespace YumBlazor.Services
{
    public sealed record SavedProductImage(string Url, string Path);

    public sealed class InvalidProductImageException(string message) : Exception(message);

    public sealed class ProductImageStorage(IWebHostEnvironment environment, ILogger<ProductImageStorage> logger)
    {
        public const long MaxImageSize = 5 * 1024 * 1024;

        public async Task<SavedProductImage> SaveAsync(IBrowserFile file)
        {
            var extension = Path.GetExtension(file.Name).ToLowerInvariant();
            var expectedContentType = extension switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                _ => null
            };

            if (expectedContentType is null || !string.Equals(file.ContentType, expectedContentType, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidProductImageException("Choose a valid PNG, JPEG, GIF or WebP image.");
            }

            if (file.Size > MaxImageSize)
            {
                throw new InvalidProductImageException("The image must not exceed 5 MB.");
            }

            await using var input = file.OpenReadStream(MaxImageSize);
            using var imageData = new MemoryStream();
            await input.CopyToAsync(imageData);
            var imageBytes = imageData.ToArray();

            if (!HasValidImageSignature(imageBytes, extension))
            {
                throw new InvalidProductImageException("The selected file is not a valid image of the specified format.");
            }

            var webRootPath = environment.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                throw new InvalidOperationException("The web root directory is not configured.");
            }

            var imageDirectory = Path.Combine(webRootPath, "images", "Product");
            Directory.CreateDirectory(imageDirectory);
            var fileName = $"{Guid.NewGuid():N}{extension}";
            var path = Path.Combine(imageDirectory, fileName);

            var writeCompleted = false;
            try
            {
                await File.WriteAllBytesAsync(path, imageBytes);
                writeCompleted = true;
            }
            finally
            {
                if (!writeCompleted)
                {
                    Delete(path);
                }
            }

            return new SavedProductImage($"/images/Product/{fileName}", path);
        }

        public void DeleteManagedImage(string? imageUrl)
        {
            const string imageUrlPrefix = "/images/Product/";
            if (string.IsNullOrWhiteSpace(imageUrl) || !imageUrl.StartsWith(imageUrlPrefix, StringComparison.Ordinal))
            {
                return;
            }

            var fileName = imageUrl[imageUrlPrefix.Length..];
            var extension = Path.GetExtension(fileName);
            if (fileName != Path.GetFileName(fileName)
                || !Guid.TryParseExact(Path.GetFileNameWithoutExtension(fileName), "N", out _)
                || extension is not (".png" or ".jpg" or ".jpeg" or ".gif" or ".webp"))
            {
                return;
            }

            var webRootPath = environment.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRootPath))
            {
                throw new InvalidOperationException("The web root directory is not configured.");
            }

            Delete(Path.Combine(webRootPath, "images", "Product", fileName));
        }

        public void Delete(string? path)
        {
            if (path is null || !File.Exists(path))
            {
                return;
            }

            try
            {
                File.Delete(path);
            }
            catch (IOException exception)
            {
                logger.LogError(exception, "Unable to remove product image at {ImagePath}.", path);
            }
            catch (UnauthorizedAccessException exception)
            {
                logger.LogError(exception, "Access denied while removing product image at {ImagePath}.", path);
            }
        }

        private static bool HasValidImageSignature(byte[] bytes, string extension) => extension switch
        {
            ".png" => bytes.Length >= 8 && bytes.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }),
            ".jpg" or ".jpeg" => bytes.Length >= 3 && bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF,
            ".gif" => bytes.Length >= 6 && (System.Text.Encoding.ASCII.GetString(bytes, 0, 6) is "GIF87a" or "GIF89a"),
            ".webp" => bytes.Length >= 12 && System.Text.Encoding.ASCII.GetString(bytes, 0, 4) == "RIFF" && System.Text.Encoding.ASCII.GetString(bytes, 8, 4) == "WEBP",
            _ => false
        };
    }
}
