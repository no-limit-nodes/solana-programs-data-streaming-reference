# PumpFun Create — TypeScript

> Stream new PumpFun token launches (mint, name, symbol, creator) in real time via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-TypeScript-blue)]()
[![Runtime](https://img.shields.io/badge/runtime-Node.js%20%2B%20tsx-brightgreen)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.create` — one `CreateEntry` per new token minted on PumpFun. Volume is ~1-5/min, bursty around promoted launches.

**Sample event:**
```json
{
  "signature": "4p2ajDW5...",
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
npm start
```

`npm start` runs `tsx create.ts` — no build step.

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

- Uses `@grpc/grpc-js` + `@grpc/proto-loader` (no static codegen).
- Declares a typed `CreatePayload` interface over the JSON payload for compile-time safety.
- Opens a TLS channel; sends `x-api-key` as call metadata.
- Parses each `payload` Buffer as UTF-8 JSON, casts to `CreatePayload`, and prints one line per event.
- `SIGINT` calls `stream.cancel()` for a clean cancel.

See [`create.ts`](create.ts) for the full source.

## Adapting this example

- **Extend the type.** Add fields you care about to the `CreatePayload` interface and let the compiler catch typos across your codebase.
- **Filter client-side.** Drop empty-metadata launches:
  ```ts
  if (!ev.symbol || !ev.uri) return;
  ```
- **Save to disk / Kafka / DB.** Node streams are backpressure-aware; toggle `stream.pause()` / `.resume()` for very high volume. Use a typed writer interface so consumers stay in sync.
- **Reconnect on disconnect.** Exponential backoff; the service always resumes from current.
- **Concurrent topics.** One service, many `Subscribe(...)` calls. Plan tier caps concurrent streams — see [pricing](https://nolimitnodes.com).

## Production considerations

- **Backpressure.** For very high volume, prefer `for await (const msg of stream)` with an async consumer, or toggle `stream.pause()` / `.resume()` on writer `drain`.
- **Optional fields.** `token_program` and `is_mayhem_mode` are marked optional on the interface — respect them at the type level (`ev.token_program ?? ''`).
- **Error handling.** `stream.on('error', (err: Error) => ...)`. Cancellation triggered by `stream.cancel()` surfaces as `Cancelled` — ignore on shutdown.
- **Rate limits.** Free tier is plenty for `create`. See [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/create/) | [View](../../javascript/create/) | you are here | [View](../../rust/create/) | [View](../../go/create/) | [View](../../csharp/create/) | [View](../../java/create/) |

Other PumpFun streams:
- [Trade](../../trade/) — bonding-curve buys/sells
- [Graduate](../../graduate/) — AMM migrations
- [Transaction](../../transaction/) — raw tx metadata
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
