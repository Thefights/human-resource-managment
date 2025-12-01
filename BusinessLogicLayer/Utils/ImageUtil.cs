using System.Text.Json;
using BusinessLogicLayer.Commons;
using Microsoft.AspNetCore.Http;

namespace BusinessLogicLayer.Utils
{
    public static class ImageUtil
    {
        public static async Task<string?> SaveImageAsync(AppConfiguration configuration, IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return null;

            var imageName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

            string base64Image;
            using (var ms = new MemoryStream())
            {
                await file.CopyToAsync(ms);
                var fileBytes = ms.ToArray();
                base64Image = Convert.ToBase64String(fileBytes);
            }

            var content = new MultipartFormDataContent
            {
                { new StringContent(configuration.ImgBBConfig.ApiKey), "key" },
                { new StringContent(base64Image), "image" },
                { new StringContent(imageName), "name" }
            };

            using var httpClient = new HttpClient();
            var response = await httpClient.PostAsync("https://api.imgbb.com/1/upload", content);
            var result = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(result);
            var root = doc.RootElement;

            if (root.TryGetProperty("data", out var data) && data.TryGetProperty("url", out var url))
            {
                return url.GetString();
            }

            return null;
        }
    }
}
