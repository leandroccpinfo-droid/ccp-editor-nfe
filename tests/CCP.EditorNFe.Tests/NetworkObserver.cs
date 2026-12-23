using System.Diagnostics.Tracing;

namespace CCP.EditorNFe.Tests;

// Não registrar URLs, nomes ou dados da requisição.
internal sealed class NetworkObserver : EventListener
{
    private int events, httpStarts;
    public int Events => Volatile.Read(ref events);
    public int HttpStarts => Volatile.Read(ref httpStarts);

    protected override void OnEventSourceCreated(EventSource source)
    {
        if (source.Name is "System.Net.Sockets" or "System.Net.NameResolution" or "System.Net.Http"
            or "System.Net.Security" or "System.Net.Quic")
            EnableEvents(source, EventLevel.Verbose);
    }

    protected override void OnEventWritten(EventWrittenEventArgs e)
    {
        Interlocked.Increment(ref events);
        if (e.EventSource.Name == "System.Net.Http" && e.EventName == "RequestStart")
            Interlocked.Increment(ref httpStarts);
    }
}
