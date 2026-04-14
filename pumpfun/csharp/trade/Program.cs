// Stream PumpFun bonding-curve trades from NoLimitNodes.
//
// Topic:    prod.rpc.solana.pumpfun.trade
// Endpoint: stream-1.nln.clr3.org:443 (gRPC over TLS)
// Auth:     x-api-key metadata

using System.Text.Json;
using Grpc.Core;
using Grpc.Net.Client;
using Nln.Stream.V1;

const string Endpoint = "https://stream-1.nln.clr3.org:443";
const string Topic = "prod.rpc.solana.pumpfun.trade";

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
        var ev = JsonSerializer.Deserialize<TradeEvent>(msg.Payload.Span)!;
        Console.WriteLine(
            $"slot={ev.slot}  mint={Head(ev.mint, 8)}..  user={Head(ev.user, 8)}..  " +
            $"sol={ev.sol_amount}  tok={ev.token_amount}  side={ev.ix_name ?? "-"}");
    }
}
catch (RpcException ex) when (ex.StatusCode == StatusCode.Cancelled)
{
    // Expected on Ctrl+C.
}

return 0;

// ReSharper disable InconsistentNaming — JSON field names from the wire.
record TradeEvent(
    string signature,
    string slot,
    string tx_index,
    string mint,
    string sol_amount,
    string token_amount,
    string user,
    string? ix_name,
    string virtual_sol_reserves,
    string virtual_token_reserves,
    string timestamp);
