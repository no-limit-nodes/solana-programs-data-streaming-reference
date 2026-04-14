# Meteora DLMM Swaps — TypeScript

> Stream every decoded swap on Meteora's DLMM program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-TypeScript-blue)]()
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
npm start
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

- `@grpc/grpc-js` with `createSsl()` for TLS to `stream-1.nln.clr3.org:443`.
- `x-api-key` attached per-call via `grpc.Metadata`.
- Subscribes with `format=JSON`; each response's `payload` is a `Buffer` of UTF-8 JSON, `JSON.parse`d into a typed `SwapEvent`.
- Proto loaded inline via `@grpc/proto-loader` — no codegen step.
- `SIGINT` calls `call.cancel()` for a clean shutdown.

See [`dlmm_swaps.ts`](./dlmm_swaps.ts) for the source.

## Adapting this example

- **Filter large SOL-in swaps:** `if ((swap.net_sol ?? 0) < -10) { ... }`
- **Track a single pool:** `if (swap.pool === '<pool address>') { ... }`
- **Cross-DEX arb:** pair with [`raydium/`](../../../raydium/typescript/clmm_swaps/), [`orca/`](../../../orca/typescript/whirlpool_swaps/), [`pumpswap/`](../../../pumpswap/typescript/swaps/).
- **Reconnect:** catch `'error'` and reconnect with exponential backoff and jitter.

## Production considerations

- **Backpressure:** `ClientReadableStream` is a Node `Readable` — pipe to a bounded transform or pause/resume against your sink.
- **Optional fields:** type `SwapEvent` with `direction?`, `net_sol?`, `is_atomic?` and guard with `??`.
- **TLS:** `createSsl()` uses Node's default CA store; no pinning required.
- **Rate limits:** see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [✓ Python](../../python/dlmm_swaps/) | [✓ JS](../../javascript/dlmm_swaps/) | [✓ Rust](../../rust/dlmm_swaps/) | [✓ Go](../../go/dlmm_swaps/) | [✓ C#](../../csharp/dlmm_swaps/) | [✓ Java](../../java/dlmm_swaps/) |
|---|---|---|---|---|---|

Other Meteora streams:

- [Pools](../pools_swaps/) — legacy constant-product pools
- [DAMM](../damm_swaps/) — newer dynamic AMM

Related DEX streams: [pumpswap](../../../pumpswap/typescript/swaps/) · [raydium clmm](../../../raydium/typescript/clmm_swaps/) · [orca whirlpool](../../../orca/typescript/whirlpool_swaps/) · [cross-DEX firehose](../../../system/typescript/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
