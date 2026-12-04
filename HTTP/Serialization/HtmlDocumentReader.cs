using AngleSharp;
using AngleSharp.Dom;
using AngleSharp.Io;
using System.Net.Http.Headers;
using System.Text;
using Unfucked.Caching;
using Unfucked.HTTP.Config;

namespace Unfucked.HTTP.Serialization;

public sealed class HtmlDocumentReader: AbstractMessageBodyReader {

    private static readonly InMemoryCache<string, CachedReference<IBrowsingContext>> BROWSERS_BY_USER_AGENT = new(new CacheOptions { ExpireAfterRead = TimeSpan.FromSeconds(30) }, (userAgent, _) =>
        new ValueTask<CachedReference<IBrowsingContext>>(
            new CachedReference<IBrowsingContext>(BrowsingContext.New(Configuration.Default.With(new DefaultHttpRequester(userAgent.EmptyToNull)).WithDefaultLoader()))));

    static HtmlDocumentReader() {
        BROWSERS_BY_USER_AGENT.Removal += (_, _, value, _) => value.Dispose();
    }

    /// <inheritdoc />
    public override bool CanRead<T>(MediaTypeHeaderValue? contentType) => typeof(T) == typeof(IDocument);

    /// <inheritdoc />
    public override async Task<T> Read<T>(HttpResponseMessage response, Encoding? responseEncoding, Configurable? clientConfig, CancellationToken cancellationToken) {
        CachedReference<IBrowsingContext> browser = await BROWSERS_BY_USER_AGENT.Get(response.RequestMessage?.Headers.UserAgent.ToString() ?? string.Empty, cancellationToken: cancellationToken)
            .ConfigureAwait(false);
        browser.Borrow();

        try {
            Stream bodyStream = await GetBodyStream(response, cancellationToken);

            return (T) await browser.Reference.OpenAsync(virtualResponse => {
                if (response.RequestMessage?.RequestUri is {} uri) {
                    virtualResponse.Address(uri);
                }

                virtualResponse
                    .Status(response.StatusCode)
                    .Headers(response.Headers.Concat(response.Content.Headers).ToDictionary(pair => pair.Key, pair => pair.Value.Join(", ")))
                    .Content(bodyStream, true);
            }, cancellationToken).ConfigureAwait(false);
        } finally {
            browser.Release();
        }
    }

    private sealed record CachedReference<T>(T Reference): IDisposable where T: IDisposable {

        private int disposed;
        private int referenceCount;

        public void Borrow() => Interlocked.Increment(ref referenceCount);

        public void Release() {
            if (Interlocked.Decrement(ref referenceCount) == 0 && disposed == 1) { // long response finished after eviction from cache
                Reference.Dispose();
            }
        }

        public void Dispose() {
            if (Interlocked.CompareExchange(ref disposed, 1, 0) == 0 && referenceCount == 0) { // cache timed out
                Reference.Dispose();
            }
        }

    }

}