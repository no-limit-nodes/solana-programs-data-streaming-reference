# PumpFun Swaps (normalized) — C# (.NET)

> Stream PumpFun curve trades as unified `Swap` events — same shape as Raydium, Orca, Meteora, and PumpSwap. One normalizer for all DEXes.

[![Language](https://img.shields.io/badge/language-C%23-blue)]()
[![Runtime](https://img.shields.io/badge/runtime-.NET-512BD4)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.pumpfun` — PumpFun curve trades reshaped into the standard `Swap` envelope used across this repo. High volume.

**Sample event:**
```json
{
  "signature": "5nYZg...",
  "slot": "413134509",
  "tx_index": 88,
  "dex": "pumpfun",
  "trader": "8gQGv878...",
  "pool": "8J5Yt9Qy5...",
  "input_mint": "HEXKjnmY...pump",
  "output_mint": "So11111111111111111111111111111111111111112",
  "input_amount_decimal": "2035882.648929",
  "output_amount_decimal": "0.098643439",
  "input_decimals": 6,
  "output_decimals": 9,
  "direction": "sell",
  "net_sol": 0.097305395
}
```

`direction`, `net_sol`, and `is_atomic` are optional.

Full schema: [`docs/schemas.md#swap`](../../../docs/schemas.md#swap)

## Quickstart

```bash
# 1. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 2. Run
dotnet run
```

**Sample output:**
```text
-> subscribing to prod.mat.solana.program.swaps.pumpfun
slot=413134509  dex=pumpfun  trader=8gQGv878..  in=2035882.648929   out=0.098643439  net_sol=0.097305395
slot=413134509  dex=pumpfun  trader=BwWK17cb..  in=1412843.623124   out=0.012974320  net_sol=0.01297432
slot=413134510  dex=pumpfun  trader=6aXFYXbF..  in=14567675.419377  out=0.458464592  net_sol=0.444644139
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- `Grpc.Net.Client` + `System.Text.Json`; stubs via `<Protobuf>`.
- `SwapEvent` record with `direction`, `net_sol`, `is_atomic` as nullable types.
- `x-api-key` sent as metadata header; clean shutdown via `CancellationTokenSource` + `Console.CancelKeyPress`.

See [`Program.cs`](Program.cs) for the full source.

## Adapting this example

- **Unify all DEXes.** Reuse the `GrpcChannel`; open N subscriptions with different topics (`...pumpfun`, `...raydium`, `...orca`, `...meteora`, `...pumpswap`). Same record, one consumer.
- **Filter by mint.**
  ```csharp
  if (ev.input_mint != target && ev.output_mint != target) continue;
  ```
- **Leaderboards.** Aggregate `net_sol` by `trader` into a `ConcurrentDictionary<string, double>`. `net_sol` is already in SOL.
- **Reconnect on disconnect.** Loop with exponential backoff; the service always resumes from current.

## Production considerations

- **Backpressure.** `await foreach ... ReadAllAsync(token)` is pull-based — slow downstream IO throttles the stream via gRPC flow control.
- **Optional fields.** `direction`, `net_sol`, `is_atomic` are nullable. Use `ev.net_sol ?? default`.
- **Error handling.** Catch `RpcException`. Retry `Unavailable`, back off `ResourceExhausted`, ignore `Cancelled` on shutdown.
- **Rate limits.** High-volume. Production aggregators usually need paid tier — see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/swaps/) | [View](../../javascript/swaps/) | [View](../../typescript/swaps/) | [View](../../rust/swaps/) | [View](../../go/swaps/) | you are here | [View](../../java/swaps/) |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Trade](../../trade/) — bonding-curve buys/sells (raw)
- [Graduate](../../graduate/) — AMM migrations
- [Transaction](../../transaction/) — raw tx metadata

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
