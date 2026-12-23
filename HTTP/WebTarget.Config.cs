using System.Diagnostics.Contracts;
using Unfucked.HTTP.Config;
using Unfucked.HTTP.Filters;
using Unfucked.HTTP.Serialization;

namespace Unfucked.HTTP;

public partial class WebTarget {

    /// <inheritdoc />
    [Pure]
    public IReadOnlyList<ClientRequestFilter> RequestFilters => clientConfig?.RequestFilters ?? throw ConfigUnavailable;

    /// <inheritdoc />
    [Pure]
    public IReadOnlyList<ClientResponseFilter> ResponseFilters => clientConfig?.ResponseFilters ?? throw ConfigUnavailable;

    /// <inheritdoc />
    [Pure]
    public IEnumerable<MessageBodyReader> MessageBodyReaders => clientConfig?.MessageBodyReaders ?? throw ConfigUnavailable;

    /// <inheritdoc />
    [Pure]
    public WebTarget Register(MessageBodyReader messageBodyReader) =>
        clientConfig is not null ? new WebTarget(client, urlBuilder, clientHandler, clientConfig.Register(messageBodyReader)) : throw ConfigUnavailable;

    /// <inheritdoc />
    [Pure]
    public WebTarget Register(ClientRequestFilter clientRequestFilter, int position = ClientConfig.LastFilterPosition) =>
        clientConfig is not null ? new WebTarget(client, urlBuilder, clientHandler, clientConfig.Register(clientRequestFilter, position)) : throw ConfigUnavailable;

    /// <inheritdoc />
    [Pure]
    public WebTarget Register(ClientResponseFilter clientResponseFilter, int position = ClientConfig.LastFilterPosition) =>
        clientConfig is not null ? new WebTarget(client, urlBuilder, clientHandler, clientConfig.Register(clientResponseFilter, position)) : throw ConfigUnavailable;

    /// <inheritdoc />
    [Pure]
    IWebTarget Configurable<IWebTarget>.Register(MessageBodyReader messageBodyReader) => Register(messageBodyReader);

    /// <inheritdoc />
    [Pure]
    IWebTarget Configurable<IWebTarget>.Register(ClientRequestFilter clientRequestFilter, int position) => Register(clientRequestFilter, position);

    /// <inheritdoc />
    [Pure]
    IWebTarget Configurable<IWebTarget>.Register(ClientResponseFilter clientResponseFilter, int position) => Register(clientResponseFilter, position);

    /// <inheritdoc />
    [Pure]
    public WebTarget Property<T>(PropertyKey<T> key, T? newValue) where T: notnull =>
        clientConfig is not null ? new WebTarget(client, urlBuilder, clientHandler, clientConfig.Property(key, newValue)) : throw ConfigUnavailable;

    /// <inheritdoc />
    public bool Property<T>(PropertyKey<T> key,
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER
                            [NotNullWhen(true)]
#endif
                            out T? existingValue) where T: notnull {
        if (clientConfig is not null) {
            return clientConfig.Property(key, out existingValue);
        } else {
            existingValue = default;
            return false;
        }
    }

    /// <inheritdoc />
    [Pure]
    IWebTarget Configurable<IWebTarget>.Property<T>(PropertyKey<T> key, T? newValue) where T: default => Property(key, newValue);

    internal static InvalidOperationException ConfigUnavailable => new(
        $"Configuration is not available on this {nameof(WebTarget)} because the underlying {nameof(HttpClient)} was constructed with a default {nameof(HttpMessageHandler)}, or an {nameof(HttpMessageHandler)} that is neither an {nameof(UnfuckedHttpHandler)} nor a {nameof(DelegatingHandler)} that delegates to an inner {nameof(UnfuckedHttpHandler)}. Try instantiating the client by calling `new {nameof(UnfuckedHttpClient)}()` instead.");

}