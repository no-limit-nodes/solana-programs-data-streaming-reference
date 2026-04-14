# Meteora DAMM Swaps — Rust

> Stream every decoded swap on Meteora's DAMM program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Rust-blue)]()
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
cargo build --release

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
./target/release/damm_swaps
```

**Sample output:**

```
→ subscribing to prod.mat.solana.program.swaps.meteora_damm
slot=413135059  dex=meteora_damm  trader=HSoF9swX..  in=0.409286905  out=78759.145335  net_sol=Some(-0.409292905)
slot=413135059  dex=meteora_damm  trader=4zBew2bz..  in=98.385218  out=0.000099900  net_sol=Some(9.449e-05)
slot=413135059  dex=meteora_damm  trader=DgVycycX..  in=8414.683250  out=0.006995835  net_sol=Some(0.006990425)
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

| [✓ Python](../../python/damm_swaps/) | [✓ JS](../../javascript/damm_swaps/) | [✓ TS](../../typescript/damm_swaps/) | [✓ Go](../../go/damm_swaps/) | [✓ C#](../../csharp/damm_swaps/) | [✓ Java](../../java/damm_swaps/) |
|---|---|---|---|---|---|

Other Meteora streams:

- [DLMM](../dlmm_swaps/) — flagship dynamic-liquidity market maker
- [Pools](../pools_swaps/) — legacy constant-product pools

Related DEX streams: [pumpswap](../../../pumpswap/rust/swaps/) · [raydium clmm](../../../raydium/rust/clmm_swaps/) · [orca whirlpool](../../../orca/rust/whirlpool_swaps/) · [cross-DEX firehose](../../../system/rust/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
