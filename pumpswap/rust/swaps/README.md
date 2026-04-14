# PumpSwap Swaps — Rust

> Stream every decoded PumpSwap AMM swap on Solana in real time, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Rust-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.pumpswap` — every decoded swap on the PumpSwap AMM program, where PumpFun tokens trade after graduation. Volume runs ~5-10 swaps/s at peak.

**Sample event:**
```json
{"signature":"...","slot":"413095415","tx_index":720,"dex":"pumpswap","trader":"AWaD63Jg8...","pool":"FxyiyAxFf...","input_amount":"7591754643","output_amount":"5874421992039","direction":true,"input_mint":"So11...112","output_mint":"DgCbAU5J...","input_amount_decimal":"7.591754643","output_amount_decimal":"5874421.992039","input_decimals":9,"output_decimals":6,"net_sol":-7.591764643}
```

Full schema: [`docs/schemas.md#swap`](../../../docs/schemas.md#swap)

## Quickstart

```bash
# 1. Install (builds tonic + prost stubs from stream_service.proto)
cargo build --release

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
./target/release/swaps
```

**Sample output:**
```
→ subscribing to prod.mat.solana.program.swaps.pumpswap
slot=413134783  dex=pumpswap  trader=2HGvmBdL..  in=0.004190419  out=5442.509847    net_sol=-0.008174185
slot=413134783  dex=pumpswap  trader=CVn1LbZ2..  in=0.553907021  out=177007.235149  net_sol=-0.56208908
slot=413134783  dex=pumpswap  trader=AMe2YYbr..  in=3776130.000000  out=2.856276754  net_sol=2.856265754
slot=413134783  dex=pumpswap  trader=D5szuGqZ..  in=0.669401540  out=864519.700838  net_sol=-0.68136784
slot=413134783  dex=pumpswap  trader=7JEB9jTW..  in=0.405138338  out=540459.191854  net_sol=-0.41208508
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com).

## How it works

- `build.rs` compiles `stream_service.proto` with `tonic-build`; `main.rs` pulls the generated client into `mod nln_stream`.
- Opens a TLS channel to `https://stream-1.nln.clr3.org:443` with `ClientTlsConfig::new().with_webpki_roots()` — no system trust store needed.
- Installs a tonic interceptor that injects `x-api-key` metadata on every RPC.
- Calls `client.subscribe(...)` and drains the returned `Streaming<SubscribeResponse>` with `stream.message().await?`.
- `serde_json::from_slice` parses each `payload` directly into a `Swap` struct. `#[derive(Deserialize)]` keeps it one line.

See [`src/main.rs`](./src/main.rs) for the source.

## Adapting this example

- **Filter client-side** — e.g. only buys of 10 SOL or more. Add the field to the struct as `Option<f64>` and:
  ```rust
  if matches!(swap.net_sol, Some(n) if n <= -10.0) {
      handle(&swap);
  }
  ```
- **Track a specific pool** — deserialise `pool: String` and compare against a constant.
- **Compare against other DEXes** — pair with `raydium/`, `orca/`, `meteora/` streams for cross-DEX arb; join on `input_mint` / `output_mint`.
- **Reconnect on disconnect** — wrap the `subscribe` + consume loop in a `loop { ... }` with `tokio::time::sleep` + exponential backoff on `tonic::Status`.

## Production considerations

- **Backpressure.** `tonic::Streaming<T>` implements `futures::Stream`. For high-volume topics like PumpSwap, pipe it through `tokio::sync::mpsc` into N worker tasks; use `tokio::select!` with a cancel channel to shut down cleanly.
- **Optional fields.** `direction`, `net_sol`, and `is_atomic` may be absent — declare them as `Option<T>` with `#[serde(default)]` to avoid `missing field` errors.
- **TLS.** `with_webpki_roots()` bundles Mozilla's CA list — no OS config needed. Switch to `with_native_roots()` if you need the system trust store.
- **Error handling.** `tonic::Status::code()` distinguishes `Unauthenticated` (bad key), `Unavailable` (transient), `Cancelled` (clean shutdown).
- **Rate limits.** Free tier is rate-limited, not feature-limited. See [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [Python](../../python/swaps/) | [JS](../../javascript/swaps/) | [TS](../../typescript/swaps/) | Rust | [Go](../../go/swaps/) | [C#](../../csharp/swaps/) | [Java](../../java/swaps/) |
|---|---|---|---|---|---|---|
| View → | View → | View → | ✓ (you are here) | View → | View → | View → |

Related streams:
- [PumpFun bonding-curve trades](../../../pumpfun/rust/trade/)
- [PumpFun graduations](../../../pumpfun/rust/graduate/)
- [Raydium AMM v4 swaps](../../../raydium/rust/amm_v4_swaps/)
- [Orca Whirlpool swaps](../../../orca/rust/whirlpool_swaps/)
- [Meteora DLMM swaps](../../../meteora/rust/dlmm_swaps/)
- [Cross-DEX swap firehose](../../../system/rust/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
