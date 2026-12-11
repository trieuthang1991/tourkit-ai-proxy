namespace TourkitAiProxy.Endpoints;

/// <summary>
/// Danh sách đuôi tệp được phép tải lên (chat inbox, hồ sơ visa).
///
/// BẢO MẬT (sự cố 2026-12-10): trước đây chat inbox lưu tệp với ĐUÔI DO NGƯỜI DÙNG ĐẶT (kể cả
/// .aspx/.config/.html/.svg) vào thư mục nằm trong site IIS, còn visa chỉ tin Content-Type do trình
/// duyệt khai. Quy tắc giờ: đuôi phải nằm trong danh sách trắng. Không có đuôi (ảnh dán từ clipboard
/// tên "blob") thì chỉ nhận khi MIME là ảnh/PDF, và đuôi lưu được suy ra từ MIME — không bao giờ lấy
/// nguyên văn từ tên tệp.
/// </summary>
internal static class UploadExtensionPolicy
{
    // Không có .svg/.html/.htm/.xml: mở trên cùng origin là chạy được script (stored XSS).
    public static readonly HashSet<string> ChatExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".gif", ".webp", ".heic", ".bmp",
        ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".txt", ".csv",
        ".zip", ".rar", ".7z",
        ".mp4", ".mov", ".mp3", ".m4a", ".ogg", ".wav", ".aac",
    };

    public static readonly HashSet<string> VisaExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".gif", ".pdf", ".docx", ".zip", ".rar",
    };

    /// <summary>
    /// Trả đuôi an toàn (chữ thường, có dấu chấm) để ghép vào tên lưu, hoặc null nếu phải từ chối.
    /// </summary>
    public static string? SafeExtension(string? fileName, string? contentType, HashSet<string> allowed)
    {
        var ext = Path.GetExtension(fileName ?? "");
        if (!string.IsNullOrEmpty(ext))
            return allowed.Contains(ext) ? ext.ToLowerInvariant() : null;

        var fromMime = (contentType ?? "").ToLowerInvariant() switch
        {
            "image/jpeg" or "image/jpg" => ".jpg",
            "image/png" => ".png",
            "image/gif" => ".gif",
            "image/webp" => ".webp",
            "application/pdf" => ".pdf",
            _ => null,
        };
        return fromMime != null && allowed.Contains(fromMime) ? fromMime : null;
    }
}
