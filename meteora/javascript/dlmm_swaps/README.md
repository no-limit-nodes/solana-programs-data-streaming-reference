# Meteora DLMM Swaps — JavaScript

> Stream every decoded swap on Meteora's DLMM program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-JavaScript-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.meteora_dlmm` — every swap on Meteora's Dynamic Liquidity Market Maker, the flagship high-volume DEX.

**Sample event:**

```json
{
  "signature": "...",
  "slot": "413135049",
  "tx_index": 3,
  "dex": "meteora_dlmm",
  "trader": "HQE876dG...",
  "pool": "...",
  "input_amount": "49400000",
  "output_amount": "9527",
  "direction": true,
  "input_mint": "...",
  "output_mint": "...",
  "input_amount_decimal": "0.049400",
  "output_amount_decimal": "0.000009527",
  "input_decimals": 9,
  "output_decimals": 6,
  "net_sol": -5.001e-06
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
node dlmm_swaps.js
```

**Sample output:**

```
→ subscribing to prod.mat.solana.program.swaps.meteora_dlmm
slot=413135049  dex=meteora_dlmm  trader=HQE876dG..  in=0.049400  out=0.000009527  net_sol=-5.001e-06
slot=413135049  dex=meteora_dlmm  trader=CoytskTK..  in=219.745123  out=257.642671  net_sol=-5.001e-06
slot=413135049  dex=meteora_dlmm  trader=HU23r7Uo..  in=7038.956737  out=0.024187211  net_sol=null
```

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- Uses `@grpc/grpc-js` with `grpc.credentials.createSsl()` for TLS to `stream-1.nln.clr3.org:443`.
- Adds `x-api-key` via a per-call `grpc.Metadata` object.
- Subscribes with `format=JSON`; each response's `payload` is a `Buffer` of UTF-8 JSON.
- Loads the `.proto` from an inlined string via `@grpc/proto-loader`.
- `SIGINT` cancels the call and exits cleanly.

See [`dlmm_swaps.js`](./dlmm_swaps.js) for the source.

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

| [✓ Python](../../python/dlmm_swaps/) | [✓ TS](../../typescript/dlmm_swaps/) | [✓ Rust](../../rust/dlmm_swaps/) | [✓ Go](../../go/dlmm_swaps/) | [✓ C#](../../csharp/dlmm_swaps/) | [✓ Java](../../java/dlmm_swaps/) |
|---|---|---|---|---|---|

Other Meteora streams:

- [Pools](../pools_swaps/) — legacy constant-product pools
- [DAMM](../damm_swaps/) — newer dynamic AMM

Related DEX streams: [pumpswap](../../../pumpswap/javascript/swaps/) · [raydium clmm](../../../raydium/javascript/clmm_swaps/) · [orca whirlpool](../../../orca/javascript/whirlpool_swaps/) · [cross-DEX firehose](../../../system/javascript/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
