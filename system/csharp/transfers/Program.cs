// Stream Solana SOL/SPL token transfers from NoLimitNodes.
//
// Topic:    prod.rpc.solana.system.transfers
// Endpoint: stream-1.nln.clr3.org:443 (gRPC over TLS)
// Auth:     x-api-key metadata
//
// Usage:
//   export NLN_API_KEY=sk_live_...
//   dotnet run
//
// Get a key at https://nolimitnodes.com — free tier works for this demo.

using System.Text.Json;
using Grpc.Core;
using Grpc.Net.Client;
using Nln.Stream.V1;

const string Endpoint = "https://stream-1.nln.clr3.org:443";
const string Topic = "prod.rpc.solana.system.transfers";

var apiKey = Environment.GetEnvironmentVariable("NLN_API_KEY");
if (string.IsNullOrEmpty(apiKey))
{
    Console.Error.WriteLine("NLN_API_KEY not set — get a key at https://nolimitnodes.com");
    return 1;
}

using var channel = GrpcChannel.ForAddress(Endpoint);
var client = new StreamService.StreamServiceClient(channel);

var headers = new Metadata { { "x-api-key", apiKey } };

// Cancel the server stream cleanly on Ctrl+C.
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

var request = new SubscribeRequest { Topic = Topic, Format = OutputFormat.Json };

Console.WriteLine($"→ subscribing to {Topic}");
using var call = client.Subscribe(request, headers, cancellationToken: cts.Token);

static string Short(string s) => s.Length <= 8 ? s : s.Substring(0, 8);

try
{
    await foreach (var msg in call.ResponseStream.ReadAllAsync(cts.Token))
    {
        // payload is UTF-8 JSON bytes when format=JSON.
        var t = JsonSerializer.Deserialize<Transfer>(msg.Payload.Span)!;
        Console.WriteLine(
            $"slot={t.slot}  from={Short(t.from_wallet)}..  to={Short(t.to_wallet)}..  " +
            $"amount={t.amount}  mint={Short(t.token_address)}..");
    }
}
catch (RpcException ex) when (ex.StatusCode == StatusCode.Cancelled)
{
    // Expected on Ctrl+C.
}

return 0;

// ReSharper disable InconsistentNaming — JSON field names from the wire.
record Transfer(
    string signature,
    string tx_index,
    string slot,
    string from_wallet,
    string to_wallet,
    string amount,
    string token_address,
    int instruction_index);
