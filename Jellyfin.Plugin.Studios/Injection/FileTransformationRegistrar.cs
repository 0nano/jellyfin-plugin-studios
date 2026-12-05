using System.Reflection;
using System.Runtime.Loader;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.Studios.Injection;

/// <summary>
/// Registers the index.html injection with the File Transformation plugin of
/// IAmParadox27 when it is installed, using reflection so that this plugin has
/// no compile-time dependency on it.
/// </summary>
public static class FileTransformationRegistrar
{
    /// <summary>
    /// The identifier of this transformation registration.
    /// </summary>
    public static readonly Guid TransformationId = Guid.Parse("7c1f9a2e-3b5d-4e6f-9a1b-2c3d4e5f6a7b");

    private const string FileTransformationAssemblyName = "Jellyfin.Plugin.FileTransformation";
    private const string PluginInterfaceTypeName = "Jellyfin.Plugin.FileTransformation.PluginInterface";

    /// <summary>
    /// Attempts to register the script injection with the File Transformation
    /// plugin. The transformation is applied at request time, so it composes
    /// with any other transformation registered on index.html.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <returns>True when the registration succeeded.</returns>
    public static bool TryRegister(ILogger logger)
    {
        try
        {
            var assemblies = AssemblyLoadContext.All.SelectMany(context => context.Assemblies).ToList();
            var fileTransformation = assemblies.FirstOrDefault(a => a.GetName().Name == FileTransformationAssemblyName);
            var newtonsoft = assemblies.FirstOrDefault(a => a.GetName().Name == "Newtonsoft.Json");
            if (fileTransformation is null || newtonsoft is null)
            {
                return false;
            }

            var interfaceType = fileTransformation.GetType(PluginInterfaceTypeName);
            var registerMethod = interfaceType?.GetMethod("RegisterTransformation", BindingFlags.Public | BindingFlags.Static);
            var jObjectType = newtonsoft.GetType("Newtonsoft.Json.Linq.JObject");
            var parseMethod = jObjectType?.GetMethod("Parse", BindingFlags.Public | BindingFlags.Static, new[] { typeof(string) });
            if (registerMethod is null || jObjectType is null || parseMethod is null)
            {
                return false;
            }

            var payload = $$"""
                {
                    "id": "{{TransformationId}}",
                    "fileNamePattern": "index\\.html$",
                    "callbackAssembly": "{{typeof(IndexHtmlTransformer).Assembly.FullName}}",
                    "callbackClass": "{{typeof(IndexHtmlTransformer).FullName}}",
                    "callbackMethod": "Transform"
                }
                """;
            var jObject = parseMethod.Invoke(null, new object[] { payload });
            if (jObject is null)
            {
                return false;
            }

            registerMethod.Invoke(null, new[] { jObject });
            return true;
        }
        catch (Exception ex)
        {
            logger.LogDebug(ex, "Could not register with the File Transformation plugin, falling back to direct index.html injection.");
            return false;
        }
    }
}
