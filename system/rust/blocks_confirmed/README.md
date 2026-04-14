# Confirmed Blocks — Rust

> Stream one event per Solana slot with slot number and transaction count, using NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Rust-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.system.blocks-confirmed` — one message per confirmed Solana slot, ~2-3 per second.

**Sample event:**
```json
{"slot": "413130534", "tx_count": "1101"}
```

Full schema reference: [`docs/schemas.md#block`](../../../docs/schemas.md#block)

## Quickstart

```bash
# 1. Build (tonic + prost compile the proto via build.rs)
cargo build --release

# 2. Export your NoLimitNodes API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
./target/release/blocks_confirmed
```

**Sample output:**
```
→ subscribing to prod.rpc.solana.system.blocks-confirmed
slot= 413130534  txs= 1101  ts=1776156614554  offset=9577432
slot= 413130535  txs= 1264  ts=1776156614875  offset=9577433
slot= 413130536  txs= 1157  ts=1776156615348  offset=9577434
```

> Don't have a key yet? Grab one free at [nolimitnodes.com](https://nolimitnodes.com).

## How it works

- `build.rs` runs `tonic_build` to compile `stream_service.proto` into Rust types at build time.
- Opens a tonic `Channel` to `stream-1.nln.clr3.org:443` configured with `ClientTlsConfig::with_native_roots()`.
- An interceptor injects `x-api-key` into every request's metadata.
- Calls `subscribe(SubscribeRequest { topic, format: Json })` and awaits a `tonic::Streaming<SubscribeResponse>`.
- Each `payload` is parsed with `serde_json` into a typed `Block { slot, tx_count }` struct.

See [`src/main.rs`](./src/main.rs) for the full source (~90 lines).

## Adapting this example

Common tweaks:

- **Filter in-stream** — only process busy blocks:
  ```rust
  if block.tx_count.parse::<u64>().unwrap_or(0) >= 2000 {
      handle(&block);
  }
  ```
- **Reconnect on disconnect** — wrap the tonic call in a `loop` with `tokio::time::sleep` backoff on `Err(status)`. Distinguish `Code::Unauthenticated` (terminal) from `Code::Unavailable` (retryable).
- **Multiple topics** — clone the `Channel` (cheap, it's `Arc`-wrapped) and spawn one `tokio::task` per topic. Your API key supports multiple concurrent streams up to your plan tier.

## Production considerations

- **Backpressure** — tonic streams are `futures::Stream`s; `while let Some(msg) = stream.message().await?` naturally applies async backpressure. For graceful shutdown, combine with `tokio::select!` and a `tokio::signal::ctrl_c()` future.
- **TLS / certs** — uses `webpki-roots` via tonic's native-roots feature. No local cert bundle required.
- **Error handling** — RPC failures surface as `tonic::Status`; inspect `.code()` (`Code::Unauthenticated`, `Code::Unavailable`, `Code::Cancelled`). Clean stream end returns `Ok(None)`.
- **Rate limits** — see your plan at [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [Python](../../python/blocks_confirmed/) | [JS](../../javascript/blocks_confirmed/) | [TS](../../typescript/blocks_confirmed/) | Rust | [Go](../../go/blocks_confirmed/) | [C#](../../csharp/blocks_confirmed/) | [Java](../../java/blocks_confirmed/) |
|---|---|---|---|---|---|---|
| View → | View → | View → | ✓ (you are here) | View → | View → | View → |

Other system topics:
- [Transfers](../transfers/) — every SOL + SPL transfer network-wide
- [Swaps (partitionless firehose)](../swaps_partitionless/) — every DEX trade in one stream

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
