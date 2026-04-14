# Orca Whirlpool Swaps — JavaScript

> Stream every decoded Orca Whirlpool concentrated-liquidity swap on Solana, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-JavaScript-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.orca_whirlpool` — every decoded Whirlpool swap.

**Sample event:**

```json
{
  "signature": "...",
  "slot": "413134960",
  "tx_index": 17,
  "dex": "orca_whirlpool",
  "trader": "...",
  "pool": "...",
  "input_mint": "...",
  "output_mint": "...",
  "input_amount": "49950000",
  "output_amount": "277861103293",
  "input_amount_decimal": "0.049950000",
  "output_amount_decimal": "277861.103292894",
  "input_decimals": 9,
  "output_decimals": 6,
  "direction": true,
  "net_sol": -0.050007009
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
node whirlpool_swaps.js
```

**Sample output:**

```
→ subscribing to prod.mat.solana.program.swaps.orca_whirlpool
slot=413134960  dex=orca_whirlpool  trader=5Jqgtvuv..  in=0.049950000  out=277861.103292894  net_sol=-0.050007009
slot=413134960  dex=orca_whirlpool  trader=CSP4RmB6..  in=0.00432832803  out=0.21032466  net_sol=undefined
slot=413134960  dex=orca_whirlpool  trader=3nMNd89A..  in=0.21032466  out=0.002495429  net_sol=-0.001011
slot=413134960  dex=orca_whirlpool  trader=4ThJXdq1..  in=0.088583682  out=457.943611  net_sol=undefined
```

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- Writes an inlined `stream_service.proto` to a temp dir and loads it with
  `@grpc/proto-loader` at startup. A production project would ship the `.proto`
  alongside source and check it into git.
- `longs: String` in loader options marshals `int64` fields (`slot`, `offset`,
  `timestamp_ms`) as strings — this matches how Solana slot numbers are usually
  serialized and sidesteps JS number-precision loss above 2^53.
- Opens a TLS channel via `grpc.credentials.createSsl()` against
  `stream-1.nln.clr3.org:443`.
- Attaches `NLN_API_KEY` as `x-api-key` metadata on the `Subscribe` call.
- Consumes the server stream via event emitters: `data`, `error`, and `SIGINT`
  cancellation.

See [`whirlpool_swaps.js`](whirlpool_swaps.js) for the source.

## Adapting this example

- **Filter whales:** `if (Number(swap.input_amount_decimal) > 1.0) { ... }`.
- **Track a pool:** `if (swap.pool === '<Whirlpool pool address>') { ... }`.
- **Cross-DEX arb:** pair with [`raydium/javascript/clmm_swaps`](../../../raydium/javascript/clmm_swaps/)
  and [`meteora/javascript/dlmm_swaps`](../../../meteora/javascript/dlmm_swaps/)
  for CLMM-to-CLMM opportunities.
- **Reconnect:** wrap the subscribe call in a loop with exponential backoff on
  the `error` event.

## Production considerations

- **Backpressure:** `@grpc/grpc-js` streams are Node `Readable`s —
  call `stream.pause()` from the `data` handler when a downstream buffer fills
  and `stream.resume()` once drained, rather than letting events queue in memory.
- **Optional fields:** `direction`, `net_sol`, and `is_atomic` may be absent on
  individual events and render as `undefined` — the example prints safely.
- **TLS:** `grpc.credentials.createSsl()` uses the OS root CA store by default.
- **Rate limits:** free tier is enough for this demo;
  see [nolimitnodes.com](https://nolimitnodes.com) for
  production limits.

## More examples

Same task in another language:

- [Python](../../python/whirlpool_swaps/) · [TypeScript](../../typescript/whirlpool_swaps/) · [Rust](../../rust/whirlpool_swaps/) · [Go](../../go/whirlpool_swaps/) · [C#](../../csharp/whirlpool_swaps/) · [Java](../../java/whirlpool_swaps/)

Other CLMM-style DEX streams:

- [Raydium CLMM](../../../raydium/javascript/clmm_swaps/)
- [Meteora DLMM](../../../meteora/javascript/dlmm_swaps/)
- [Cross-DEX firehose](../../../system/javascript/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
