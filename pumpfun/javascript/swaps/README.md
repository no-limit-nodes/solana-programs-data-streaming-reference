# PumpFun Swaps (normalized) — JavaScript (Node.js)

> Stream PumpFun curve trades as unified `Swap` events — same shape as Raydium, Orca, Meteora, and PumpSwap. One normalizer for all DEXes.

[![Language](https://img.shields.io/badge/language-JavaScript-blue)]()
[![Runtime](https://img.shields.io/badge/runtime-Node.js-brightgreen)]()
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
# 1. Install
npm install

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
node swaps.js
```

**Sample output:**
```text
-> subscribing to prod.mat.solana.program.swaps.pumpfun
slot=413134509  dex=pumpfun  trader=8gQGv878..  in=2035882.648929   out=0.098643439  net_sol=0.097305395
slot=413134509  dex=pumpfun  trader=BwWK17cb..  in=1412843.623124   out=0.012974320  net_sol=0.01297432
slot=413134509  dex=pumpfun  trader=3jvM9vL8..  in=3866201.970144   out=0.185978473  net_sol=0.183548741
slot=413134510  dex=pumpfun  trader=6aXFYXbF..  in=14567675.419377  out=0.458464592  net_sol=0.444644139
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- Uses `@grpc/grpc-js` with `@grpc/proto-loader` (no static codegen).
- TLS channel via `grpc.credentials.createSsl()`; `x-api-key` sent as metadata.
- Parses each `payload` Buffer as UTF-8 JSON.
- Prints `dex`, `trader`, and decimal-normalized amounts plus the optional `net_sol`.

See [`swaps.js`](swaps.js) for the full source.

## Adapting this example

- **Unify all DEXes.** Subscribe to `...pumpfun`, `...raydium`, `...orca`, `...meteora`, `...pumpswap` against one `Service` instance. Same payload shape — one consumer, one schema.
- **Filter by mint.**
  ```js
  if (ev.input_mint !== TARGET && ev.output_mint !== TARGET) return;
  ```
- **Leaderboards.** Aggregate `net_sol` by `trader` over a rolling window — `net_sol` is already in SOL.
- **Reconnect on disconnect.** Exponential backoff; the service always resumes from current.

## Production considerations

- **Backpressure.** Node streams are backpressure-aware. For very high volume, `stream.pause()` / `.resume()` based on your writer's `drain`.
- **Optional fields.** `direction`, `net_sol`, `is_atomic` are optional. Default them: `ev.net_sol ?? ''`.
- **Error handling.** `stream.on('error', ...)` — retry on transient errors, ignore `Cancelled` on shutdown.
- **Rate limits.** High-volume. Production aggregators usually need paid tier — see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/swaps/) | you are here | [View](../../typescript/swaps/) | [View](../../rust/swaps/) | [View](../../go/swaps/) | [View](../../csharp/swaps/) | [View](../../java/swaps/) |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Trade](../../trade/) — bonding-curve buys/sells (raw)
- [Graduate](../../graduate/) — AMM migrations
- [Transaction](../../transaction/) — raw tx metadata

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
