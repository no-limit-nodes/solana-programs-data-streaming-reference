# Raydium CPMM Swaps — Java

> Stream every decoded swap on the Raydium CPMM program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Java-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.raydium_cpmm` — every swap on Raydium's constant-product market maker (the newer, simpler CPMM).

Raydium CPMM is the newer constant-product program — cheaper pool creation, no token-22 gymnastics, and a growing share of long-tail pairs. Medium event rate; a good stream to build against when you want Raydium coverage without CLMM-scale ingestion.

**Sample event:**

```json
{
  "signature": "4xZq...live",
  "slot": "413095415",
  "tx_index": 720,
  "dex": "raydium_cpmm",
  "trader": "HtFt5YVd9s8h...",
  "pool": "Czfq3x...pool",
  "input_amount": "7591754643",
  "output_amount": "5874421992039",
  "direction": true,
  "input_mint": "So11111111111111111111111111111111111111112",
  "output_mint": "EPjFWdd5AufqSSqeM2qN1xzybapC8G4wEGGkZwyTDt1v",
  "input_amount_decimal": "7.591754643",
  "output_amount_decimal": "5874421.992039",
  "input_decimals": 9,
  "output_decimals": 6,
  "net_sol": -7.591764643
}
```

Full schema: [`docs/schemas.md#swap`](../../../docs/schemas.md#swap)

## Quickstart

```bash
# 1. Install dependencies
# No install step — Maven fetches deps on first run

# 2. Export your NoLimitNodes API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
mvn -q compile exec:java
```

**Sample output:**

```text
→ subscribing to prod.mat.solana.program.swaps.raydium_cpmm
slot=413134977  dex=raydium_cpmm  trader=C9U2Ksk6..  in=0.015033780  out=385794.985947583  net_sol=None
slot=413134977  dex=raydium_cpmm  trader=C9U2Ksk6..  in=385794.985947583  out=6.198642  net_sol=None
slot=413134977  dex=raydium_cpmm  trader=Gw8R8BUC..  in=848.109883  out=0.233692981  net_sol=0.23367998
slot=413134977  dex=raydium_cpmm  trader=JD6rVaer..  in=0.000647999  out=16580.113672800  net_sol=-5.019e-06
```

> No key yet? Grab one free at [nolimitnodes.com](https://nolimitnodes.com).

## How it works

- Opens a TLS gRPC channel to `stream-1.nln.clr3.org:443`.
- Sends the API key as `x-api-key` call metadata on every RPC.
- Compiles the minimal `StreamService` proto from `stream_service.proto` (inlined for Python/JS/TS, generated at build time for Rust / Go / C# / Java).
- Calls `Subscribe(topic="prod.mat.solana.program.swaps.raydium_cpmm", format=JSON)` and iterates server-streamed `SubscribeResponse` messages.
- Each `payload` is UTF-8 JSON — parse into a `Swap` struct/dict and print.

See [`src/main/java/com/nln/reference/CpmmSwaps.java`](./src/main/java/com/nln/reference/CpmmSwaps.java) for the full source.

## Adapting this example

- **Filter client-side.** Keep only swaps with non-trivial SOL delta: `net_sol != null && abs(net_sol) > 10`.
- **Track a specific pool.** `pool == "<your pool id>"` — the stream is already partitioned per pool server-side, so this is a cheap client-side predicate.
- **Cross-DEX arbitrage.** Pair with the other Raydium programs, plus [`orca/`](../../../orca/), [`meteora/`](../../../meteora/), and [`pumpswap/`](../../../pumpswap/) on the same `input_mint`/`output_mint` pair.
- **Reconnect on disconnect.** Wrap `Subscribe(...)` in a retry loop with exponential backoff capped at ~30s. Treat `UNAVAILABLE` as transient, `UNAUTHENTICATED` as terminal.

## Production considerations

- **Backpressure.** The blocking stub returns an `Iterator<SubscribeResponse>` — pull messages on a dedicated thread and hand them to an `ExecutorService` for downstream work. For cancellation, `channel.shutdownNow()` unblocks the iterator.
- **Optional fields.** `direction`, `net_sol`, and `is_atomic` may be absent on any given swap — handle `null` / missing cleanly (the example does).
- **TLS.** `TlsChannelCredentials.create()` uses the JVM's default trust store (`cacerts`). Works on any recent OpenJDK without extra config.
- **Rate limits.** The free tier is rate-limited, not feature-limited. Plan tiers raise concurrent-stream count and per-stream throughput — see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/cpmm_swaps/) | [View](../../javascript/cpmm_swaps/) | [View](../../typescript/cpmm_swaps/) | [View](../../rust/cpmm_swaps/) | [View](../../go/cpmm_swaps/) | [View](../../csharp/cpmm_swaps/) | ✓ (you are here) |

Other Raydium streams:
- [AMM v4](../amm_v4_swaps/) — every swap on the original Raydium AMM v4 pools, the longest-running Solana AMM
- [CLMM](../clmm_swaps/) — every concentrated-liquidity swap on Raydium CLMM — the highest-volume single Solana DEX stream in this repo
- [Stable](../stable_swaps/) — every swap on Raydium stable pools — low volume, high-value stable/stable or similar-asset pairs

Other DEX streams: [pumpswap](../../../pumpswap/java/swaps/) · [orca](../../../orca/java/whirlpool_swaps/) · [meteora dlmm](../../../meteora/java/dlmm_swaps/) · [cross-DEX firehose](../../../system/java/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
