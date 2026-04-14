# PumpFun Graduate — JavaScript (Node.js)

> Stream PumpFun graduations (bonding curve -> AMM pool migrations) in real time via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-JavaScript-blue)]()
[![Runtime](https://img.shields.io/badge/runtime-Node.js-brightgreen)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.graduate` — one `GraduateEvent` each time a token fills its bonding curve and migrates liquidity to an AMM pool. Low volume (~1-5/min), very high signal.

**Sample event:**
```json
{
  "signature": "2KC4WvYu...",
  "slot": "413125125",
  "tx_index": 563,
  "user": "9C4nRvh...",
  "mint": "8NU1NGvb...pump",
  "mint_amount": "206900000000000",
  "sol_amount": "84990359081",
  "pool_migration_fee": "15000001",
  "bonding_curve": "8W7Dc26w...",
  "timestamp": "1776154480",
  "pool": "rEkeVSg4s..."
}
```

Full schema: [`docs/schemas.md#graduateevent`](../../../docs/schemas.md#graduateevent)

## Quickstart

```bash
# 1. Install
npm install

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
node graduate.js
```

**Sample output:**
```text
-> subscribing to prod.rpc.solana.pumpfun.graduate
slot=413128440  mint=8NU1NGvb..  pool=rEkeVSg4..  sol=84990359081
slot=413129117  mint=7kFmQxRu..  pool=5aZt1KkT..  sol=85001238410
```

<!-- no live sample captured this run; values from schema reference -->

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- Uses `@grpc/grpc-js` with `@grpc/proto-loader` (no static codegen).
- TLS channel via `grpc.credentials.createSsl()`; `x-api-key` sent as metadata.
- Parses each `payload` Buffer as UTF-8 JSON.
- `SIGINT` calls `stream.cancel()` for a clean cancel.

See [`graduate.js`](graduate.js) for the full source.

## Adapting this example

- **Filter on graduation size.**
  ```js
  if (Number(ev.sol_amount) < 90_000_000_000) return;  // >= 90 SOL
  ```
- **Fire a webhook.** At 1-5 graduations/minute, a direct `fetch('https://hooks.slack.com/...')` in the handler is fine.
- **Chain with AMM swaps.** Use `ev.pool` to subscribe to post-graduation pool activity on PumpSwap / Raydium.
- **Reconnect on disconnect.** Exponential backoff; the service always resumes from current.

## Production considerations

- **Backpressure.** Very low event rate; backpressure is not a real concern. Still, don't block in `on('data')` handlers.
- **Optional fields.** Core fields are usually present; guard with `ev.field || ''` anyway.
- **Error handling.** `stream.on('error', ...)` — retry on transient errors, ignore `Cancelled` on shutdown.
- **Rate limits.** Graduation volume is low; free tier is plenty. See [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/graduate/) | you are here | [View](../../typescript/graduate/) | [View](../../rust/graduate/) | [View](../../go/graduate/) | [View](../../csharp/graduate/) | [View](../../java/graduate/) |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Trade](../../trade/) — bonding-curve buys/sells
- [Transaction](../../transaction/) — raw tx metadata
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
