# Orca Whirlpool Swaps — TypeScript

> Stream every decoded Orca Whirlpool concentrated-liquidity swap on Solana, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-TypeScript-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.orca_whirlpool` — every decoded Whirlpool swap.

**Sample event:**

```json
{
  "signature": "...",
  "slot": "413134971",
  "tx_index": 9,
  "dex": "orca_whirlpool",
  "trader": "...",
  "pool": "...",
  "input_mint": "...",
  "output_mint": "...",
  "input_amount": "1487621",
  "output_amount": "843123436",
  "input_amount_decimal": "1.487621",
  "output_amount_decimal": "843.123436",
  "input_decimals": 6,
  "output_decimals": 6,
  "direction": true,
  "net_sol": -0.000086001
}
```

Full schema: [`docs/schemas.md#swap`](../../../docs/schemas.md#swap)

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

```
→ subscribing to prod.mat.solana.program.swaps.orca_whirlpool
slot=413134971  dex=orca_whirlpool  trader=FUiNcjBo..  in=1.487621  out=843.123436  net_sol=-0.000086001
slot=413134971  dex=orca_whirlpool  trader=3avucaB4..  in=0.100000000  out=0.093432102  net_sol=-0.100012937
slot=413134972  dex=orca_whirlpool  trader=3ESUFCnR..  in=0.094892  out=0.002014  net_sol=undefined
slot=413134975  dex=orca_whirlpool  trader=AVcKntHt..  in=0.003273270  out=0.282338  net_sol=undefined
```

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- Writes an inlined `stream_service.proto` to a temp dir and loads it with
  `@grpc/proto-loader`. A production project would ship the `.proto` next to
  source and generate types with `ts-proto` or `protoc-gen-ts`.
- Declares a `SwapPayload` interface matching the on-wire JSON so the event
  handler gets full autocompletion and type-checking.
- `longs: String` marshals `int64` fields (`slot`, `offset`, `timestamp_ms`)
  as strings — this sidesteps JS number-precision loss above 2^53 and keeps
  slot numbers usable as map keys.
- Opens a TLS channel via `grpc.credentials.createSsl()` against
  `stream-1.nln.clr3.org:443`.
- Attaches `NLN_API_KEY` as `x-api-key` metadata on the `Subscribe` call.
- Consumes the server stream via `data`, `error`, and `SIGINT` handlers.

See [`whirlpool_swaps.ts`](whirlpool_swaps.ts) for the source.

## Adapting this example

- **Filter whales:** `if (Number(swap.input_amount_decimal) > 1.0) { ... }`.
- **Track a pool:** `if (swap.pool === '<Whirlpool pool address>') { ... }`.
- **Cross-DEX arb:** pair with [`raydium/typescript/clmm_swaps`](../../../raydium/typescript/clmm_swaps/)
  and [`meteora/typescript/dlmm_swaps`](../../../meteora/typescript/dlmm_swaps/)
  for CLMM-to-CLMM opportunities.
- **Reconnect:** wrap subscription in a loop with exponential backoff on
  `error`.

## Production considerations

- **Backpressure:** `@grpc/grpc-js` response streams are Node `Readable`s —
  call `stream.pause()` / `stream.resume()` around downstream buffers rather
  than letting events queue in memory.
- **Optional fields:** `direction`, `net_sol`, and `is_atomic` are typed as
  optional on `SwapPayload` and render as `undefined` when absent.
- **TLS:** `grpc.credentials.createSsl()` uses the OS root CA store.
- **Rate limits:** free tier is enough for this demo;
  see [nolimitnodes.com](https://nolimitnodes.com) for
  production limits.

## More examples

Same task in another language:

- [Python](../../python/whirlpool_swaps/) · [JavaScript](../../javascript/whirlpool_swaps/) · [Rust](../../rust/whirlpool_swaps/) · [Go](../../go/whirlpool_swaps/) · [C#](../../csharp/whirlpool_swaps/) · [Java](../../java/whirlpool_swaps/)

Other CLMM-style DEX streams:

- [Raydium CLMM](../../../raydium/typescript/clmm_swaps/)
- [Meteora DLMM](../../../meteora/typescript/dlmm_swaps/)
- [Cross-DEX firehose](../../../system/typescript/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
