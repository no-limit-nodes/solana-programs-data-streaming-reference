# PumpFun Create — JavaScript (Node.js)

> Stream new PumpFun token launches (mint, name, symbol, creator) in real time via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-JavaScript-blue)]()
[![Runtime](https://img.shields.io/badge/runtime-Node.js-brightgreen)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.create` — one `CreateEntry` per new token minted on PumpFun. Volume is ~1-5/min, bursty around promoted launches.

**Sample event:**
```json
{
  "signature": "4p2ajDW5...",
  "tx_index": "9",
  "bonding_curve": "8J5Yt9Qy5...",
  "creator": "Ggv9eQ...",
  "is_mayhem_mode": false,
  "mint": "9FYVRJAFa...pump",
  "name": "the nick Pirate",
  "symbol": "CAT",
  "uri": "https://ipfs.io/ipfs/bafk...",
  "virtual_sol_reserves": "30000000000",
  "virtual_token_reserves": "1073000000000000",
  "slot": "413125217",
  "block_time": "1776154516"
}
```

Full schema: [`docs/schemas.md#createentry`](../../../docs/schemas.md#createentry)

## Quickstart

```bash
# 1. Install
npm install

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
node create.js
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

- Uses `@grpc/grpc-js` with `@grpc/proto-loader` to avoid any static codegen step.
- Writes the inline `.proto` to a temp dir and loads it at startup.
- Opens a TLS channel via `grpc.credentials.createSsl()`.
- Sends the API key as `x-api-key` metadata on the `Subscribe` RPC.
- Decodes each `payload` Buffer as UTF-8 JSON and prints one line per event.
- `SIGINT` calls `stream.cancel()` for a clean server-side cancel.

See [`create.js`](create.js) for the full source.

## Adapting this example

- **Filter client-side.** Drop zombies and empty launches:
  ```js
  if (!ev.symbol || !ev.uri) return;
  ```
- **Save to disk / Kafka / DB.** Node streams are backpressure-aware — use `stream.pause()` / `stream.resume()` when your downstream buffer fills.
- **Reconnect on disconnect.** Wrap in a supervisor that re-subscribes with exponential backoff. The service always resumes from current.
- **Concurrent topics.** Reuse the same `Service` instance and call `Subscribe(...)` multiple times. Plan tier caps concurrent streams — see [pricing](https://nolimitnodes.com).

## Production considerations

- **Backpressure.** `stream.on('data', ...)` is push-based. For very high volume, toggle `stream.pause()` / `.resume()` based on your writer's `drain` event, or switch to `for await (const msg of stream)` with an async consumer.
- **Optional fields.** `token_program` and `is_mayhem_mode` may be absent — always guard with `ev.field || ''`.
- **Error handling.** Listen for `stream.on('error', ...)`. Cancellation triggered by `stream.cancel()` surfaces as `Cancelled` — ignore it on shutdown.
- **Rate limits.** Free tier is plenty for `create`. See [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/create/) | you are here | [View](../../typescript/create/) | [View](../../rust/create/) | [View](../../go/create/) | [View](../../csharp/create/) | [View](../../java/create/) |

Other PumpFun streams:
- [Trade](../../trade/) — bonding-curve buys/sells
- [Graduate](../../graduate/) — AMM migrations
- [Transaction](../../transaction/) — raw tx metadata
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
