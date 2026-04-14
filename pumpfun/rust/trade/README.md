# PumpFun Trade — Rust

> Stream every PumpFun bonding-curve buy and sell in real time via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Rust-blue)]()
[![Runtime](https://img.shields.io/badge/runtime-tokio%20%2B%20tonic-brightgreen)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.trade` — one `TradeEntry` per curve buy/sell. Volume is ~50-100 events/second during active trading.

**Sample event:**
```json
{
  "signature": "CmJ9asPr...",
  "mint": "HEXKjnmY...pump",
  "sol_amount": "390007272",
  "token_amount": "10756340646952",
  "user": "97jv9pj...",
  "virtual_sol_reserves": "33969226759",
  "virtual_token_reserves": "947622394775434",
  "fee": "3705070",
  "creator_fee": "1170022",
  "ix_name": "sell",
  "slot": "413125099",
  "block_time": "1776154470"
}
```

`ix_name` may be absent on older events.

Full schema: [`docs/schemas.md#tradeentry`](../../../docs/schemas.md#tradeentry)

## Quickstart

```bash
# 1. Install / build
cargo build --release

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
./target/release/trade
```

**Sample output:**
```text
-> subscribing to prod.rpc.solana.pumpfun.trade
slot=413130454  mint=Ein9bEvM..  user=55xhd5R2..  sol=462892715   tok=3290807482611    side=buy_exact_sol_in
slot=413130454  mint=HpcqkM5p..  user=HK3J9zTF..  sol=1145203228  tok=17021307054487   side=sell
slot=413130455  mint=2Usa8igY..  user=BwWK17cb..  sol=648654900   tok=15643387923546   side=buy
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- `build.rs` compiles `stream_service.proto` via `tonic-build`.
- `tokio` runtime, `tonic` client, `serde` for JSON decode.
- TLS via `ClientTlsConfig::new().with_webpki_roots()`.
- `x-api-key` injected through an interceptor.
- The `TradeEvent` struct uses `#[serde(default)]` on `ix_name` so older events without it still deserialize.
- Server stream consumed with `while let Some(msg) = stream.message().await?`.

See [`src/main.rs`](src/main.rs) for the full source.

## Adapting this example

- **Parse amounts safely.** `sol_amount` and reserves are stringly-typed numbers larger than `u64::MAX` sometimes — parse into `u128` or `u64` as `ev.sol_amount.parse::<u64>()?`.
- **Watchlist filter.**
  ```rust
  let watch: HashSet<&str> = ["GgGz...", "HK3J..."].into_iter().collect();
  if !watch.contains(ev.user.as_str()) { continue; }
  ```
- **Save to Kafka / DB.** Feed a bounded `tokio::sync::mpsc::channel(8192)` to a writer task. Natural backpressure — if the writer can't keep up, the producer awaits.
- **Reconnect on disconnect.** Loop with exponential backoff; the service always resumes from current.
- **Concurrent topics.** One `Channel`, many client clones. Plan tier caps concurrent streams — see [pricing](https://nolimitnodes.com).

## Production considerations

- **Backpressure.** `stream.message()` is a `futures::Stream`. Drive it with `tokio::select!` alongside a cancel channel and a bounded mpsc for graceful shutdown + backpressure.
- **Optional fields.** `ix_name` needs `#[serde(default)]` or `Option<String>`. `creator_fee_basis_points` can be zero/absent on pre-creator-fee launches.
- **Error handling.** `tonic::Status` propagates via `?`. Match `Code::Unavailable` for retry, ignore `Code::Cancelled` on shutdown.
- **Rate limits.** High-volume. Heavy workloads typically need paid tier — see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/trade/) | [View](../../javascript/trade/) | [View](../../typescript/trade/) | you are here | [View](../../go/trade/) | [View](../../csharp/trade/) | [View](../../java/trade/) |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Graduate](../../graduate/) — AMM migrations
- [Transaction](../../transaction/) — raw tx metadata
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
