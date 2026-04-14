# Transfers — Rust

> Stream every native SOL and SPL token transfer across the entire Solana network, using NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Rust-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.system.transfers` — every SOL and SPL token transfer network-wide. Volume is high: thousands of events per second at peak.

**Sample event:**
```json
{
  "signature": "5X1kRWv...",
  "tx_index": "1034",
  "slot": "412708443",
  "from_wallet": "H8wcjKfQc...",
  "to_wallet": "862wYuE...",
  "amount": "247727",
  "token_address": "So11111...1112",
  "instruction_index": 15
}
```

Full schema reference: [`docs/schemas.md#transferentry`](../../../docs/schemas.md#transferentry)

## Quickstart

```bash
# 1. Build (tonic + prost compile the proto via build.rs)
cargo build --release

# 2. Export your NoLimitNodes API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
./target/release/transfers
```

**Sample output:**
```
→ subscribing to prod.rpc.solana.system.transfers
slot=412837419  from=91yxXBrB..  to=D95hqxuP..  amount=253421410  mint=Dv3C2dxq..
slot=412837419  from=5jFQZMKR..  to=D95hqxuP..  amount=223629258  mint=Dv3C2dxq..
slot=412837419  from=AZ62Wm5b..  to=FsvkkTWJ..  amount=8248351  mint=solana..
slot=412837419  from=H1M9nKXU..  to=FsvkkTWJ..  amount=7958912  mint=solana..
```

> Don't have a key yet? Grab one free at [nolimitnodes.com](https://nolimitnodes.com).

## How it works

- `build.rs` runs `tonic_build` to compile `stream_service.proto` into Rust types at build time.
- Opens a tonic `Channel` to `stream-1.nln.clr3.org:443` with `ClientTlsConfig::with_native_roots()`.
- An interceptor injects `x-api-key` into every request's metadata.
- Calls `subscribe(SubscribeRequest { topic, format: Json })` and awaits a `tonic::Streaming<SubscribeResponse>`.
- Each `payload` is parsed with `serde_json` into a typed `TransferEntry` struct.

See [`src/main.rs`](./src/main.rs) for the full source (~90 lines).

## Adapting this example

Common tweaks:

- **Filter in-stream** — watch a set of wallets, or ignore dust:
  ```rust
  use std::collections::HashSet;
  let watch: HashSet<&str> = ["H8wcjKfQc...", "862wYuE..."].into_iter().collect();
  if watch.contains(t.from_wallet.as_str()) || watch.contains(t.to_wallet.as_str()) {
      handle(&t);
  }
  ```
- **Reconnect on disconnect** — wrap the tonic call in a `loop` with `tokio::time::sleep` backoff on `Err(status)`. `Code::Unauthenticated` is terminal; `Code::Unavailable` is retryable.
- **Multiple topics** — clone the `Channel` (it's `Arc`-backed) and `tokio::spawn` one task per topic. Your API key supports multiple concurrent streams up to your plan tier.

## Production considerations

- **Backpressure** — tonic streams are `futures::Stream`s; `while let Some(msg) = stream.message().await?` applies natural async backpressure. For this high-volume topic, keep the per-message handler fast — push heavy work onto a `tokio::sync::mpsc` channel and let a dedicated task drain it.
- **TLS / certs** — uses `webpki-roots` via tonic's native-roots feature. No local cert bundle required.
- **Error handling** — RPC failures surface as `tonic::Status`; inspect `.code()` for `Unauthenticated`, `Unavailable`, `Cancelled`. Clean stream end returns `Ok(None)`.
- **Rate limits** — see your plan at [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [Python](../../python/transfers/) | [JS](../../javascript/transfers/) | [TS](../../typescript/transfers/) | Rust | [Go](../../go/transfers/) | [C#](../../csharp/transfers/) | [Java](../../java/transfers/) |
|---|---|---|---|---|---|---|
| View → | View → | View → | ✓ (you are here) | View → | View → | View → |

Other system topics:
- [Confirmed Blocks](../blocks_confirmed/) — one event per slot
- [Swaps (partitionless firehose)](../swaps_partitionless/) — every DEX trade in one stream

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
