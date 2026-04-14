// Stream Solana DEX swaps (partitionless) from NoLimitNodes.
//
// Topic:    prod.rpc.solana.program.swaps-partitionless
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
const string Topic = "prod.rpc.solana.program.swaps-partitionless";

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
        var s = JsonSerializer.Deserialize<Swap>(msg.Payload.Span)!;
        Console.WriteLine(
            $"slot={s.slot}  dex={s.dex}  trader={Short(s.trader)}..  " +
            $"in={s.input_amount_decimal}  out={s.output_amount_decimal}  net_sol={s.net_sol}");
    }
}
catch (RpcException ex) when (ex.StatusCode == StatusCode.Cancelled)
{
    // Expected on Ctrl+C.
}

return 0;

// ReSharper disable InconsistentNaming — JSON field names from the wire.
// `direction` and `is_atomic` may be absent on the wire — hence nullable.
record Swap(
    string signature,
    string slot,
    int tx_index,
    string dex,
    string trader,
    string pool,
    string input_amount,
    string output_amount,
    bool? direction,
    string input_mint,
    string output_mint,
    string input_amount_decimal,
    string output_amount_decimal,
    int input_decimals,
    int output_decimals,
    double net_sol,
    bool? is_atomic);
