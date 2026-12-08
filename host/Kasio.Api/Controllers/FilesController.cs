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
        var storedKey = await storage.UploadAsync(key, memory.ToArray(), file.ContentType, ct);

        return Ok(new FileUploadResponse(storedKey, $"/api/files/{storedKey}"));
    }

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
