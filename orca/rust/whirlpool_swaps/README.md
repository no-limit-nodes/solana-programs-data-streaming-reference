# Orca Whirlpool Swaps — Rust

> Stream every decoded Orca Whirlpool concentrated-liquidity swap on Solana, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Rust-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.orca_whirlpool` — every decoded Whirlpool swap.

**Sample event:**

```json
{
  "signature": "...",
  "slot": "413135042",
  "tx_index": 4,
  "dex": "orca_whirlpool",
  "trader": "...",
  "pool": "...",
  "input_mint": "...",
  "output_mint": "...",
  "input_amount": "86013",
  "output_amount": "783327",
  "input_amount_decimal": "0.086013",
  "output_amount_decimal": "0.000783327",
  "input_decimals": 6,
  "output_decimals": 9,
  "direction": true
}
```

Full schema: [`docs/schemas.md#swap`](../../../docs/schemas.md#swap)

## Quickstart

```bash
# 1. Install (one-time; compiles tonic + friends)
cargo build --release

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
./target/release/whirlpool_swaps
```

**Sample output:**

```
→ subscribing to prod.mat.solana.program.swaps.orca_whirlpool
slot=413135042  dex=orca_whirlpool  trader=D2G7dVp1..  in=0.086013  out=0.000783327  net_sol=None
slot=413135042  dex=orca_whirlpool  trader=2JZuSCbe..  in=0.000783327  out=0.000844625  net_sol=None
slot=413135043  dex=orca_whirlpool  trader=5Jqgtvuv..  in=0.049950000  out=275010.490930420  net_sol=-0.050009349
slot=413135043  dex=orca_whirlpool  trader=EMFepP5H..  in=0.00003606  out=0.086236  net_sol=-0.00100522
```

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- `build.rs` compiles `stream_service.proto` into generated stubs under
  `OUT_DIR`; `tonic::include_proto!("nln.stream.v1")` pulls them into the
  `nln_stream` module at compile time.
- Opens a TLS channel with `ClientTlsConfig::new().with_webpki_roots()` — no
  system trust store required, certs are bundled with the binary.
- Attaches `NLN_API_KEY` as `x-api-key` metadata on every RPC via a
  `with_interceptor` closure, so you never have to thread the key through call
  sites.
- Requests `format=JSON`; each `SubscribeResponse.payload` is UTF-8 JSON bytes
  that `serde_json::from_slice` deserializes into the local `Swap` struct.
- Consumes the stream with `while let Some(msg) = stream.message().await?`
  inside a `#[tokio::main]` runtime.

See [`src/main.rs`](src/main.rs) for the source.

## Adapting this example

- **Filter whales:** parse `input_amount_decimal` with `str::parse::<f64>()` and
  compare before printing.
- **Track a pool:** add `pool: String` to `Swap` and `if swap.pool == "<addr>"`.
- **Cross-DEX arb:** pair with [`raydium/rust/clmm_swaps`](../../../raydium/rust/clmm_swaps/)
  and [`meteora/rust/dlmm_swaps`](../../../meteora/rust/dlmm_swaps/) for
  CLMM-to-CLMM opportunities.
- **Reconnect:** wrap the subscribe loop in `loop { ... }` with exponential
  backoff (e.g. `tokio::time::sleep`) on transport errors.

## Production considerations

- **Backpressure:** `stream.message()` returns a `futures::Stream` under the
  hood — fan out to a bounded `tokio::sync::mpsc` channel and await
  `tx.send(...)` so producers slow down when consumers lag. Use `tokio::select!`
  to race the stream against a shutdown signal for graceful drains.
- **Optional fields:** `net_sol` is `Option<f64>` in the struct; `direction`
  and `is_atomic` can be added the same way. Serde silently tolerates missing
  fields typed as `Option<T>`.
- **TLS:** `with_webpki_roots()` avoids depending on the host's trust store,
  which is useful in minimal containers.
- **Rate limits:** free tier is enough for this demo;
  see [nolimitnodes.com](https://nolimitnodes.com) for
  production limits.

## More examples

Same task in another language:

- [Python](../../python/whirlpool_swaps/) · [JavaScript](../../javascript/whirlpool_swaps/) · [TypeScript](../../typescript/whirlpool_swaps/) · [Go](../../go/whirlpool_swaps/) · [C#](../../csharp/whirlpool_swaps/) · [Java](../../java/whirlpool_swaps/)

Other CLMM-style DEX streams:

- [Raydium CLMM](../../../raydium/rust/clmm_swaps/)
- [Meteora DLMM](../../../meteora/rust/dlmm_swaps/)
- [Cross-DEX firehose](../../../system/rust/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
