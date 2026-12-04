using System.Data.SQLite;
using System.Drawing.Imaging;

namespace Home_Inventory_Manager
{
    /// <summary>
    /// Photos of inventory items, stored inside the database (InventoryImages table),
    /// so they're backed up and moved together with everything else.
    /// InventoryImages.ImageID holds the ID of the item the photo belongs to.
    /// Photos are shrunk to at most 1600 pixels and saved as JPEG to keep the database small.
    /// </summary>
    internal static class ItemPhotos
    {
        private const int MaxSide = 1600;
        private const long JpegQuality = 85;

        public const string FileFilter =
            "Pictures|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tif;*.tiff|All files|*.*";

        /// <summary>The photo IDs for one item, oldest first.</summary>
        public static List<long> GetPhotoIds(long itemId)
        {
            var ids = new List<long>();
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand(
                "SELECT ID FROM InventoryImages WHERE ImageID = @item ORDER BY ID", conn);
            cmd.Parameters.AddWithValue("@item", itemId);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
                ids.Add(dr.GetInt64(0));
            return ids;
        }

        /// <summary>Loads one photo. Returns null if it's missing or not a readable picture.</summary>
        public static Image? Load(long photoId)
        {
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand("SELECT Image FROM InventoryImages WHERE ID = @id", conn);
            cmd.Parameters.AddWithValue("@id", photoId);
            if (cmd.ExecuteScalar() is not byte[] bytes) return null;

            try
            {
                using var ms = new MemoryStream(bytes);
                using var img = Image.FromStream(ms);
                return new Bitmap(img);      // a copy, so the stream can be closed
            }
            catch (ArgumentException)
            {
                return null;
            }
        }

        /// <summary>Reads a picture file, shrinks it, and saves it for the item. Returns the new photo ID.</summary>
        public static long Add(long itemId, string filePath)
        {
            return AddJpeg(itemId, PrepareForSaving(filePath));
        }

        /// <summary>A small JPEG copy of a photo (at most maxSide pixels), or null. Used by the report.</summary>
        public static byte[]? Thumbnail(long photoId, int maxSide)
        {
            using var photo = Load(photoId);
            if (photo == null) return null;

            double scale = Math.Min(1.0, (double)maxSide / Math.Max(photo.Width, photo.Height));
            int w = Math.Max(1, (int)(photo.Width * scale)), h = Math.Max(1, (int)(photo.Height * scale));
            using var thumb = new Bitmap(w, h);
            using (var g = Graphics.FromImage(thumb))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(photo, 0, 0, w, h);
            }
            using var ms = new MemoryStream();
            thumb.Save(ms, ImageFormat.Jpeg);
            return ms.ToArray();
        }

        private static long AddJpeg(long itemId, byte[] jpeg)
        {
            using var conn = Database.Open();
            using var cmd = new SQLiteCommand(
                "INSERT INTO InventoryImages (ImageID, Image) VALUES (@item, @img); SELECT last_insert_rowid();", conn);
            cmd.Parameters.AddWithValue("@item", itemId);
            cmd.Parameters.Add("@img", System.Data.DbType.Binary).Value = jpeg;
            return Convert.ToInt64(cmd.ExecuteScalar());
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

        private static byte[] PrepareForSaving(string filePath)
        {
            using var original = Image.FromFile(filePath);
            FixRotation(original);

            // Work out the new size, keeping the shape the same.
            double scale = Math.Min(1.0, (double)MaxSide / Math.Max(original.Width, original.Height));
            int w = Math.Max(1, (int)Math.Round(original.Width * scale));
            int h = Math.Max(1, (int)Math.Round(original.Height * scale));

            using var resized = new Bitmap(w, h);
            using (var g = Graphics.FromImage(resized))
            {
                g.Clear(Color.White);    // transparent PNGs get a white background
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(original, 0, 0, w, h);
            }

            var jpegCodec = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
            using var options = new EncoderParameters(1);
            options.Param[0] = new EncoderParameter(Encoder.Quality, JpegQuality);

            using var ms = new MemoryStream();
            resized.Save(ms, jpegCodec, options);
            return ms.ToArray();
        }

        /// <summary>
        /// Phone photos are often stored sideways with a note saying "turn me".
        /// This turns the picture the right way up.
        /// </summary>
        private static void FixRotation(Image img)
        {
            const int OrientationTag = 0x0112;
            if (!img.PropertyIdList.Contains(OrientationTag)) return;

            var value = img.GetPropertyItem(OrientationTag)?.Value;
            if (value == null || value.Length == 0) return;

            RotateFlipType flip = value[0] switch
            {
                2 => RotateFlipType.RotateNoneFlipX,
                3 => RotateFlipType.Rotate180FlipNone,
                4 => RotateFlipType.Rotate180FlipX,
                5 => RotateFlipType.Rotate90FlipX,
                6 => RotateFlipType.Rotate90FlipNone,
                7 => RotateFlipType.Rotate270FlipX,
                8 => RotateFlipType.Rotate270FlipNone,
                _ => RotateFlipType.RotateNoneFlipNone,
            };
            if (flip != RotateFlipType.RotateNoneFlipNone)
                img.RotateFlip(flip);
        }
    }
}
