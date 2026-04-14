# Confirmed Blocks — TypeScript

> Stream one event per Solana slot with slot number and transaction count, using NoLimitNodes.

[![Language](https://img.shields.io/badge/language-TypeScript-blue)]()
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
# 1. Install dependencies
npm install

# 2. Export your NoLimitNodes API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
npm start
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

- Loads the `StreamService` proto with `@grpc/proto-loader` at startup.
- Creates a `grpc.credentials.createSsl()` channel to `stream-1.nln.clr3.org:443`.
- Sends the API key as `x-api-key` metadata on the call.
- Calls `Subscribe(topic=...)` and listens for `'data'` events on the server stream.
- The `payload` is a `Buffer` of UTF-8 JSON — parsed with `JSON.parse` into a typed `Block` interface.

See [`blocks_confirmed.ts`](./blocks_confirmed.ts) for the full source (~90 lines).

## Adapting this example

Common tweaks:

- **Filter in-stream** — only process busy blocks:
  ```typescript
  interface Block { slot: string; tx_count: string }
  if (parseInt(block.tx_count, 10) >= 2000) handle(block);
  ```
- **Reconnect on disconnect** — wrap the subscribe call in an `async function run()` that re-invokes on `'error'` / `'end'` with exponential backoff (100ms → 30s). `grpc-js` does not auto-reconnect server streams.
- **Multiple topics** — reuse the same `client` and call `client.Subscribe(...)` once per topic. Your API key supports multiple concurrent streams up to your plan tier.

## Production considerations

- **Backpressure** — `stream.on('data', ...)` does **not** pause when the listener is slow. For high-volume topics, call `stream.pause()` / `.resume()` around your downstream queue. Not a concern for `blocks_confirmed`.
- **TLS / certs** — `grpc.credentials.createSsl()` uses the bundled trust roots from `@grpc/grpc-js`; no extra config needed.
- **Error handling** — listen for `'error'` on the stream; `err.code` is a `grpc.status` enum value. Treat `UNAUTHENTICATED` (16) as a terminal error, `UNAVAILABLE` (14) as retryable.
- **Rate limits** — see your plan at [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [Python](../../python/blocks_confirmed/) | [JS](../../javascript/blocks_confirmed/) | TypeScript | [Rust](../../rust/blocks_confirmed/) | [Go](../../go/blocks_confirmed/) | [C#](../../csharp/blocks_confirmed/) | [Java](../../java/blocks_confirmed/) |
|---|---|---|---|---|---|---|
| View → | View → | ✓ (you are here) | View → | View → | View → | View → |

Other system topics:
- [Transfers](../transfers/) — every SOL + SPL transfer network-wide
- [Swaps (partitionless firehose)](../swaps_partitionless/) — every DEX trade in one stream

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
