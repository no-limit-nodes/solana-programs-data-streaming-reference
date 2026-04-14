// Stream PumpFun curve swaps (swap-normalized pipeline) from NoLimitNodes.
//
// Topic:    prod.mat.solana.program.swaps.pumpfun
// Endpoint: stream-1.nln.clr3.org:443 (gRPC over TLS)
// Auth:     x-api-key metadata

using System.Text.Json;
using Grpc.Core;
using Grpc.Net.Client;
using Nln.Stream.V1;

const string Endpoint = "https://stream-1.nln.clr3.org:443";
const string Topic = "prod.mat.solana.program.swaps.pumpfun";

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
        var ev = JsonSerializer.Deserialize<Swap>(msg.Payload.Span)!;
        Console.WriteLine(
            $"slot={ev.slot}  dex={ev.dex}  trader={Head(ev.trader, 8)}..  " +
            $"in={ev.input_amount_decimal}  out={ev.output_amount_decimal}  net_sol={ev.net_sol}");
    }
}
catch (RpcException ex) when (ex.StatusCode == StatusCode.Cancelled)
{
    // Expected on Ctrl+C.
}

return 0;

// ReSharper disable InconsistentNaming — JSON field names from the wire.
record Swap(
    string signature,
    string slot,
    long tx_index,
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
