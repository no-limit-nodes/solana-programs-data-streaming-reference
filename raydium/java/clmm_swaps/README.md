# Raydium CLMM Swaps — Java

> Stream every decoded swap on the Raydium CLMM program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Java-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.raydium_clmm` — every concentrated-liquidity swap on Raydium CLMM — the highest-volume single Solana DEX stream in this repo.

Raydium CLMM is the concentrated-liquidity program (Uniswap v3-style tick maths). It is the busiest single DEX stream surfaced here — expect 50-60 events per second at steady state, with spikes above 100/s during volatile windows.

**Sample event:**

```json
{
  "signature": "4xZq...live",
  "slot": "413095415",
  "tx_index": 720,
  "dex": "raydium_clmm",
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
→ subscribing to prod.mat.solana.program.swaps.raydium_clmm
slot=413134966  dex=raydium_clmm  trader=FR59jPV2..  in=0.619000000  out=843621.117542  net_sol=-0.619008
slot=413134966  dex=raydium_clmm  trader=H7tQB2uR..  in=0.000900000  out=2508.653870  net_sol=-0.00294728
slot=413134966  dex=raydium_clmm  trader=Cb9CrMnL..  in=0.000600000  out=1672.428121  net_sol=-0.00264728
slot=413134966  dex=raydium_clmm  trader=CsVdJ8WH..  in=3.975847  out=1798.753787471  net_sol=None
```

> No key yet? Grab one free at [nolimitnodes.com](https://nolimitnodes.com).

## How it works

- Opens a TLS gRPC channel to `stream-1.nln.clr3.org:443`.
- Sends the API key as `x-api-key` call metadata on every RPC.
- Compiles the minimal `StreamService` proto from `stream_service.proto` (inlined for Python/JS/TS, generated at build time for Rust / Go / C# / Java).
- Calls `Subscribe(topic="prod.mat.solana.program.swaps.raydium_clmm", format=JSON)` and iterates server-streamed `SubscribeResponse` messages.
- Each `payload` is UTF-8 JSON — parse into a `Swap` struct/dict and print.

See [`src/main/java/com/nln/reference/ClmmSwaps.java`](./src/main/java/com/nln/reference/ClmmSwaps.java) for the full source.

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
| [View](../../python/clmm_swaps/) | [View](../../javascript/clmm_swaps/) | [View](../../typescript/clmm_swaps/) | [View](../../rust/clmm_swaps/) | [View](../../go/clmm_swaps/) | [View](../../csharp/clmm_swaps/) | ✓ (you are here) |

Other Raydium streams:
- [AMM v4](../amm_v4_swaps/) — every swap on the original Raydium AMM v4 pools, the longest-running Solana AMM
- [CPMM](../cpmm_swaps/) — every swap on Raydium's constant-product market maker (the newer, simpler CPMM)
- [Stable](../stable_swaps/) — every swap on Raydium stable pools — low volume, high-value stable/stable or similar-asset pairs

Other DEX streams: [pumpswap](../../../pumpswap/java/swaps/) · [orca](../../../orca/java/whirlpool_swaps/) · [meteora dlmm](../../../meteora/java/dlmm_swaps/) · [cross-DEX firehose](../../../system/java/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
