# PumpFun Trade — TypeScript

> Stream every PumpFun bonding-curve buy and sell in real time via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-TypeScript-blue)]()
[![Runtime](https://img.shields.io/badge/runtime-Node.js%20%2B%20tsx-brightgreen)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.trade` — one `TradeEntry` per curve buy/sell. Volume is ~50-100 events/second during active trading.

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
  "creator_fee": "1170022",
  "ix_name": "sell",
  "slot": "413125099",
  "block_time": "1776154470"
}
```

`ix_name` is `buy`, `sell`, or variants like `buy_exact_sol_in`. Optional on older events.

Full schema: [`docs/schemas.md#tradeentry`](../../../docs/schemas.md#tradeentry)

## Quickstart

```bash
# 1. Install
npm install

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
npm start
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

- `@grpc/grpc-js` + `@grpc/proto-loader`, no static codegen.
- Declares a `TradePayload` interface over the JSON payload with `ix_name` marked optional.
- TLS channel; `x-api-key` sent as metadata.
- Parses each `payload` Buffer as UTF-8 JSON and casts to `TradePayload`.
- `SIGINT` calls `stream.cancel()` for a clean cancel.

See [`trade.ts`](trade.ts) for the full source.

## Adapting this example

- **Use `bigint` for reserves.** `sol_amount` and `*_reserves` are stringly-typed numbers that can exceed `Number.MAX_SAFE_INTEGER`. Prefer `BigInt(ev.sol_amount)` when you aggregate.
- **Watchlist filter.**
  ```ts
  const WATCH = new Set<string>(['GgGz...', 'HK3J...']);
  if (!WATCH.has(ev.user)) return;
  ```
- **Save to disk / Kafka / DB.** Respect Node stream backpressure. At 50-100 events/sec, batched inserts win.
- **Reconnect on disconnect.** Exponential backoff; the service always resumes from current.
- **Concurrent topics.** One service instance, many `Subscribe(...)` calls.

## Production considerations

- **Backpressure.** For very high volume, prefer `for await (const msg of stream)` with an async consumer, or toggle `stream.pause()` / `.resume()` on writer `drain`.
- **Optional fields.** `ix_name` is optional on the interface — treat `undefined` as unknown side. `creator_fee` can be zero/absent on pre-creator-fee launches.
- **Error handling.** `stream.on('error', (err: Error) => ...)`. Retry on transient errors, ignore `Cancelled` on shutdown.
- **Rate limits.** Heavy workloads typically need paid tier — see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/trade/) | [View](../../javascript/trade/) | you are here | [View](../../rust/trade/) | [View](../../go/trade/) | [View](../../csharp/trade/) | [View](../../java/trade/) |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Graduate](../../graduate/) — AMM migrations
- [Transaction](../../transaction/) — raw tx metadata
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
