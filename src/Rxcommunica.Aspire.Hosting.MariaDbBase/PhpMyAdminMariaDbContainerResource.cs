using Aspire.Hosting.ApplicationModel;

namespace Rxcommunica.Aspire.Hosting.MariaDb;

/// <summary>
/// Resource representing PhpMyAdmin container for MariaDb.
/// </summary>
public sealed class PhpMyAdminMariaDbContainerResource : ContainerResource
{
    /// <summary>
    /// Create new instance of PhpMyAdminMariaDbContainerResource.
    /// </summary>
    /// <param name="name"></param>
    public PhpMyAdminMariaDbContainerResource(string name) : base(name)
    {
    }

    /// <inheritdoc/>
    public override string ResourceTypeDisplayName => "phpMyAdmin";

    internal const string PrimaryEndpointName = "http";

    private EndpointReference? _primaryEndpoint;

    /// <summary>
    /// Gets the primary endpoint for phpMyAdmin.
    /// </summary>
    public EndpointReference PrimaryEndpoint => _primaryEndpoint ??= new(this, PrimaryEndpointName);
}
