# PumpSwap streams — post-graduation memecoin AMM swaps

PumpSwap is the AMM where PumpFun tokens trade after graduating from bonding curves — one of Solana's highest-volume DEXes. This stream delivers every decoded swap: trader wallet, pool, input/output amounts (raw + decimal), direction flag, per-trade net SOL.

If you're building a memecoin product on Solana, PumpSwap is where the liquidity lives after launch. Subscribe once, get every fill in real time, in the language you already use.

## Tasks

| Task | Topic | Event type | Volume |
|---|---|---|---|
| [`swaps/`](./python/swaps/) | `prod.mat.solana.program.swaps.pumpswap` | [Swap](../docs/schemas.md#swap) | very high · ~5-10/s |

## Languages

One task, seven runnable implementations. Click any cell to jump to the source.

| Task | Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|---|
| **swaps** | [View →](./python/swaps/) | [View →](./javascript/swaps/) | [View →](./typescript/swaps/) | [View →](./rust/swaps/) | [View →](./go/swaps/) | [View →](./csharp/swaps/) | [View →](./java/swaps/) |

All implementations use gRPC over TLS, JSON payloads, and an `x-api-key` metadata header. Swap out the topic string, keep the transport.

## Quickstart

Python is the shortest path to "subscribed and printing." Other languages follow the same three-step flow — see the README inside each task folder.

```bash
git clone https://github.com/nolimitnodes/ultimate-solana-programs-streaming-reference
cd ultimate-solana-programs-streaming-reference/pumpswap/python/swaps

pip install grpcio grpcio-tools

export NLN_API_KEY=sk_live_your_key_here
python3 swaps.py
```

Expected output:

```
→ subscribing to prod.mat.solana.program.swaps.pumpswap
slot=413134726  dex=pumpswap  trader=6nfd5VuT..  in=274724.292124   out=0.776712273   net_sol=0.766802624
slot=413134726  dex=pumpswap  trader=8M6Ce6QU..  in=457394.260596   out=0.276911428   net_sol=0.273137314
slot=413134726  dex=pumpswap  trader=2XB1eNqa..  in=0.048913042     out=79996.228726  net_sol=-0.051105
```

## What you can build

- **Post-graduation snipers.** Tokens that just migrated from PumpFun bonding curves hit PumpSwap with thin books. Filter swaps by `pool` age or by the first N swaps per pool to find them before the crowd.
- **Cross-DEX arbitrage.** Pair this stream with [`raydium/`](../raydium/), [`orca/`](../orca/), and [`meteora/`](../meteora/) — or use the [`system/swaps_partitionless/`](../system/python/swaps_partitionless/) firehose — to spot spreads the same slot they appear.
- **Whale copy-trading.** Every swap carries `trader` and `net_sol`. Rank wallets by realised SOL over any window, mirror the top-N in real time.
- **Volume leaderboards & PnL trackers.** Bucket by `pool` or `trader`, compound `net_sol` across sessions, rebuild your own Dexscreener.
- **Liquidity and fee analytics.** `input_amount_decimal`, `output_amount_decimal`, and `direction` give you per-pool price impact and realised slippage without replaying transactions.

## Schema — Swap

Every message is a JSON object on the wire. Required fields always present; optional fields may be missing.

```json
{
  "signature": "...",
  "slot": "413095415",
  "tx_index": 720,
  "dex": "pumpswap",
  "trader": "AWaD63Jg8...",
  "pool": "FxyiyAxFf...",
  "input_amount": "7591754643",
  "output_amount": "5874421992039",
  "direction": true,
  "input_mint": "So11...112",
  "output_mint": "DgCbAU5J...",
  "input_amount_decimal": "7.591754643",
  "output_amount_decimal": "5874421.992039",
  "input_decimals": 9,
  "output_decimals": 6,
  "net_sol": -7.591764643
}
```

Full field reference: [`docs/schemas.md#swap`](../docs/schemas.md#swap).

## Get an API key

Grab one at **[nolimitnodes.com](https://nolimitnodes.com)**. The **free tier works for everything in this folder** — it's rate-limited, not feature-limited. Scale up when your product needs higher concurrency or the cap lifted. See [pricing](https://nolimitnodes.com).

## Links

- [Root README](../README.md) — full program matrix (system + 5 DEX programs)
- [Event schemas](../docs/schemas.md) — field-by-field reference
- [PumpFun streams](../pumpfun/) — pre-graduation bonding-curve trades, creates, graduations
- [Raydium](../raydium/) · [Orca](../orca/) · [Meteora](../meteora/) — the other high-volume Solana AMMs
- [System firehose](../system/python/swaps_partitionless/) — every DEX trade in one topic
