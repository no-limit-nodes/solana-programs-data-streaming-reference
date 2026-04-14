// Stream PumpFun token creation events from NoLimitNodes.
//
// Topic:    prod.rpc.solana.pumpfun.create
// Endpoint: stream-1.nln.clr3.org:443 (gRPC over TLS)
// Auth:     x-api-key metadata

using System.Text.Json;
using Grpc.Core;
using Grpc.Net.Client;
using Nln.Stream.V1;

const string Endpoint = "https://stream-1.nln.clr3.org:443";
const string Topic = "prod.rpc.solana.pumpfun.create";

var apiKey = Environment.GetEnvironmentVariable("NLN_API_KEY");
if (string.IsNullOrEmpty(apiKey))
{
    Console.Error.WriteLine("NLN_API_KEY not set — get a key at https://nolimitnodes.com");
    return 1;
}

using var channel = GrpcChannel.ForAddress(Endpoint);
var client = new StreamService.StreamServiceClient(channel);

var headers = new Metadata { { "x-api-key", apiKey } };

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

var request = new SubscribeRequest { Topic = Topic, Format = OutputFormat.Json };

Console.WriteLine($"→ subscribing to {Topic}");
using var call = client.Subscribe(request, headers, cancellationToken: cts.Token);

static string Head(string? s, int n) => string.IsNullOrEmpty(s) ? "" : s!.Substring(0, Math.Min(n, s!.Length));

try
{
    await foreach (var msg in call.ResponseStream.ReadAllAsync(cts.Token))
    {
        var ev = JsonSerializer.Deserialize<CreateEvent>(msg.Payload.Span)!;
        Console.WriteLine(
            $"slot={ev.slot}  name={ev.name}  symbol={ev.symbol}  " +
            $"mint={Head(ev.mint, 8)}..  creator={Head(ev.creator, 8)}..");
    }
}
catch (RpcException ex) when (ex.StatusCode == StatusCode.Cancelled)
{
    // Expected on Ctrl+C.
}

return 0;

// ReSharper disable InconsistentNaming — JSON field names from the wire.
record CreateEvent(string slot, string name, string symbol, string mint, string creator);
