# PumpFun Graduate — Rust

> Stream PumpFun graduations (bonding curve -> AMM pool migrations) in real time via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Rust-blue)]()
[![Runtime](https://img.shields.io/badge/runtime-tokio%20%2B%20tonic-brightgreen)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.graduate` — one `GraduateEvent` each time a token fills its bonding curve and migrates liquidity to an AMM pool. Low volume (~1-5/min), very high signal.

**Sample event:**
```json
{
  "signature": "2KC4WvYu...",
  "slot": "413125125",
  "tx_index": 563,
  "user": "9C4nRvh...",
  "mint": "8NU1NGvb...pump",
  "mint_amount": "206900000000000",
  "sol_amount": "84990359081",
  "pool_migration_fee": "15000001",
  "bonding_curve": "8W7Dc26w...",
  "timestamp": "1776154480",
  "pool": "rEkeVSg4s..."
}
```

Full schema: [`docs/schemas.md#graduateevent`](../../../docs/schemas.md#graduateevent)

## Quickstart

```bash
# 1. Install / build
cargo build --release

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
./target/release/graduate
```

**Sample output:**
```text
-> subscribing to prod.rpc.solana.pumpfun.graduate
slot=413128440  mint=8NU1NGvb..  pool=rEkeVSg4..  sol=84990359081
slot=413129117  mint=7kFmQxRu..  pool=5aZt1KkT..  sol=85001238410
```

<!-- no live sample captured this run; values from schema reference -->

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- `build.rs` compiles `stream_service.proto` via `tonic-build`.
- `tokio` runtime, `tonic` client, `serde` decodes JSON into a typed `GraduateEvent` struct.
- TLS via `ClientTlsConfig::new().with_webpki_roots()`; `x-api-key` via interceptor.
- Stream consumed with `while let Some(msg) = stream.message().await?`.

See [`src/main.rs`](src/main.rs) for the full source.

## Adapting this example

- **Filter on graduation size.**
  ```rust
  if ev.sol_amount.parse::<u64>().unwrap_or(0) < 90_000_000_000 { continue; }
  ```
- **Fire a webhook.** At this volume, a blocking `reqwest::post(...)` inside the handler is fine. For long-running hooks, spawn a `tokio::task`.
- **Chain with AMM swaps.** Use `ev.pool` to subscribe to the newly-migrated pool on PumpSwap / Raydium.
- **Reconnect on disconnect.** Loop with exponential backoff; the service always resumes from current.

## Production considerations

- **Backpressure.** At ~1-5 events/min, backpressure is moot. Still, drive the stream inside `tokio::select!` with a cancel channel for clean shutdown.
- **Optional fields.** Core fields are usually present; use `Option<T>` on anything you're unsure about.
- **Error handling.** `tonic::Status` propagates via `?`. Match `Code::Unavailable` for retry, ignore `Code::Cancelled` on shutdown.
- **Rate limits.** Free tier is plenty. See [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/graduate/) | [View](../../javascript/graduate/) | [View](../../typescript/graduate/) | you are here | [View](../../go/graduate/) | [View](../../csharp/graduate/) | [View](../../java/graduate/) |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Trade](../../trade/) — bonding-curve buys/sells
- [Transaction](../../transaction/) — raw tx metadata
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
