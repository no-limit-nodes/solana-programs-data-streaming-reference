# Meteora DAMM Swaps — JavaScript

> Stream every decoded swap on Meteora's DAMM program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-JavaScript-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.meteora_damm` — every swap on Meteora's Dynamic AMM program (the newer DAMM).

**Sample event:**

```json
{
  "signature": "...",
  "slot": "413135059",
  "tx_index": 1,
  "dex": "meteora_damm",
  "trader": "HSoF9swX...",
  "pool": "...",
  "input_amount": "409286905",
  "output_amount": "78759145335",
  "direction": true,
  "input_mint": "...",
  "output_mint": "...",
  "input_amount_decimal": "0.409286905",
  "output_amount_decimal": "78759.145335",
  "input_decimals": 9,
  "output_decimals": 6,
  "net_sol": -0.409292905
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
node damm_swaps.js
```

**Sample output:**

```
→ subscribing to prod.mat.solana.program.swaps.meteora_damm
slot=413135059  dex=meteora_damm  trader=HSoF9swX..  in=0.409286905  out=78759.145335  net_sol=-0.409292905
slot=413135059  dex=meteora_damm  trader=4zBew2bz..  in=98.385218  out=0.000099900  net_sol=0.00009449
slot=413135059  dex=meteora_damm  trader=DgVycycX..  in=8414.683250  out=0.006995835  net_sol=0.006990425
```

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- Uses `@grpc/grpc-js` with `grpc.credentials.createSsl()` for TLS to `stream-1.nln.clr3.org:443`.
- Adds `x-api-key` via a per-call `grpc.Metadata` object.
- Subscribes with `format=JSON`; each response's `payload` is a `Buffer` of UTF-8 JSON.
- Loads the `.proto` from an inlined string via `@grpc/proto-loader`.
- `SIGINT` cancels the call and exits cleanly.

See [`damm_swaps.js`](./damm_swaps.js) for the source.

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

| [✓ Python](../../python/damm_swaps/) | [✓ TS](../../typescript/damm_swaps/) | [✓ Rust](../../rust/damm_swaps/) | [✓ Go](../../go/damm_swaps/) | [✓ C#](../../csharp/damm_swaps/) | [✓ Java](../../java/damm_swaps/) |
|---|---|---|---|---|---|

Other Meteora streams:

- [DLMM](../dlmm_swaps/) — flagship dynamic-liquidity market maker
- [Pools](../pools_swaps/) — legacy constant-product pools

Related DEX streams: [pumpswap](../../../pumpswap/javascript/swaps/) · [raydium clmm](../../../raydium/javascript/clmm_swaps/) · [orca whirlpool](../../../orca/javascript/whirlpool_swaps/) · [cross-DEX firehose](../../../system/javascript/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
