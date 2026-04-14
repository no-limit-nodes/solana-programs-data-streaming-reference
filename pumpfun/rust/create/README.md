# PumpFun Create — Rust

> Stream new PumpFun token launches (mint, name, symbol, creator) in real time via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Rust-blue)]()
[![Runtime](https://img.shields.io/badge/runtime-tokio%20%2B%20tonic-brightgreen)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.create` — one `CreateEntry` per new token minted on PumpFun. Volume is ~1-5/min, bursty around promoted launches.

**Sample event:**
```json
{
  "signature": "4p2ajDW5...",
  "bonding_curve": "8J5Yt9Qy5...",
  "creator": "Ggv9eQ...",
  "mint": "9FYVRJAFa...pump",
  "name": "the nick Pirate",
  "symbol": "CAT",
  "uri": "https://ipfs.io/ipfs/bafk...",
  "slot": "413125217",
  "block_time": "1776154516"
}
```

Full schema: [`docs/schemas.md#createentry`](../../../docs/schemas.md#createentry)

## Quickstart

```bash
# 1. Install / build
cargo build --release

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
./target/release/create
```

**Sample output:**
```text
-> subscribing to prod.rpc.solana.pumpfun.create
slot=413130253  name=WE ALL EAT       symbol=LASTSUPPER  mint=gD3yeiki..  creator=AUZdBz58..
slot=413130261  name=UnstoppableLeak  symbol=unstopleak  mint=EBiPM8E6..  creator=9m8UjuXJ..
slot=413130266  name=crypto x         symbol= b          mint=6w8depGV..  creator=Fun8omY5..
slot=413130276  name=PATCHED METHOD   symbol=METHOD      mint=cfBE9Z5D..  creator=5ZDoj84t..
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- `build.rs` compiles `stream_service.proto` into Rust via `tonic-build`.
- `tokio` multi-threaded runtime; `tonic` for the gRPC client.
- TLS via `ClientTlsConfig::new().with_webpki_roots()` — no OpenSSL.
- `x-api-key` injected via `tonic::service::Interceptor` so every RPC is authed.
- `serde::Deserialize` struct (`CreateEvent`) decodes the JSON payload with zero allocations beyond the strings.
- Stream consumed with `while let Some(msg) = stream.message().await?`.

See [`src/main.rs`](src/main.rs) for the full source.

## Adapting this example

- **Widen the struct.** Add fields you care about to `CreateEvent`:
  ```rust
  #[derive(Deserialize)]
  struct CreateEvent {
      // ...
      uri: String,
      #[serde(default)]
      is_mayhem_mode: bool,
  }
  ```
- **Filter client-side.**
  ```rust
  if ev.symbol.is_empty() || ev.name.is_empty() { continue; }
  ```
- **Save to disk / Kafka / DB.** Push events through a bounded `tokio::sync::mpsc` channel to a writer task. Decouple network from processing.
- **Reconnect on disconnect.** Wrap the subscribe loop in `loop { ... tokio::time::sleep(backoff).await }`; the service always resumes from current.
- **Concurrent topics.** One `Channel`, many `StreamServiceClient::with_interceptor` clones. Plan tier caps concurrent streams — see [pricing](https://nolimitnodes.com).

## Production considerations

- **Backpressure.** `stream.message()` is a `futures::Stream`. For graceful shutdown, run it inside `tokio::select!` with a cancel channel. To slow down a runaway producer, use a bounded `mpsc::channel(N)` — `send().await` provides natural backpressure.
- **Optional fields.** Use `Option<T>` or `#[serde(default)]` on fields that may be absent (`is_mayhem_mode`, `token_program`).
- **Error handling.** `tonic::Status` bubbles up through `?`. Match on `status.code() == Code::Unavailable` to retry; ignore `Code::Cancelled` on shutdown.
- **Rate limits.** Free tier is plenty for `create`. See [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/create/) | [View](../../javascript/create/) | [View](../../typescript/create/) | you are here | [View](../../go/create/) | [View](../../csharp/create/) | [View](../../java/create/) |

Other PumpFun streams:
- [Trade](../../trade/) — bonding-curve buys/sells
- [Graduate](../../graduate/) — AMM migrations
- [Transaction](../../transaction/) — raw tx metadata
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
