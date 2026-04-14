# Meteora Pools Swaps — TypeScript

> Stream every decoded swap on Meteora's Pools program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-TypeScript-blue)]()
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
npm start
```

**Sample output:**

```
→ subscribing to prod.mat.solana.program.swaps.meteora_pools
(no events during this capture window)
```

> **Note on volume:** Meteora's legacy Pools program is currently low activity — the stream may be quiet for extended periods. The code is correct; the program is simply idle. For a live-by-default demo try [DLMM](../dlmm_swaps/) or [DAMM](../damm_swaps/).

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- `@grpc/grpc-js` with `createSsl()` for TLS to `stream-1.nln.clr3.org:443`.
- `x-api-key` attached per-call via `grpc.Metadata`.
- Subscribes with `format=JSON`; each response's `payload` is a `Buffer` of UTF-8 JSON, `JSON.parse`d into a typed `SwapEvent`.
- Proto loaded inline via `@grpc/proto-loader` — no codegen step.
- `SIGINT` calls `call.cancel()` for a clean shutdown.

See [`pools_swaps.ts`](./pools_swaps.ts) for the source.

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

| [✓ Python](../../python/pools_swaps/) | [✓ JS](../../javascript/pools_swaps/) | [✓ Rust](../../rust/pools_swaps/) | [✓ Go](../../go/pools_swaps/) | [✓ C#](../../csharp/pools_swaps/) | [✓ Java](../../java/pools_swaps/) |
|---|---|---|---|---|---|

Other Meteora streams:

- [DLMM](../dlmm_swaps/) — flagship dynamic-liquidity market maker
- [DAMM](../damm_swaps/) — newer dynamic AMM

Related DEX streams: [pumpswap](../../../pumpswap/typescript/swaps/) · [raydium clmm](../../../raydium/typescript/clmm_swaps/) · [orca whirlpool](../../../orca/typescript/whirlpool_swaps/) · [cross-DEX firehose](../../../system/typescript/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
