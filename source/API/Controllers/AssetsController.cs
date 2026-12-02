using System.IO;
using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Shoko.Plugin.MylistSync.API.Controllers;

/// <summary>
/// Serves the plugin's page, compiled into the assembly as an embedded
/// resource under <c>Shoko.Plugin.MylistSync.Assets</c>. The page holds no
/// data of its own: it calls the server's APIv3 MyList routes with the
/// viewer's own API key, so serving it needs no authentication.
/// </summary>
[AllowAnonymous]
[ApiController]
[Route("/api/plugin/MylistSync/Assets")]
public class AssetsController : ControllerBase
{
    private static readonly Assembly _assembly = typeof(AssetsController).Assembly;

    private const string ResourcePrefix = "Shoko.Plugin.MylistSync.Assets.";

    /// <summary>
    /// Serves an embedded asset. A path without an extension is the page of
    /// that name.
    /// </summary>
    /// <param name="path">
    ///   The embedded asset path.
    /// </param>
    /// <returns>
    ///   The asset file.
    /// </returns>
    [HttpGet("{*path}")]
    public IActionResult GetAsset([FromRoute] string? path = null)
    {
        var resourceName = (path ?? string.Empty).Replace('/', '.');
        var ext = Path.GetExtension(resourceName);

        var stream = _assembly.GetManifestResourceStream(ResourcePrefix + resourceName);
        if (stream is null)
        {
            stream = _assembly.GetManifestResourceStream(ResourcePrefix + resourceName + ".html");
            ext = ".html";
            if (stream is null)
                return NotFound();
        }

        return File(stream, GetContentType(ext));
    }

    private static string GetContentType(string ext)
        => ext switch
        {
            ".html" or ".htm" => "text/html",
            ".css" => "text/css",
            ".js" => "application/javascript",
            ".png" => "image/png",
            ".svg" => "image/svg+xml",
            _ => "application/octet-stream",
        };
}
