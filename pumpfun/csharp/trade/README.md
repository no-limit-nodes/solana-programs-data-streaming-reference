# PumpFun Trade — C# (.NET)

> Stream every PumpFun bonding-curve buy and sell in real time via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-C%23-blue)]()
[![Runtime](https://img.shields.io/badge/runtime-.NET-512BD4)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.trade` — one `TradeEntry` per curve buy/sell. Volume is ~50-100 events/second.

**Sample event:**
```json
{
  "signature": "CmJ9asPr...",
  "mint": "HEXKjnmY...pump",
  "sol_amount": "390007272",
  "token_amount": "10756340646952",
  "user": "97jv9pj...",
  "virtual_sol_reserves": "33969226759",
  "virtual_token_reserves": "947622394775434",
  "fee": "3705070",
  "ix_name": "sell",
  "slot": "413125099"
}
```

`ix_name` may be absent on older events.

Full schema: [`docs/schemas.md#tradeentry`](../../../docs/schemas.md#tradeentry)

## Quickstart

```bash
# 1. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 2. Run
dotnet run
```

**Sample output:**
```text
-> subscribing to prod.rpc.solana.pumpfun.trade
slot=413130454  mint=Ein9bEvM..  user=55xhd5R2..  sol=462892715   tok=3290807482611    side=buy_exact_sol_in
slot=413130454  mint=HpcqkM5p..  user=HK3J9zTF..  sol=1145203228  tok=17021307054487   side=sell
slot=413130455  mint=2Usa8igY..  user=BwWK17cb..  sol=648654900   tok=15643387923546   side=buy
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- `Grpc.Net.Client` + `System.Text.Json`; stubs generated at build time via `<Protobuf>` in the `.csproj`.
- `x-api-key` is a single `Grpc.Core.Metadata` header on every call.
- `TradeEvent` is a positional record with `ix_name` marked `string?` for tolerant parsing.
- `CancellationTokenSource` wired to `Console.CancelKeyPress` for clean shutdown.

See [`Program.cs`](Program.cs) for the full source.

## Adapting this example

- **Parse amounts.** `sol_amount` and reserves are string-typed — parse into `ulong` or `System.Numerics.BigInteger` if you aggregate large ranges.
- **Watchlist filter.**
  ```csharp
  var watch = new HashSet<string> { "GgGz...", "HK3J..." };
  if (!watch.Contains(ev.user)) continue;
  ```
- **Save to Kafka / DB.** Push through a `Channel<TradeEvent>` to writer tasks — bounded channels give backpressure for free.
- **Reconnect on disconnect.** Wrap the subscribe in a loop with exponential backoff; the service always resumes from current.
- **Concurrent topics.** Reuse the `GrpcChannel`; multiple `Subscribe(...)` calls. Plan tier caps concurrent streams — see [pricing](https://nolimitnodes.com).

## Production considerations

- **Backpressure.** `await foreach ... ReadAllAsync(token)` is pull-based; slow consumers naturally throttle the stream via gRPC flow control.
- **Optional fields.** `ix_name` can be absent — model as `string?`. Use `ev.ix_name ?? "-"` for display. `creator_fee_basis_points` can be zero/absent on pre-creator-fee launches.
- **Error handling.** Catch `RpcException`; `StatusCode.Cancelled` expected on shutdown. Retry `Unavailable`, back off `ResourceExhausted`.
- **Rate limits.** High-volume. Heavy workloads typically need paid tier — see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/trade/) | [View](../../javascript/trade/) | [View](../../typescript/trade/) | [View](../../rust/trade/) | [View](../../go/trade/) | you are here | [View](../../java/trade/) |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Graduate](../../graduate/) — AMM migrations
- [Transaction](../../transaction/) — raw tx metadata
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
