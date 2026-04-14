# Confirmed Blocks — C#

> Stream one event per Solana slot with slot number and transaction count, using NoLimitNodes.

[![Language](https://img.shields.io/badge/language-C%23-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.system.blocks-confirmed` — one message per confirmed Solana slot, ~2-3 per second.

**Sample event:**
```json
{"slot": "413130534", "tx_count": "1101"}
```

Full schema reference: [`docs/schemas.md#block`](../../../docs/schemas.md#block)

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
→ subscribing to prod.rpc.solana.system.blocks-confirmed
slot= 413130534  txs= 1101  ts=1776156614554  offset=9577432
slot= 413130535  txs= 1264  ts=1776156614875  offset=9577433
slot= 413130536  txs= 1157  ts=1776156615348  offset=9577434
```

> Don't have a key yet? Grab one free at [nolimitnodes.com](https://nolimitnodes.com).

## How it works

- `.csproj` references `Grpc.Net.Client`, `Google.Protobuf`, and `Grpc.Tools`; `stream_service.proto` is compiled automatically on build.
- Creates a `GrpcChannel.ForAddress("https://stream-1.nln.clr3.org:443")` (HTTPS = TLS).
- Builds a `Metadata` object with `x-api-key`, passes it on the `Subscribe` call.
- Uses `await foreach (var msg in call.ResponseStream.ReadAllAsync(cts.Token))` to iterate.
- Decodes each `Payload` (a `ByteString`) with `System.Text.Json` into a typed record.

See [`Program.cs`](./Program.cs) for the full source (~90 lines).

## Adapting this example

Common tweaks:

- **Filter in-stream** — only process busy blocks:
  ```csharp
  if (int.Parse(block.TxCount) >= 2000) Handle(block);
  ```
- **Reconnect on disconnect** — catch `RpcException` around the `await foreach`, sleep with exponential backoff, retry. Treat `StatusCode.Unauthenticated` as terminal.
- **Multiple topics** — reuse the same `GrpcChannel` and spawn one `Task` per topic with its own `CancellationTokenSource`. Your API key supports multiple concurrent streams up to your plan tier.

## Production considerations

- **Backpressure** — `await foreach` naturally awaits the network. For high-volume topics, drop slow downstream work onto `Channel<T>` with bounded capacity and a consumer `Task` rather than blocking the iterator.
- **TLS / certs** — `GrpcChannel.ForAddress` with `https://` uses the OS cert store via `SocketsHttpHandler`. No config needed on modern .NET.
- **Error handling** — wrap `await foreach` in `try { ... } catch (RpcException ex) when (ex.StatusCode == StatusCode.Cancelled) { ... }`. `StatusCode.Cancelled` is expected on clean shutdown via `CancellationToken`.
- **Rate limits** — see your plan at [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [Python](../../python/blocks_confirmed/) | [JS](../../javascript/blocks_confirmed/) | [TS](../../typescript/blocks_confirmed/) | [Rust](../../rust/blocks_confirmed/) | [Go](../../go/blocks_confirmed/) | C# | [Java](../../java/blocks_confirmed/) |
|---|---|---|---|---|---|---|
| View → | View → | View → | View → | View → | ✓ (you are here) | View → |

Other system topics:
- [Transfers](../transfers/) — every SOL + SPL transfer network-wide
- [Swaps (partitionless firehose)](../swaps_partitionless/) — every DEX trade in one stream

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
