# Orca streams — Whirlpool concentrated liquidity

> Decoded, real-time Orca swap events on Solana, delivered over gRPC by [NoLimitNodes](https://nolimitnodes.com).

Orca's Whirlpools are Solana's concentrated-liquidity flagship — a Uniswap v3-style
AMM where LPs provide liquidity in tick ranges instead of across the full price
curve. This stream delivers every decoded swap executed against the `whirlpool`
program as it lands on-chain, one event per trade.

## Tasks

| Folder | Topic | Event | Volume |
|---|---|---|---|
| [`whirlpool_swaps/`](#languages) | `prod.mat.solana.program.swaps.orca_whirlpool` | Swap | medium-high |

## Languages

| Task | Python | JS | TS | Rust | Go | C# | Java |
|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
| `whirlpool_swaps` | [✓](python/whirlpool_swaps/) | [✓](javascript/whirlpool_swaps/) | [✓](typescript/whirlpool_swaps/) | [✓](rust/whirlpool_swaps/) | [✓](go/whirlpool_swaps/) | [✓](csharp/whirlpool_swaps/) | [✓](java/whirlpool_swaps/) |

Every implementation subscribes to the same topic, parses the same JSON payload,
and prints one line per swap. Pick your runtime — the wire format does not change.

## Quickstart (Python)

```bash
cd python/whirlpool_swaps
pip install grpcio grpcio-tools
export NLN_API_KEY=sk_live_your_key_here
python3 whirlpool_swaps.py
```

Output:

```
→ subscribing to prod.mat.solana.program.swaps.orca_whirlpool
slot=413134947  dex=orca_whirlpool  trader=2rbMgYvz..  in=0.005115  out=0.00019952  net_sol=None
slot=413134947  dex=orca_whirlpool  trader=5Jqgtvuv..  in=0.049950000  out=278683.706755552  net_sol=-0.050010706
slot=413134948  dex=orca_whirlpool  trader=CsVdJ8WH..  in=12.093636  out=823.343053409  net_sol=None
```

Other languages: [JavaScript](javascript/whirlpool_swaps/) ·
[TypeScript](typescript/whirlpool_swaps/) · [Rust](rust/whirlpool_swaps/) ·
[Go](go/whirlpool_swaps/) · [C#](csharp/whirlpool_swaps/) ·
[Java](java/whirlpool_swaps/).

## Event schema

```json
{
  "signature": "...",
  "slot": "413134947",
  "tx_index": 42,
  "dex": "orca_whirlpool",
  "trader": "...",
  "pool": "...",
  "input_mint": "...",
  "output_mint": "...",
  "input_amount": "49950000",
  "output_amount": "278683706756",
  "input_amount_decimal": "0.049950000",
  "output_amount_decimal": "278683.706755552",
  "input_decimals": 9,
  "output_decimals": 6,
  "direction": true,
  "net_sol": -0.050010706
}
```

`signature`, `slot`, `tx_index`, `dex`, `trader`, `pool`, `input_amount`,
`output_amount`, `input_mint`, `output_mint`, `input_amount_decimal`,
`output_amount_decimal`, `input_decimals`, `output_decimals` are always present.
`direction`, `net_sol`, `is_atomic` are optional.

## Use cases

- **Tick-range monitoring** — reconstruct which price bands LPs are clustered in
  from swap direction and volume.
- **LP fee analytics** — aggregate volume per pool, per epoch, to back fee APR
  dashboards.
- **Cross-DEX arbitrage** — fan-in Orca Whirlpool + [Raydium CLMM](../raydium/)
  + [Meteora DLMM](../meteora/) to detect CLMM-to-CLMM price gaps.
- **Impermanent-loss trackers** — mark LP positions to market on every fill.
- **Routing indexers** — feed aggregators (Jupiter-style) with per-pool realized
  quotes instead of reference prices.

## API key

All examples authenticate with an `NLN_API_KEY` environment variable. Get one at
[nolimitnodes.com](https://nolimitnodes.com) — the free tier is enough to run
every example in this folder. Paid plans raise throughput, concurrency, and
topic fan-out for production workloads; see
[nolimitnodes.com](https://nolimitnodes.com).

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../README.md).</small>
