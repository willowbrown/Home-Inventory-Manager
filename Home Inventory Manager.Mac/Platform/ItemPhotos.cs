using System.Data.SQLite;
using SkiaSharp;

namespace Home_Inventory_Manager
{
    /// <summary>
    /// Photos of inventory items, stored inside the database (InventoryImages table), exactly as the
    /// Windows app stores them: InventoryImages.ImageID is the item's ID, and each photo is a JPEG
    /// shrunk to at most 1600 pixels. This Mac version uses SkiaSharp instead of Windows' imaging.
    /// </summary>
    internal static class ItemPhotos
    {
        private const int MaxSide = 1600;
        private const int JpegQuality = 85;

        public static readonly string[] Patterns = ["*.jpg", "*.jpeg", "*.png", "*.heic", "*.bmp", "*.gif", "*.tif", "*.tiff", "*.webp"];

        /// <summary>The photo IDs for one item, oldest first.</summary>
        public static List<long> GetPhotoIds(long itemId)
        {
            var ids = new List<long>();
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand("SELECT ID FROM InventoryImages WHERE ImageID = @item ORDER BY ID", conn);
            cmd.Parameters.AddWithValue("@item", itemId);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) ids.Add(dr.GetInt64(0));
            return ids;
        }

        /// <summary>The stored picture file (usually JPEG), or null if it's missing.</summary>
        public static byte[]? LoadBytes(long photoId)
        {
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand("SELECT Image FROM InventoryImages WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@id", photoId);
            return cmd.ExecuteScalar() as byte[];
        }

        /// <summary>Reads a picture file, turns it upright, shrinks it and saves it for the item. Returns the new photo ID.</summary>
        public static long Add(long itemId, string filePath)
        {
            byte[] jpeg = Shrink(File.ReadAllBytes(filePath), MaxSide, JpegQuality, whiteBackground: true)
                ?? throw new InvalidOperationException(Path.GetFileName(filePath) + " isn't a picture this app can read.");

            using var conn = Database.Open();
            using var cmd = new SQLiteCommand(
                "INSERT INTO InventoryImages (ImageID, Image) VALUES (@item, @img); SELECT last_insert_rowid();", conn);
            cmd.Parameters.AddWithValue("@item", itemId);
            cmd.Parameters.Add("@img", System.Data.DbType.Binary).Value = jpeg;
            return Convert.ToInt64(cmd.ExecuteScalar());
        }

        /// <summary>A small JPEG copy of a photo (at most maxSide pixels), or null. Used by the report.</summary>
        public static byte[]? Thumbnail(long photoId, int maxSide)
        {
            byte[]? bytes = LoadBytes(photoId);
            return bytes == null ? null : Shrink(bytes, maxSide, 80, whiteBackground: true);
        }

        public static void Delete(long photoId)
        {
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand("DELETE FROM InventoryImages WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@id", photoId);
            cmd.ExecuteNonQuery();
        }

        /// <summary>Removes all photos of an item (used when the item itself is deleted).</summary>
        public static void DeleteAllForItem(SQLiteConnection conn, SQLiteTransaction tx, long itemId)
        {
            using var cmd = new SQLiteCommand("DELETE FROM InventoryImages WHERE ImageID = @item", conn, tx);
            cmd.Parameters.AddWithValue("@item", itemId);
            cmd.ExecuteNonQuery();
        }

        /// <summary>Decodes a picture, applies its "turn me" note (phone photos), shrinks it and returns a JPEG. Null if unreadable.</summary>
        private static byte[]? Shrink(byte[] data, int maxSide, int quality, bool whiteBackground)
        {
            using var codec = SKCodec.Create(new SKMemoryStream(data));
            if (codec == null) return null;
            using var decoded = SKBitmap.Decode(codec);
            if (decoded == null) return null;

            using var upright = Orient(decoded, codec.EncodedOrigin);
            double scale = Math.Min(1.0, (double)maxSide / Math.Max(upright.Width, upright.Height));
            int w = Math.Max(1, (int)Math.Round(upright.Width * scale));
            int h = Math.Max(1, (int)Math.Round(upright.Height * scale));

            using var surface = SKSurface.Create(new SKImageInfo(w, h, SKColorType.Rgba8888, SKAlphaType.Premul));
            var canvas = surface.Canvas;
            canvas.Clear(whiteBackground ? SKColors.White : SKColors.Transparent);   // transparent PNGs get a white background
            using var paint = new SKPaint { FilterQuality = SKFilterQuality.High, IsAntialias = true };
            canvas.DrawBitmap(upright, new SKRect(0, 0, w, h), paint);
            using var image = surface.Snapshot();
            using var encoded = image.Encode(SKEncodedImageFormat.Jpeg, quality);
            return encoded.ToArray();
        }

        private static SKBitmap Orient(SKBitmap src, SKEncodedOrigin origin)
        {
            if (origin == SKEncodedOrigin.TopLeft) return src.Copy();
            bool swap = origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom;
            var result = new SKBitmap(swap ? src.Height : src.Width, swap ? src.Width : src.Height);
            using var canvas = new SKCanvas(result);
            int w = result.Width, h = result.Height;
            switch (origin)
            {
                case SKEncodedOrigin.TopRight: canvas.Translate(w, 0); canvas.Scale(-1, 1); break;
                case SKEncodedOrigin.BottomRight: canvas.Translate(w, h); canvas.RotateDegrees(180); break;
                case SKEncodedOrigin.BottomLeft: canvas.Translate(0, h); canvas.Scale(1, -1); break;
                case SKEncodedOrigin.LeftTop: canvas.Scale(-1, 1); canvas.RotateDegrees(90); break;
                case SKEncodedOrigin.RightTop: canvas.Translate(w, 0); canvas.RotateDegrees(90); break;
                case SKEncodedOrigin.RightBottom: canvas.Translate(w, h); canvas.Scale(1, -1); canvas.RotateDegrees(90); break;
                case SKEncodedOrigin.LeftBottom: canvas.Translate(0, h); canvas.RotateDegrees(270); break;
            }
            canvas.DrawBitmap(src, 0, 0);
            return result;
        }
    }
}
