# PumpFun Transaction — TypeScript

> Stream raw PumpFun transaction metadata (compute budget, signer, instruction counts) for custom decoders via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-TypeScript-blue)]()
[![Runtime](https://img.shields.io/badge/runtime-Node.js%20%2B%20tsx-brightgreen)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.transaction` — one `PumpfunTransaction` per on-chain tx touching the PumpFun program. Volume is 100+ events/second. **Every field is optional** — pair with your own instruction decoder.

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
npm start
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

- `@grpc/grpc-js` + `@grpc/proto-loader`, no static codegen.
- Declares a `TxPayload` interface with **every field optional** — matches the wire format.
- TLS channel; `x-api-key` sent as metadata.
- Parses each `payload` Buffer as UTF-8 JSON, casts to the interface, renders missing fields as `-`.
- `SIGINT` calls `stream.cancel()` for a clean cancel.

See [`transaction.ts`](transaction.ts) for the full source.

## Adapting this example

- **Cheap filter before decode.** Skip boring txs before paying for `getTransaction` / Anchor decode. Save RPC credits.
- **Fee analytics.** Histogram `priority_fee` and `compute_unit_price` by slot to profile congestion pricing for PumpFun.
- **Save to disk / Kafka / DB.** Respect Node stream backpressure and batch writes.
- **Reconnect on disconnect.** Exponential backoff; the service always resumes from current.

## Production considerations

- **Backpressure.** High volume. Prefer `for await (const msg of stream)` or toggle `stream.pause()` / `.resume()` on writer `drain`.
- **Optional fields.** **All fields are optional.** The interface reflects that with `?:` on every property. Use `??` for defaults everywhere.
- **Error handling.** `stream.on('error', (err: Error) => ...)`. Ignore `Cancelled` on shutdown.
- **Rate limits.** Highest-volume PumpFun stream. Production use typically needs paid tier — see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/transaction/) | [View](../../javascript/transaction/) | you are here | [View](../../rust/transaction/) | [View](../../go/transaction/) | [View](../../csharp/transaction/) | [View](../../java/transaction/) |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Trade](../../trade/) — bonding-curve buys/sells
- [Graduate](../../graduate/) — AMM migrations
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
