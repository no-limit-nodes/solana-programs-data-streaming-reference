# Swaps (partitionless firehose) — Rust

> Stream every DEX swap on Solana — pumpfun, pumpswap, raydium, orca, meteora and more — in one unified topic, using NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Rust-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.program.swaps-partitionless` — every DEX trade across all supported programs, normalized into a single `Swap` schema. Volume is 10+ events per second.

**Sample event:**
```json
{
  "signature": "Weggd...",
  "slot": "413125145",
  "tx_index": 869,
  "dex": "pumpswap",
  "trader": "FUFNBqwY...",
  "pool": "ANXLno...",
  "input_amount_decimal": "0.006754698",
  "output_amount_decimal": "7857.936215",
  "input_mint": "So111...112",
  "output_mint": "2kVteX5...pump",
  "net_sol": -0.008924836
}
```

Optional fields (may be absent on some DEXs): `direction: Option<bool>`, `net_sol: Option<f64>`, `is_atomic: Option<bool>`.

Full schema reference: [`docs/schemas.md#swap`](../../../docs/schemas.md#swap)

## Quickstart

```bash
# 1. Build (tonic + prost compile the proto via build.rs)
cargo build --release

# 2. Export your NoLimitNodes API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
./target/release/swaps_partitionless
```

**Sample output:**
```
→ subscribing to prod.rpc.solana.program.swaps-partitionless
slot=413131445  dex=meteora_damm  trader=2TMHkMR1..  in=1.262734938  out=734156.346709  net_sol=-1.262739938
slot=413131445  dex=meteora_damm  trader=ADsCtZmm..  in=6.414974306  out=13040045.297774  net_sol=-6.414984306
```

> Don't have a key yet? Grab one free at [nolimitnodes.com](https://nolimitnodes.com).

## How it works

- `build.rs` runs `tonic_build` to compile `stream_service.proto` into Rust types at build time.
- Opens a tonic `Channel` to `stream-1.nln.clr3.org:443` with `ClientTlsConfig::with_native_roots()`.
- An interceptor injects `x-api-key` into every request's metadata.
- Calls `subscribe(SubscribeRequest { topic, format: Json })` and awaits a `tonic::Streaming<SubscribeResponse>`.
- Each `payload` is parsed with `serde_json` into a `Swap` struct with `Option<>` wrappers on `direction`, `net_sol`, `is_atomic`.

See [`src/main.rs`](./src/main.rs) for the full source (~100 lines).

## Adapting this example

Common tweaks:

- **Filter in-stream** — only large sells:
  ```rust
  if matches!(s.net_sol, Some(v) if v < -10.0) {
      handle(&s);
  }
  ```
  Or filter by DEX: `if s.dex == "raydium_clmm" { ... }`
- **Reconnect on disconnect** — wrap the tonic call in a `loop` with `tokio::time::sleep` backoff on `Err(status)`. `Code::Unauthenticated` terminal, `Code::Unavailable` retryable.
- **Multiple topics** — clone the `Channel` and `tokio::spawn` one task per topic. Your API key supports multiple concurrent streams up to your plan tier.

## Production considerations

- **Backpressure** — tonic streams apply natural async backpressure. For 10+/s with variable handler cost, push parsed `Swap`s onto a `tokio::sync::mpsc` channel and drain them from a worker task.
- **Optional fields** — model optional fields as `Option<T>` with `#[serde(default)]` or explicit `Option`. serde_json decodes missing keys to `None`.
- **TLS / certs** — uses `webpki-roots` via tonic's native-roots feature.
- **Error handling** — RPC failures surface as `tonic::Status`. Clean stream end returns `Ok(None)` from `stream.message().await`.
- **Rate limits** — see your plan at [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [Python](../../python/swaps_partitionless/) | [JS](../../javascript/swaps_partitionless/) | [TS](../../typescript/swaps_partitionless/) | Rust | [Go](../../go/swaps_partitionless/) | [C#](../../csharp/swaps_partitionless/) | [Java](../../java/swaps_partitionless/) |
|---|---|---|---|---|---|---|
| View → | View → | View → | ✓ (you are here) | View → | View → | View → |

Other system topics:
- [Confirmed Blocks](../blocks_confirmed/) — one event per slot
- [Transfers](../transfers/) — every SOL + SPL transfer network-wide

Prefer a single-DEX, partitioned stream? See the sibling programs: [pumpfun](../../../pumpfun/), [pumpswap](../../../pumpswap/), [raydium](../../../raydium/), [orca](../../../orca/), [meteora](../../../meteora/).

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
