# Transfers — C#

> Stream every native SOL and SPL token transfer across the entire Solana network, using NoLimitNodes.

[![Language](https://img.shields.io/badge/language-C%23-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.system.transfers` — every SOL and SPL token transfer network-wide. Volume is high: thousands of events per second at peak.

**Sample event:**
```json
{
  "signature": "5X1kRWv...",
  "tx_index": "1034",
  "slot": "412708443",
  "from_wallet": "H8wcjKfQc...",
  "to_wallet": "862wYuE...",
  "amount": "247727",
  "token_address": "So11111...1112",
  "instruction_index": 15
}
```

Full schema reference: [`docs/schemas.md#transferentry`](../../../docs/schemas.md#transferentry)

## Quickstart

```bash
# 1. No separate install step — dotnet restores on first run
#    (proto stubs are generated via Grpc.Tools at build time)

# 2. Export your NoLimitNodes API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
dotnet run
```

**Sample output:**
```
→ subscribing to prod.rpc.solana.system.transfers
slot=412837419  from=91yxXBrB..  to=D95hqxuP..  amount=253421410  mint=Dv3C2dxq..
slot=412837419  from=5jFQZMKR..  to=D95hqxuP..  amount=223629258  mint=Dv3C2dxq..
slot=412837419  from=AZ62Wm5b..  to=FsvkkTWJ..  amount=8248351  mint=solana..
slot=412837419  from=H1M9nKXU..  to=FsvkkTWJ..  amount=7958912  mint=solana..
```

> Don't have a key yet? Grab one free at [nolimitnodes.com](https://nolimitnodes.com).

## How it works

- `.csproj` references `Grpc.Net.Client`, `Google.Protobuf`, and `Grpc.Tools`; `stream_service.proto` is compiled automatically on build.
- Creates a `GrpcChannel.ForAddress("https://stream-1.nln.clr3.org:443")`.
- Builds a `Metadata` object with `x-api-key` and passes it on the `Subscribe` call.
- Iterates with `await foreach (var msg in call.ResponseStream.ReadAllAsync(cts.Token))`.
- Decodes each `Payload` `ByteString` with `System.Text.Json` into a typed record.

See [`Program.cs`](./Program.cs) for the full source (~90 lines).

## Adapting this example

Common tweaks:

- **Filter in-stream** — watch a set of wallets, or ignore dust:
  ```csharp
  var watch = new HashSet<string> { "H8wcjKfQc...", "862wYuE..." };
  if (watch.Contains(t.FromWallet) || watch.Contains(t.ToWallet)) Handle(t);
  ```
- **Reconnect on disconnect** — catch `RpcException` around `await foreach`, sleep with exponential backoff, retry. `StatusCode.Unauthenticated` is terminal.
- **Multiple topics** — reuse the `GrpcChannel` and spawn one `Task` per topic with its own `CancellationTokenSource`. Your API key supports multiple concurrent streams up to your plan tier.

## Production considerations

- **Backpressure** — transfers is **high-volume** (thousands/s). Keep the loop body fast — forward events onto a bounded `Channel<T>` and run consumers on separate `Task`s. Blocking inside `await foreach` slows the wire.
- **TLS / certs** — `GrpcChannel.ForAddress` with `https://` uses the OS cert store via `SocketsHttpHandler`. No config on modern .NET.
- **Error handling** — wrap `await foreach` in `try { ... } catch (RpcException ex) when (ex.StatusCode == StatusCode.Cancelled) { ... }`. `StatusCode.Cancelled` is expected on clean shutdown via `CancellationToken`.
- **Rate limits** — see your plan at [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [Python](../../python/transfers/) | [JS](../../javascript/transfers/) | [TS](../../typescript/transfers/) | [Rust](../../rust/transfers/) | [Go](../../go/transfers/) | C# | [Java](../../java/transfers/) |
|---|---|---|---|---|---|---|
| View → | View → | View → | View → | View → | ✓ (you are here) | View → |

Other system topics:
- [Confirmed Blocks](../blocks_confirmed/) — one event per slot
- [Swaps (partitionless firehose)](../swaps_partitionless/) — every DEX trade in one stream

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
