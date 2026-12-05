using MediaBrowser.Common.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Studios.Injection;

/// <summary>
/// Makes sure the home page script is loaded by the web client. When the
/// File Transformation plugin is installed the injection is registered with it
/// (non-destructive, applied at request time); otherwise index.html is
/// modified directly in a idempotent way.
/// </summary>
public class WebClientInjectionService : IHostedService
{
    private readonly IApplicationPaths _applicationPaths;
    private readonly ILogger<WebClientInjectionService> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="WebClientInjectionService"/> class.
    /// </summary>
    /// <param name="applicationPaths">Instance of the <see cref="IApplicationPaths"/> interface.</param>
    /// <param name="logger">Instance of the <see cref="ILogger{TCategoryName}"/> interface.</param>
    public WebClientInjectionService(IApplicationPaths applicationPaths, ILogger<WebClientInjectionService> logger)
    {
        _applicationPaths = applicationPaths;
        _logger = logger;
    }

    /// <inheritdoc />
    public Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            if (FileTransformationRegistrar.TryRegister(_logger))
            {
                _logger.LogInformation("Studios home section registered with the File Transformation plugin.");
            }
            else
            {
                InjectIntoIndexHtml();
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not inject the Studios home section script into the web client. The API and studio pages remain available.");
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private void InjectIntoIndexHtml()
    {
        var path = Path.Combine(_applicationPaths.WebPath, "index.html");
        if (!File.Exists(path))
        {
            _logger.LogWarning("Web client index.html not found at {Path}; the Studios home section will not be displayed.", path);
            return;
        }

        var html = File.ReadAllText(path);
        var updated = IndexHtmlTransformer.Inject(html);
        if (!string.Equals(html, updated, StringComparison.Ordinal))
        {
            File.WriteAllText(path, updated);
            _logger.LogInformation("Studios home section script injected into {Path}.", path);
        }
    }
}
