# PumpFun Create — C# (.NET)

> Stream new PumpFun token launches (mint, name, symbol, creator) in real time via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-C%23-blue)]()
[![Runtime](https://img.shields.io/badge/runtime-.NET-512BD4)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.create` — one `CreateEntry` per new token minted on PumpFun. Volume is ~1-5/min.

**Sample event:**
```json
{
  "signature": "4p2ajDW5...",
  "bonding_curve": "8J5Yt9Qy5...",
  "creator": "Ggv9eQ...",
  "mint": "9FYVRJAFa...pump",
  "name": "the nick Pirate",
  "symbol": "CAT",
  "uri": "https://ipfs.io/ipfs/bafk...",
  "slot": "413125217",
  "block_time": "1776154516"
}
```

Full schema: [`docs/schemas.md#createentry`](../../../docs/schemas.md#createentry)

## Quickstart

```bash
# 1. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 2. Run (restores + compiles + runs)
dotnet run
```

**Sample output:**
```text
-> subscribing to prod.rpc.solana.pumpfun.create
slot=413130253  name=WE ALL EAT       symbol=LASTSUPPER  mint=gD3yeiki..  creator=AUZdBz58..
slot=413130261  name=UnstoppableLeak  symbol=unstopleak  mint=EBiPM8E6..  creator=9m8UjuXJ..
slot=413130266  name=crypto x         symbol= b          mint=6w8depGV..  creator=Fun8omY5..
slot=413130276  name=PATCHED METHOD   symbol=METHOD      mint=cfBE9Z5D..  creator=5ZDoj84t..
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- `Grpc.Net.Client` talks HTTP/2 + TLS natively; no separate gRPC port.
- The `.csproj` `<Protobuf>` item generates stubs at build time — no codegen script.
- API key is attached with a `Grpc.Core.Metadata` header; the compiler packs it into every RPC.
- JSON decoded via `System.Text.Json.JsonSerializer` into a positional `record CreateEvent(...)`.
- Graceful cancel: `Console.CancelKeyPress` flips a `CancellationTokenSource`.
- `await foreach (var msg in call.ResponseStream.ReadAllAsync(token))` is the idiomatic consumer.

See [`Program.cs`](Program.cs) for the full source.

## Adapting this example

- **Widen the record.** Add fields you care about to `CreateEvent` — the JSON deserializer binds by name.
  ```csharp
  record CreateEvent(string slot, string name, string symbol, string mint,
                     string creator, string uri, bool? is_mayhem_mode);
  ```
- **Filter client-side.**
  ```csharp
  if (string.IsNullOrEmpty(ev.symbol) || string.IsNullOrEmpty(ev.uri)) continue;
  ```
- **Save to Kafka / DB.** Pipe events through a `System.Threading.Channels.Channel<CreateEvent>` to a writer task — the bounded option provides backpressure.
- **Reconnect on disconnect.** Wrap the `Subscribe` call in a `while (!token.IsCancellationRequested)` loop with exponential backoff. The service always resumes from current.
- **Concurrent topics.** Reuse the `GrpcChannel`; call `client.Subscribe(...)` N times. Plan tier caps concurrent streams — see [pricing](https://nolimitnodes.com).

## Production considerations

- **Backpressure.** `await foreach (var msg in call.ResponseStream.ReadAllAsync(token))` is pull-based — if you `await` a slow writer inside the loop, gRPC's flow control kicks in automatically.
- **Optional fields.** Use nullable types (`bool?`, `string?`) for fields like `is_mayhem_mode`. Positional records with nullable fields parse cleanly.
- **Error handling.** Catch `RpcException`; `StatusCode.Cancelled` is expected on shutdown, retry on `StatusCode.Unavailable`, back off on `StatusCode.ResourceExhausted`.
- **Rate limits.** Free tier is plenty for `create`. See [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/create/) | [View](../../javascript/create/) | [View](../../typescript/create/) | [View](../../rust/create/) | [View](../../go/create/) | you are here | [View](../../java/create/) |

Other PumpFun streams:
- [Trade](../../trade/) — bonding-curve buys/sells
- [Graduate](../../graduate/) — AMM migrations
- [Transaction](../../transaction/) — raw tx metadata
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
