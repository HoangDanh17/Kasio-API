using Kasio.Application.Common.Interfaces;
using Kasio.Contracts.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kasio.Api.Controllers;

[Route("api/files")]
public sealed class FilesController(IFileStorage storage) : ApiController
{
    private const long MaxBytes = 8 * 1024 * 1024;

    [HttpPost]
    [Authorize]
    [RequestSizeLimit(MaxBytes)]
    public async Task<IActionResult> Upload(IFormFile file, CancellationToken ct)
    {
        if (CurrentUserId is null)
            return Unauthorized();

        if (file.Length is <= 0 or > MaxBytes)
            return BadRequest(new { detail = "Ảnh phải nhỏ hơn 8 MB." });

        if (!file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { detail = "Chỉ chấp nhận file ảnh." });

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (extension is not (".png" or ".jpg" or ".jpeg" or ".webp" or ".gif"))
            return BadRequest(new { detail = "Định dạng ảnh không hỗ trợ." });

        var key = $"uploads/{DateTime.UtcNow:yyyy/MM}/{Guid.NewGuid():N}{extension}";

        await using var stream = file.OpenReadStream();
        using var memory = new MemoryStream();
        await stream.CopyToAsync(memory, ct);
        var content = memory.ToArray();

        if (!HasSupportedImageSignature(content))
            return BadRequest(new { detail = "Nội dung file không phải ảnh JPEG/PNG/WebP/GIF hợp lệ." });

        var storedKey = await storage.UploadAsync(key, content, file.ContentType, ct);

        return Ok(new FileUploadResponse(storedKey, $"/api/files/{storedKey}"));
    }

    private static bool HasSupportedImageSignature(byte[] content) =>
        content.Length >= 12
        && ((content[0] == 0xFF && content[1] == 0xD8 && content[2] == 0xFF)
            || (content[0] == 0x89 && content[1] == 0x50 && content[2] == 0x4E && content[3] == 0x47
                && content[4] == 0x0D && content[5] == 0x0A && content[6] == 0x1A && content[7] == 0x0A)
            || (content[0] == (byte)'R' && content[1] == (byte)'I' && content[2] == (byte)'F'
                && content[3] == (byte)'F' && content[8] == (byte)'W' && content[9] == (byte)'E'
                && content[10] == (byte)'B' && content[11] == (byte)'P')
            || (content[0] == (byte)'G' && content[1] == (byte)'I' && content[2] == (byte)'F'
                && content[3] == (byte)'8'
                && (content[4] == (byte)'7' || content[4] == (byte)'9')
                && content[5] == (byte)'a'));

    [HttpGet("{**key}")]
    [AllowAnonymous]
    public async Task<IActionResult> Get(string key, CancellationToken ct)
    {
        var file = await storage.DownloadAsync(key, ct);

        if (file is null)
            return NotFound();

        return File(file.Content, file.ContentType);
    }
}
