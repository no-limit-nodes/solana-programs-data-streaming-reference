# Meteora streams — DLMM, Pools, DAMM

> Decoded, real-time swap streams for every Meteora AMM on Solana, via [NoLimitNodes](https://nolimitnodes.com).

[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../LICENSE)

Meteora operates three distinct AMMs on Solana. This folder streams swaps from all of them as decoded JSON — no log parsing, no RPC polling, no block subscriptions to babysit.

- **DLMM** — Meteora's flagship Dynamic Liquidity Market Maker. High-volume, bin-based liquidity.
- **Pools** — the classic constant-product Pools program. Legacy, currently low activity.
- **DAMM** — the newer Dynamic AMM program.

## Tasks

| Task | Topic | Description | Volume |
|---|---|---|---|
| [`dlmm_swaps`](./python/dlmm_swaps/) | `prod.mat.solana.program.swaps.meteora_dlmm` | Swaps on the flagship DLMM program | medium-high |
| [`pools_swaps`](./python/pools_swaps/) | `prod.mat.solana.program.swaps.meteora_pools` | Swaps on the legacy Pools program | sparse |
| [`damm_swaps`](./python/damm_swaps/) | `prod.mat.solana.program.swaps.meteora_damm` | Swaps on the newer DAMM program | medium |

All three emit the shared [Swap schema](../docs/schemas.md#swap).

## Languages

Every task ships in seven languages. Pick the one you already run in prod.

| Task | Python | JS | TS | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|---|
| `dlmm_swaps` | [✓](./python/dlmm_swaps/) | [✓](./javascript/dlmm_swaps/) | [✓](./typescript/dlmm_swaps/) | [✓](./rust/dlmm_swaps/) | [✓](./go/dlmm_swaps/) | [✓](./csharp/dlmm_swaps/) | [✓](./java/dlmm_swaps/) |
| `pools_swaps` | [✓](./python/pools_swaps/) | [✓](./javascript/pools_swaps/) | [✓](./typescript/pools_swaps/) | [✓](./rust/pools_swaps/) | [✓](./go/pools_swaps/) | [✓](./csharp/pools_swaps/) | [✓](./java/pools_swaps/) |
| `damm_swaps` | [✓](./python/damm_swaps/) | [✓](./javascript/damm_swaps/) | [✓](./typescript/damm_swaps/) | [✓](./rust/damm_swaps/) | [✓](./go/damm_swaps/) | [✓](./csharp/damm_swaps/) | [✓](./java/damm_swaps/) |

## Quickstart (Python)

```bash
# 1. Install
pip install grpcio grpcio-tools

# 2. API key — free tier handles this demo
export NLN_API_KEY=sk_live_your_key_here

# 3. Run the DLMM stream
cd meteora/python/dlmm_swaps/
python3 dlmm_swaps.py
```

Expected first line:

```
→ subscribing to prod.mat.solana.program.swaps.meteora_dlmm
slot=413135049  dex=meteora_dlmm  trader=HQE876dG..  in=0.049400  out=0.000009527  net_sol=-5.001e-06
```

## Swap payload

Shared across all three tasks. Only the `dex` field changes (`meteora_dlmm`, `meteora_pools`, `meteora_damm`).

```json
{
  "signature": "...",
  "slot": "...",
  "tx_index": 0,
  "dex": "meteora_dlmm",
  "trader": "...",
  "pool": "...",
  "input_amount": "...",
  "output_amount": "...",
  "direction": true,
  "input_mint": "...",
  "output_mint": "...",
  "input_amount_decimal": "...",
  "output_amount_decimal": "...",
  "input_decimals": 9,
  "output_decimals": 6,
  "net_sol": -0.3
}
```

Optional fields: `direction`, `net_sol`, `is_atomic`. Full definitions in [`docs/schemas.md#swap`](../docs/schemas.md#swap).

## Use cases

- **DLMM bin tracking** — correlate swap direction and size with on-chain bin inventory to model price impact.
- **LP fee analytics** — attribute fees per pool, per hour, per mint pair.
- **Cross-DEX arb** — subscribe alongside [Raydium CLMM](../raydium/python/clmm_swaps/) and [Orca Whirlpool](../orca/python/whirlpool_swaps/) and watch the same mint pair across venues.
- **DAMM experimentation** — isolate the newer DAMM program to characterise routing wins over legacy Pools.
- **MEV / sandwich detection** — `tx_index` ordering plus `net_sol` reveal the classic patterns.

## Note on Pools volume

Meteora's legacy constant-product Pools program is currently quiet. Expect long gaps — sometimes minutes — between events. The code is correct; the program itself is idle. For a live-by-default demo, start with DLMM or DAMM.

## API key

Every sample reads `NLN_API_KEY` from the environment. The free tier at [nolimitnodes.com](https://nolimitnodes.com) is sufficient for this reference. Paid plans lift rate limits and add historical replay.

## More

- Other DEX streams: [pumpswap](../pumpswap/) · [raydium](../raydium/) · [orca](../orca/) · [pumpfun](../pumpfun/)
- Cross-DEX firehose: [`system/<lang>/swaps_partitionless/`](../system/python/swaps_partitionless/)
- Block, transfer and system streams: [`system/`](../system/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../README.md). [Get an API key →](https://nolimitnodes.com)</small>
