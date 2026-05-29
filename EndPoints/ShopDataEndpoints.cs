using System.Text;

namespace ServerDB_Completed.EndPoints
{
    public static class ShopDataEndpoints
    {
        public static void MapShopDataEndpoints(this WebApplication app)
        {
            app.MapGet("/api/shop-data", async (IWebHostEnvironment env) =>
            {
                var filePath = Path.Combine(env.WebRootPath, "data", "shopData.json");

                if (!File.Exists(filePath))
                {
                    return Results.NotFound("Файл shopData.json не знайдено");
                }

                var bytes = await File.ReadAllBytesAsync(filePath);

                return Results.File(
                    bytes,
                    contentType: "application/json; charset=utf-8"
                );
            });
        }
    }
}
