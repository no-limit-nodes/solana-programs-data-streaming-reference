# Raydium streams — AMM v4, CLMM, CPMM, stable pools

> Every swap on Solana's largest AMM by TVL, streamed event-by-event over gRPC.

[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![Languages](https://img.shields.io/badge/languages-7-blue)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../LICENSE)

Raydium operates four distinct pool programs on Solana. Each has its own on-chain semantics, its own fee curve, and — importantly for anyone building real-time infra — its own volume profile. This folder gives you a dedicated stream per pool type so you can subscribe to the trade firehose you actually care about, without filtering a cross-DEX feed client-side.

All four streams emit the same normalized `Swap` shape. One decoder, four topics.

## Streams

| Task | Topic | Event | Volume | Folder |
|---|---|---|---|---|
| AMM v4 | `prod.mat.solana.program.swaps.raydium_amm_v4` | [Swap](../docs/schemas.md#swap) | high | [`amm_v4_swaps/`](./python/amm_v4_swaps/) |
| CLMM | `prod.mat.solana.program.swaps.raydium_clmm` | [Swap](../docs/schemas.md#swap) | very high · 50-60/s | [`clmm_swaps/`](./python/clmm_swaps/) |
| CPMM | `prod.mat.solana.program.swaps.raydium_cpmm` | [Swap](../docs/schemas.md#swap) | medium | [`cpmm_swaps/`](./python/cpmm_swaps/) |
| Stable | `prod.mat.solana.program.swaps.raydium_stable` | [Swap](../docs/schemas.md#swap) | sparse · often <1/min | [`stable_swaps/`](./python/stable_swaps/) |

- **AMM v4** — the original Raydium pools. Longest-running Solana AMM, still carrying most of the program's cumulative volume.
- **CLMM** — concentrated-liquidity pools à la Uniswap v3. The single highest-volume DEX stream in this repo.
- **CPMM** — Raydium's newer constant-product program. Simpler math, cheaper pool creation, growing share.
- **Stable** — stable/stable and similar-asset pools. Low event rate, high notional per trade.

## Languages

Every task ships in all seven languages. Click any cell to jump to the source.

| Task | Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|---|
| **AMM v4** | [View](./python/amm_v4_swaps/) | [View](./javascript/amm_v4_swaps/) | [View](./typescript/amm_v4_swaps/) | [View](./rust/amm_v4_swaps/) | [View](./go/amm_v4_swaps/) | [View](./csharp/amm_v4_swaps/) | [View](./java/amm_v4_swaps/) |
| **CLMM** | [View](./python/clmm_swaps/) | [View](./javascript/clmm_swaps/) | [View](./typescript/clmm_swaps/) | [View](./rust/clmm_swaps/) | [View](./go/clmm_swaps/) | [View](./csharp/clmm_swaps/) | [View](./java/clmm_swaps/) |
| **CPMM** | [View](./python/cpmm_swaps/) | [View](./javascript/cpmm_swaps/) | [View](./typescript/cpmm_swaps/) | [View](./rust/cpmm_swaps/) | [View](./go/cpmm_swaps/) | [View](./csharp/cpmm_swaps/) | [View](./java/cpmm_swaps/) |
| **Stable** | [View](./python/stable_swaps/) | [View](./javascript/stable_swaps/) | [View](./typescript/stable_swaps/) | [View](./rust/stable_swaps/) | [View](./go/stable_swaps/) | [View](./csharp/stable_swaps/) | [View](./java/stable_swaps/) |

Every folder is self-contained: install deps, export a key, run one command.

## Quickstart

Python is the shortest path. Tail Raydium CLMM swaps from your laptop in under a minute:

```bash
pip install grpcio grpcio-tools
export NLN_API_KEY=sk_live_your_key_here
cd python/clmm_swaps
python3 clmm_swaps.py
```

```text
→ subscribing to prod.mat.solana.program.swaps.raydium_clmm
slot=413134966  dex=raydium_clmm  trader=FR59jPV2..  in=0.619000000  out=843621.117542  net_sol=-0.619008
slot=413134966  dex=raydium_clmm  trader=H7tQB2uR..  in=0.000900000  out=2508.653870  net_sol=-0.00294728
slot=413134966  dex=raydium_clmm  trader=Cb9CrMnL..  in=0.000600000  out=1672.428121  net_sol=-0.00264728
```

Prefer JavaScript, Go, Rust, TypeScript, C#, or Java? Each task folder has a README with a one-command quickstart for every language.

## Event shape

All four streams emit the same `Swap` envelope:

```json
{
  "signature": "...",
  "slot": "413095415",
  "tx_index": 720,
  "dex": "raydium_amm_v4",
  "trader": "...",
  "pool": "...",
  "input_amount": "7591754643",
  "output_amount": "5874421992039",
  "direction": true,
  "input_mint": "So11...112",
  "output_mint": "...",
  "input_amount_decimal": "7.591754643",
  "output_amount_decimal": "5874421.992039",
  "input_decimals": 9,
  "output_decimals": 6,
  "net_sol": -7.591764643
}
```

Fields: `signature`, `slot`, `tx_index`, `dex`, `trader`, `pool`, `input_amount`, `output_amount`, `input_mint`, `output_mint`, `input_amount_decimal`, `output_amount_decimal`, `input_decimals`, `output_decimals`. Optional: `direction`, `net_sol`, `is_atomic`.

The `dex` field distinguishes pool type across the four streams (`raydium_amm_v4`, `raydium_clmm`, `raydium_cpmm`, `raydium_stable`). Full schema: [`docs/schemas.md#swap`](../docs/schemas.md#swap).

## What people build with this

- **Cross-program arbitrage.** Join CLMM and AMM v4 on `input_mint`/`output_mint` in real time; watch for price gaps wider than your round-trip cost.
- **Concentrated-liquidity range monitoring.** Filter CLMM by `pool`, bucket by time window, spot liquidity moving in or out of the active range.
- **CPMM TWAP pricing.** Aggregate `cpmm_swaps` by pool over 1s/5s/1m buckets — pairs that only exist on CPMM need their own price source.
- **Volume-weighted leaderboards.** Bucket any stream by `trader` and rank by `net_sol` delta. Works per-pool-type or unified.
- **Stable-pool depeg detection.** `stable_swaps` is quiet most of the time. A sudden burst of swaps on a stable/stable pool is a fast signal something is off.
- **DEX aggregator backfill.** Use these four streams instead of polling Raydium's REST API — sub-second latency, no rate-limit games.

## Get an API key

The examples here read `NLN_API_KEY` from the environment. Grab one at **[nolimitnodes.com](https://nolimitnodes.com)** — the free tier runs every demo in this folder. Higher concurrent-stream limits and throughput come with paid plans. See [pricing](https://nolimitnodes.com).

## Links

- Repo root: [`../README.md`](../README.md)
- Event schemas: [`../docs/schemas.md`](../docs/schemas.md)
- Sibling programs: [`../pumpfun/`](../pumpfun/) · [`../pumpswap/`](../pumpswap/) · [`../orca/`](../orca/) · [`../meteora/`](../meteora/) · [`../system/`](../system/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../README.md). [Get an API key →](https://nolimitnodes.com)</small>
