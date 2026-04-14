# Meteora Pools Swaps — JavaScript

> Stream every decoded swap on Meteora's Pools program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-JavaScript-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.meteora_pools` — every swap on Meteora's classic constant-product Pools program (low-volume legacy).

**Sample event:**

<!-- pools_swaps is sparse; live sample not captured -->

```json
{
  "signature": "...",
  "slot": "...",
  "tx_index": 0,
  "dex": "meteora_pools",
  "trader": "...",
  "pool": "...",
  "input_amount": "...",
  "output_amount": "...",
  "direction": true,
  "input_mint": "...",
  "output_mint": "...",
  "input_amount_decimal": "...",
  "output_amount_decimal": "...",
  "input_decimals": 9,
  "output_decimals": 6,
  "net_sol": -0.3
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
node pools_swaps.js
```

**Sample output:**

```
→ subscribing to prod.mat.solana.program.swaps.meteora_pools
(no events during this capture window)
```

> **Note on volume:** Meteora's legacy Pools program is currently low activity — the stream may be quiet for extended periods. The code is correct; the program is simply idle. For a live-by-default demo try [DLMM](../dlmm_swaps/) or [DAMM](../damm_swaps/).

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- Uses `@grpc/grpc-js` with `grpc.credentials.createSsl()` for TLS to `stream-1.nln.clr3.org:443`.
- Adds `x-api-key` via a per-call `grpc.Metadata` object.
- Subscribes with `format=JSON`; each response's `payload` is a `Buffer` of UTF-8 JSON.
- Loads the `.proto` from an inlined string via `@grpc/proto-loader`.
- `SIGINT` cancels the call and exits cleanly.

See [`pools_swaps.js`](./pools_swaps.js) for the source.

## Adapting this example

- **Filter large SOL-in swaps:** `if ((swap.net_sol ?? 0) < -10) { ... }`
- **Track a single pool:** `if (swap.pool === '<pool address>') { ... }`
- **Cross-DEX arb:** pair with [`raydium/`](../../../raydium/javascript/clmm_swaps/), [`orca/`](../../../orca/javascript/whirlpool_swaps/), [`pumpswap/`](../../../pumpswap/javascript/swaps/).
- **Reconnect:** on `'error'` / `'end'`, reconnect with exponential backoff and jitter.

## Production considerations

- **Backpressure:** the `data` stream emits at line rate. If you forward to a slower sink, use a bounded queue or `pause()` / `resume()` the call.
- **Optional fields:** `direction`, `net_sol`, `is_atomic` may be absent — use `??` defaults.
- **TLS:** `grpc.credentials.createSsl()` uses Node's default CA store.
- **Rate limits:** see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [✓ Python](../../python/pools_swaps/) | [✓ TS](../../typescript/pools_swaps/) | [✓ Rust](../../rust/pools_swaps/) | [✓ Go](../../go/pools_swaps/) | [✓ C#](../../csharp/pools_swaps/) | [✓ Java](../../java/pools_swaps/) |
|---|---|---|---|---|---|

Other Meteora streams:

- [DLMM](../dlmm_swaps/) — flagship dynamic-liquidity market maker
- [DAMM](../damm_swaps/) — newer dynamic AMM

Related DEX streams: [pumpswap](../../../pumpswap/javascript/swaps/) · [raydium clmm](../../../raydium/javascript/clmm_swaps/) · [orca whirlpool](../../../orca/javascript/whirlpool_swaps/) · [cross-DEX firehose](../../../system/javascript/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
