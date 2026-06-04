using System.Net;
using System.Text;

namespace Artichaut.ApiClient.Tests;

/// <summary>
/// Faux <see cref="HttpMessageHandler"/> : renvoie des réponses figées en fonction de la requête,
/// sans aucun appel réseau réel. On l'injecte dans un <see cref="HttpClient"/> pour tester
/// <c>ArtichautClient</c> en isolation.
/// </summary>
public class FakeHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;
    
    public FakeHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        => _responder = responder;
    
    /// <summary>Raccourci : renvoie toujours le même corps JSON (200 OK).</summary>
    public FakeHttpMessageHandler(string jsonbody)
        : this(_ => JsonOk(jsonbody)){}
    
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
        => Task.FromResult(_responder(request));

    /// <summary>Construit une réponse 200 OK avec un body JSON.</summary>
    public static HttpResponseMessage JsonOk(string json)
        => new(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
}