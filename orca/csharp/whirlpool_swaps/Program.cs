// Stream Orca Whirlpool concentrated liquidity swaps from NoLimitNodes.
//
// Topic:    prod.mat.solana.program.swaps.orca_whirlpool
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
const string Topic = "prod.mat.solana.program.swaps.orca_whirlpool";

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

try
{
    await foreach (var msg in call.ResponseStream.ReadAllAsync(cts.Token))
    {
        // payload is UTF-8 JSON bytes when format=JSON.
        var swap = JsonSerializer.Deserialize<Swap>(msg.Payload.Span)!;
        var trader = swap.trader.Length > 8 ? swap.trader.Substring(0, 8) : swap.trader;
        Console.WriteLine(
            $"slot={swap.slot}  dex={swap.dex}  trader={trader}..  in={swap.input_amount_decimal}  out={swap.output_amount_decimal}  net_sol={swap.net_sol}");
    }
}
catch (RpcException ex) when (ex.StatusCode == StatusCode.Cancelled)
{
    // Expected on Ctrl+C.
}

return 0;

// ReSharper disable InconsistentNaming — JSON field names from the wire.
// net_sol is typed as float by the schema but may be absent on some events.
record Swap(
    string slot,
    string dex,
    string trader,
    string input_amount_decimal,
    string output_amount_decimal,
    double? net_sol);
