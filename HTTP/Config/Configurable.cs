using System.Diagnostics.Contracts;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using Unfucked.HTTP.Filters;
using Unfucked.HTTP.Serialization;

namespace Unfucked.HTTP.Config;

public interface Configurable {

    /// <summary>
    /// Interceptors that run before an HTTP client request is sent. Empty by default.
    /// </summary>
    /// <exception cref="InvalidOperationException" accessor="get">the HTTP client does not have a usable configuration because of how it was constructed</exception>
    IReadOnlyList<ClientRequestFilter> RequestFilters { get; }

    /// <summary>
    /// Interceptors that run after an HTTP client response is received. Empty by default.
    /// </summary>
    /// <exception cref="InvalidOperationException" accessor="get">the HTTP client does not have a usable configuration because of how it was constructed</exception>
    IReadOnlyList<ClientResponseFilter> ResponseFilters { get; }

    /// <summary>
    /// <para>Marshallers that deserialize HTTP client response bodies from byte streams into types, such as classes that are mapped from JSON objects.</para>
    /// <para>By default, these can read <see cref="string"/>, <see cref="Stream"/>, <see cref="byte"/><c>[]</c>, JSON (both mapped to types, and unmapped like <see cref="JsonDocument"/> and <see cref="JsonNode"/>), and XML (including mapped to types, DOM <see cref="XmlDocument"/>, LINQ <see cref="XDocument"/>, and XPath <see cref="XPathNavigator"/>)</para>
    /// </summary>
    /// <exception cref="InvalidOperationException" accessor="get">the HTTP client does not have a usable configuration because of how it was constructed</exception>
    IEnumerable<MessageBodyReader> MessageBodyReaders { get; }

    /// <summary>
    /// Get a property value used to configure HTTP requests and responses.
    /// </summary>
    /// <typeparam name="T">Type of the property value</typeparam>
    /// <param name="key">See <see cref="PropertyKey"/> for built-in keys, such as <see cref="PropertyKey.JsonSerializerOptions"/>.</param>
    /// <param name="existingValue">This will be set to the value of the property which from this client or target, or <c>default</c> if it has not been set and the return value is <c>false</c></param>
    /// <returns><c>true</c> if the property exists in the configuration, or <c>false</c> if it has not been set</returns>
    /// <exception cref="InvalidOperationException">the HTTP client does not have a usable configuration because of how it was constructed</exception>
    [Pure]
    bool Property<T>(PropertyKey<T> key,
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER
                     [NotNullWhen(true)]
#endif
                     out T? existingValue) where T: notnull;

}

public interface Configurable<out TContainer>: Configurable {

    /// <summary>Add a registration for a message body reader.</summary>
    /// <param name="messageBodyReader">The message body reader to register.</param>
    /// <returns>The <typeparamref name="TContainer"/> for subsequent calls. Some implementations may return new immutable values, so you should use this return value instead of the original callee.</returns>
    /// <exception cref="InvalidOperationException">the HTTP client does not have a usable configuration because of how it was constructed</exception>
    [Pure]
    TContainer Register(MessageBodyReader messageBodyReader);

    /// <summary>Add a registration for a client request filter.</summary>
    /// <param name="clientRequestFilter">The client request filter to register.</param>
    /// <param name="position">The order the filter should be executed in relative to other filters. <see cref="ClientConfig.FirstFilterPosition"/> will execute first and <see cref="ClientConfig.LastFilterPosition"/> will execute last.</param>
    /// <returns>The <typeparamref name="TContainer"/> for subsequent calls. Some implementations may return new immutable values, so you should use this return value instead of the original callee.</returns>
    /// <exception cref="InvalidOperationException">the HTTP client does not have a usable configuration because of how it was constructed</exception>
    [Pure]
    TContainer Register(ClientRequestFilter clientRequestFilter, int position = ClientConfig.LastFilterPosition);

    /// <summary>Add a registration for a client response filter.</summary>
    /// <param name="clientResponseFilter">The client response filter to register.</param>
    /// <param name="position">The order the filter should be executed in relative to other filters. <see cref="ClientConfig.FirstFilterPosition"/> will execute first and <see cref="ClientConfig.LastFilterPosition"/> will execute last.</param>
    /// <returns>The <typeparamref name="TContainer"/> for subsequent calls. Some implementations may return new immutable values, so you should use this return value instead of the original callee.</returns>
    /// <exception cref="InvalidOperationException">the HTTP client does not have a usable configuration because of how it was constructed</exception>
    [Pure]
    TContainer Register(ClientResponseFilter clientResponseFilter, int position = ClientConfig.LastFilterPosition);

    /// <summary>
    /// Set a property value used to configure HTTP requests and responses.
    /// </summary>
    /// <typeparam name="T">Type of the property value</typeparam>
    /// <param name="key">See <see cref="PropertyKey"/> for built-in keys, such as <see cref="PropertyKey.JsonSerializerOptions"/>.</param>
    /// <param name="newValue">The new value you want to set in the client or target configuration, or <c>null</c> to unset the property</param>
    /// <returns>The updated subject to use in the future, which may be a different immutable instance than the original <c>this</c> subject on which this method was called.</returns>
    /// <exception cref="InvalidOperationException">the HTTP client does not have a usable configuration because of how it was constructed</exception>
    TContainer Property<T>(PropertyKey<T> key, T? newValue) where T: notnull;

}