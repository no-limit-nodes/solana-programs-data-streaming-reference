# PumpFun Transaction — JavaScript (Node.js)

> Stream raw PumpFun transaction metadata (compute budget, signer, instruction counts) for custom decoders via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-JavaScript-blue)]()
[![Runtime](https://img.shields.io/badge/runtime-Node.js-brightgreen)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.transaction` — one `PumpfunTransaction` per on-chain tx touching the PumpFun program. Volume is 100+ events/second. **Every field is optional** — designed for decoder pipelines that bring their own instruction parser.

**Sample event:**
```json
{
  "signature": "2yB1YyV2...",
  "slot": "412221650",
  "tx_index": 1135,
  "first_signer": "DwQB2B5x...",
  "num_signers": 1,
  "compute_unit_limit": "300000",
  "compute_unit_price": "0",
  "priority_fee": "0",
  "is_inner_instruction": true,
  "ix_count": 3,
  "iix_count": 10,
  "unique_programs": "..."
}
```

Full schema: [`docs/schemas.md#pumpfuntransaction`](../../../docs/schemas.md#pumpfuntransaction)

## Quickstart

```bash
# 1. Install
npm install

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
node transaction.js
```

**Sample output:**
```text
-> subscribing to prod.rpc.solana.pumpfun.transaction
slot=413130695  sig=4hDaqLqXcXZY..  signer=C7HxZfXE..  ixs=5/3   cu_limit=78000
slot=413130695  sig=2jP6RfmbtuTP..  signer=s7epdqiF..  ixs=4/6   cu_limit=120000
slot=413130695  sig=4XRDZHhypdX8..  signer=BASiC2AX..  ixs=6/4   cu_limit=240000
slot=413130696  sig=4TPQ4rfDmtb2..  signer=6D2YZukV..  ixs=5/14  cu_limit=150000
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- Uses `@grpc/grpc-js` with `@grpc/proto-loader` (no static codegen).
- TLS channel via `grpc.credentials.createSsl()`; `x-api-key` sent as metadata.
- Parses each `payload` Buffer as UTF-8 JSON.
- Renders optional fields as `-` when missing, since every field is optional on `PumpfunTransaction`.
- `SIGINT` calls `stream.cancel()` for a clean cancel.

See [`transaction.js`](transaction.js) for the full source.

## Adapting this example

- **Cheap filter before decode.** Skip anything uninteresting (`cu_limit` too low, wrong signer) before doing your own `getTransaction` lookup — saves RPC credits.
- **Fee analytics.** Histogram `priority_fee` / `compute_unit_price` by slot to profile congestion pricing for the PumpFun program.
- **Save to disk / Kafka / DB.** At 100+ events/sec, batch via a writer queue and respect Node stream backpressure.
- **Reconnect on disconnect.** Exponential backoff; the service always resumes from current.

## Production considerations

- **Backpressure.** Node streams are backpressure-aware; at this volume toggle `stream.pause()` / `.resume()` based on your writer's `drain`. Don't block in `on('data')` handlers.
- **Optional fields.** **All fields are optional.** Guard every access: `ev.compute_unit_limit ?? '-'`. The sample code uses default-to-`'-'` helpers.
- **Error handling.** `stream.on('error', ...)` — retry on transient errors, ignore `Cancelled` on shutdown.
- **Rate limits.** Highest-volume PumpFun stream. Production use typically needs paid tier — see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/transaction/) | you are here | [View](../../typescript/transaction/) | [View](../../rust/transaction/) | [View](../../go/transaction/) | [View](../../csharp/transaction/) | [View](../../java/transaction/) |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Trade](../../trade/) — bonding-curve buys/sells
- [Graduate](../../graduate/) — AMM migrations
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
