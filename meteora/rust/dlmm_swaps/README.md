# Meteora DLMM Swaps — Rust

> Stream every decoded swap on Meteora's DLMM program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Rust-blue)]()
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
cargo build --release

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
./target/release/dlmm_swaps
```

**Sample output:**

```
→ subscribing to prod.mat.solana.program.swaps.meteora_dlmm
slot=413135049  dex=meteora_dlmm  trader=HQE876dG..  in=0.049400  out=0.000009527  net_sol=Some(-5.001e-06)
slot=413135049  dex=meteora_dlmm  trader=CoytskTK..  in=219.745123  out=257.642671  net_sol=Some(-5.001e-06)
slot=413135049  dex=meteora_dlmm  trader=HU23r7Uo..  in=7038.956737  out=0.024187211  net_sol=None
```

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- `tonic` client with `tls-webpki-roots` for TLS to `stream-1.nln.clr3.org:443`.
- `x-api-key` added to request metadata via a `tonic::Request`.
- `build.rs` compiles `stream_service.proto` with `tonic-build`.
- Consumes the server stream as a `futures::Stream` inside a `tokio::select!` so `SIGINT` interrupts cleanly.
- Each `payload` is UTF-8 JSON; decoded into a `serde::Deserialize` `SwapEvent`.

See [`src/main.rs`](./src/main.rs) for the source.

## Adapting this example

- **Filter large SOL-in swaps:** `if swap.net_sol.unwrap_or(0.0) < -10.0 { ... }`
- **Track a single pool:** `if swap.pool == "<pool address>" { ... }`
- **Cross-DEX arb:** pair with [`raydium/`](../../../raydium/rust/clmm_swaps/), [`orca/`](../../../orca/rust/whirlpool_swaps/), [`pumpswap/`](../../../pumpswap/rust/swaps/).
- **Reconnect:** wrap the `subscribe` call in a loop with `tokio::time::sleep` for exponential backoff on `tonic::Status`.

## Production considerations

- **Backpressure:** use `futures::Stream` with `tokio::select!`, or forward into an `mpsc` channel with a bounded capacity.
- **Optional fields:** `direction`, `net_sol`, `is_atomic` are `Option<T>` in the `SwapEvent` struct.
- **TLS:** `tls-webpki-roots` feature bundles Mozilla CAs — no system dependency.
- **Rate limits:** see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [✓ Python](../../python/dlmm_swaps/) | [✓ JS](../../javascript/dlmm_swaps/) | [✓ TS](../../typescript/dlmm_swaps/) | [✓ Go](../../go/dlmm_swaps/) | [✓ C#](../../csharp/dlmm_swaps/) | [✓ Java](../../java/dlmm_swaps/) |
|---|---|---|---|---|---|

Other Meteora streams:

- [Pools](../pools_swaps/) — legacy constant-product pools
- [DAMM](../damm_swaps/) — newer dynamic AMM

Related DEX streams: [pumpswap](../../../pumpswap/rust/swaps/) · [raydium clmm](../../../raydium/rust/clmm_swaps/) · [orca whirlpool](../../../orca/rust/whirlpool_swaps/) · [cross-DEX firehose](../../../system/rust/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
