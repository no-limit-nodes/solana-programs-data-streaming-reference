// Stream PumpFun raw transaction metadata from NoLimitNodes.
//
// Topic:    prod.rpc.solana.pumpfun.transaction
// Endpoint: stream-1.nln.clr3.org:443 (gRPC over TLS)
// Auth:     x-api-key metadata

using System.Text.Json;
using Grpc.Core;
using Grpc.Net.Client;
using Nln.Stream.V1;

const string Endpoint = "https://stream-1.nln.clr3.org:443";
const string Topic = "prod.rpc.solana.pumpfun.transaction";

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
static string S(object? v) => v is null ? "-" : v.ToString() ?? "-";

try
{
    await foreach (var msg in call.ResponseStream.ReadAllAsync(cts.Token))
    {
        var ev = JsonSerializer.Deserialize<TxEvent>(msg.Payload.Span)!;
        Console.WriteLine(
            $"slot={S(ev.slot)}  sig={Head(ev.signature, 12)}..  " +
            $"signer={Head(ev.first_signer, 8)}..  " +
            $"ixs={S(ev.ix_count)}/{S(ev.iix_count)}  " +
            $"cu_limit={S(ev.compute_unit_limit)}");
    }
}
catch (RpcException ex) when (ex.StatusCode == StatusCode.Cancelled)
{
    // Expected on Ctrl+C.
}

return 0;

// ReSharper disable InconsistentNaming — all fields optional; JSON may omit any.
record TxEvent(
    string? signature,
    string? slot,
    long? tx_index,
    string? first_signer,
    long? num_signers,
    string? compute_unit_limit,
    string? compute_unit_price,
    string? priority_fee,
    bool? is_inner_instruction,
    long? ix_count,
    long? iix_count);
