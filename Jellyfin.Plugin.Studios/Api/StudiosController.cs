using System.Reflection;
using Jellyfin.Database.Implementations.Entities;
using Jellyfin.Plugin.Studios.Configuration;
using Jellyfin.Plugin.Studios.Models;
using Jellyfin.Plugin.Studios.Studios;
using MediaBrowser.Controller.Dto;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Jellyfin.Plugin.Studios.Api;

/// <summary>
/// REST API exposing the configured studios and their matching movies/series,
/// plus the static web assets used by the home page section and studio pages.
/// </summary>
[ApiController]
[Route("Studios")]
public class StudiosController : ControllerBase
{
    private readonly ILibraryManager _libraryManager;
    private readonly IDtoService _dtoService;
    private readonly IUserManager _userManager;
    private readonly IAuthorizationContext _authorizationContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="StudiosController"/> class.
    /// </summary>
    /// <param name="libraryManager">Instance of the <see cref="ILibraryManager"/> interface.</param>
    /// <param name="dtoService">Instance of the <see cref="IDtoService"/> interface.</param>
    /// <param name="userManager">Instance of the <see cref="IUserManager"/> interface.</param>
    /// <param name="authorizationContext">Instance of the <see cref="IAuthorizationContext"/> interface.</param>
    public StudiosController(
        ILibraryManager libraryManager,
        IDtoService dtoService,
        IUserManager userManager,
        IAuthorizationContext authorizationContext)
    {
        _libraryManager = libraryManager;
        _dtoService = dtoService;
        _userManager = userManager;
        _authorizationContext = authorizationContext;
    }

    /// <summary>
    /// Gets the configured studio cards with the number of matching items.
    /// </summary>
    /// <returns>The list of studios.</returns>
    [HttpGet]
    [Authorize]
    [Produces("application/json")]
    public async Task<ActionResult<StudiosOverviewDto>> GetStudios()
    {
        var config = Plugin.Instance?.Configuration;
        if (config is null)
        {
            return StatusCode(StatusCodes.Status500InternalServerError);
        }

        var user = await GetCurrentUser().ConfigureAwait(false);
        var items = GetLibraryItems(user);

        var overview = new StudiosOverviewDto { Enabled = config.Enabled };
        foreach (var studio in config.Studios)
        {
            var matches = StudioService.GetMatchingItems(items, studio);
            var (movies, series) = StudioService.SplitMoviesAndSeries(matches);
            overview.Studios.Add(new StudioDto
            {
                Id = studio.GetStableId(),
                Name = studio.Name,
                LogoColor = studio.LogoColor,
                LogoText = studio.GetLogoText(),
                MovieCount = movies.Count,
                SeriesCount = series.Count
            });
        }

        return overview;
    }

    /// <summary>
    /// Gets one studio with its matching movies and series, separated.
    /// </summary>
    /// <param name="id">The stable identifier of the studio.</param>
    /// <returns>The studio details.</returns>
    [HttpGet("{id:guid}")]
    [Authorize]
    [Produces("application/json")]
    public async Task<ActionResult<StudioDetailsDto>> GetStudio(Guid id)
    {
        var config = Plugin.Instance?.Configuration;
        var studio = config?.Studios.FirstOrDefault(s => s.GetStableId() == id);
        if (studio is null)
        {
            return NotFound();
        }

        var user = await GetCurrentUser().ConfigureAwait(false);
        var items = GetLibraryItems(user);
        var matches = StudioService.GetMatchingItems(items, studio);
        var (movies, series) = StudioService.SplitMoviesAndSeries(matches);

        var dtoOptions = new DtoOptions(true);
        return new StudioDetailsDto
        {
            Id = studio.GetStableId(),
            Name = studio.Name,
            LogoColor = studio.LogoColor,
            LogoText = studio.GetLogoText(),
            Movies = movies.Select(m => _dtoService.GetBaseItemDto(m, dtoOptions, user)).ToList(),
            Series = series.Select(s => _dtoService.GetBaseItemDto(s, dtoOptions, user)).ToList()
        };
    }

    /// <summary>
    /// Serves the script injected into the web client to display the Studios
    /// section on the home page.
    /// </summary>
    /// <returns>The JavaScript file.</returns>
    [HttpGet("web/studios.js")]
    [AllowAnonymous]
    public ActionResult GetHomeScript() => EmbeddedFile("Jellyfin.Plugin.Studios.Web.studios-home.js", "application/javascript");

    /// <summary>
    /// Serves the script of the studio detail page.
    /// </summary>
    /// <returns>The JavaScript file.</returns>
    [HttpGet("web/studio-page.js")]
    [AllowAnonymous]
    public ActionResult GetPageScript() => EmbeddedFile("Jellyfin.Plugin.Studios.Web.studio-page.js", "application/javascript");

    /// <summary>
    /// Serves the studio detail page. The page authenticates with the token
    /// stored by the web client and loads the studio content from the API.
    /// </summary>
    /// <param name="id">The stable identifier of the studio.</param>
    /// <returns>The HTML page.</returns>
    [HttpGet("page/{id:guid}")]
    [AllowAnonymous]
    public ActionResult GetStudioPage(Guid id)
    {
        var html = EmbeddedText("Jellyfin.Plugin.Studios.Web.studio-page.html");
        return Content(html, "text/html; charset=utf-8");
    }

    private IReadOnlyList<BaseItem> GetLibraryItems(User? user)
    {
        var query = new InternalItemsQuery
        {
            IncludeItemTypes = StudioService.StudioItemTypes,
            Recursive = true,
            IsVirtualItem = false,
            User = user
        };
        return _libraryManager.GetItemsResult(query).Items;
    }

    private async Task<User?> GetCurrentUser()
    {
        var auth = await _authorizationContext.GetAuthorizationInfo(Request).ConfigureAwait(false);
        return auth.UserId == Guid.Empty ? null : _userManager.GetUserById(auth.UserId);
    }

    private static ActionResult EmbeddedFile(string resourceName, string contentType)
    {
        var assembly = Assembly.GetExecutingAssembly();
        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded resource '{resourceName}' not found.");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return new FileContentResult(memory.ToArray(), contentType);
    }

    private static string EmbeddedText(string resourceName)
    {
        var assembly = Assembly.GetExecutingAssembly();
        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded resource '{resourceName}' not found.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
