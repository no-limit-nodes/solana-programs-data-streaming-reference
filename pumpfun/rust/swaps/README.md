# PumpFun Swaps (normalized) — Rust

> Stream PumpFun curve trades as unified `Swap` events — same shape as Raydium, Orca, Meteora, and PumpSwap. One normalizer for all DEXes.

[![Language](https://img.shields.io/badge/language-Rust-blue)]()
[![Runtime](https://img.shields.io/badge/runtime-tokio%20%2B%20tonic-brightgreen)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.pumpfun` — PumpFun curve trades reshaped into the standard `Swap` envelope used across this repo. High volume.

**Sample event:**
```json
{
  "signature": "5nYZg...",
  "slot": "413134509",
  "tx_index": 88,
  "dex": "pumpfun",
  "trader": "8gQGv878...",
  "pool": "8J5Yt9Qy5...",
  "input_mint": "HEXKjnmY...pump",
  "output_mint": "So11111111111111111111111111111111111111112",
  "input_amount_decimal": "2035882.648929",
  "output_amount_decimal": "0.098643439",
  "input_decimals": 6,
  "output_decimals": 9,
  "direction": "sell",
  "net_sol": 0.097305395
}
```

`direction`, `net_sol`, and `is_atomic` are optional.

Full schema: [`docs/schemas.md#swap`](../../../docs/schemas.md#swap)

## Quickstart

```bash
# 1. Install / build
cargo build --release

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
./target/release/swaps
```

**Sample output:**
```text
-> subscribing to prod.mat.solana.program.swaps.pumpfun
slot=413134509  dex=pumpfun  trader=8gQGv878..  in=2035882.648929   out=0.098643439  net_sol=0.097305395
slot=413134509  dex=pumpfun  trader=BwWK17cb..  in=1412843.623124   out=0.012974320  net_sol=0.01297432
slot=413134510  dex=pumpfun  trader=6aXFYXbF..  in=14567675.419377  out=0.458464592  net_sol=0.444644139
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- `build.rs` compiles `stream_service.proto` via `tonic-build`.
- `tokio` + `tonic` + `serde`. The `SwapEvent` struct marks `direction`, `net_sol`, `is_atomic` as `Option<T>`.
- TLS via `ClientTlsConfig::new().with_webpki_roots()`; `x-api-key` via interceptor.
- Stream consumed with `while let Some(msg) = stream.message().await?`.

See [`src/main.rs`](src/main.rs) for the full source.

## Adapting this example

- **Unify all DEXes.** One `Channel`, N clients, N subscriptions — each topic emits the same `Swap` shape. One deserializer, one consumer.
- **Filter by mint.**
  ```rust
  if ev.input_mint != target && ev.output_mint != target { continue; }
  ```
- **Leaderboards.** Aggregate `net_sol` by `trader` in a `HashMap<String, f64>` — `net_sol` is already denominated in SOL.
- **Reconnect on disconnect.** Loop with exponential backoff; the service always resumes from current.

## Production considerations

- **Backpressure.** High volume. Drive the stream with `tokio::select!` and a bounded `mpsc::channel(N)` to your writer task.
- **Optional fields.** `direction`, `net_sol`, `is_atomic` are `Option<T>`. Code already handles missing values.
- **Error handling.** `tonic::Status` propagates via `?`. Match `Code::Unavailable` for retry, ignore `Code::Cancelled` on shutdown.
- **Rate limits.** High-volume. Production aggregators usually need paid tier — see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/swaps/) | [View](../../javascript/swaps/) | [View](../../typescript/swaps/) | you are here | [View](../../go/swaps/) | [View](../../csharp/swaps/) | [View](../../java/swaps/) |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Trade](../../trade/) — bonding-curve buys/sells (raw)
- [Graduate](../../graduate/) — AMM migrations
- [Transaction](../../transaction/) — raw tx metadata

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
