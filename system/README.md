# System streams — Solana network-wide events

Non-DEX-specific streams covering the full Solana network: raw confirmed-block notifications, every native SOL and SPL token transfer, and a cross-DEX swap firehose that unifies trades from pumpfun, pumpswap, raydium, orca, meteora and more into a single topic.

These are the streams you reach for when you care about **everything happening on Solana**, not just one program.

## Tasks

| Task | Topic | Event type | Volume |
|---|---|---|---|
| [`blocks_confirmed/`](./python/blocks_confirmed/) | `prod.rpc.solana.system.blocks-confirmed` | [Block](../docs/schemas.md#block) | ~2-3/s · one per slot |
| [`transfers/`](./python/transfers/) | `prod.rpc.solana.system.transfers` | [TransferEntry](../docs/schemas.md#transferentry) | thousands/s |
| [`swaps_partitionless/`](./python/swaps_partitionless/) | `prod.rpc.solana.program.swaps-partitionless` | [Swap](../docs/schemas.md#swap) | 10+/s |

## Languages

Every task has a runnable reference implementation in seven languages. Click any cell to jump to the source.

| Task | Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|---|
| **blocks_confirmed** | [View →](./python/blocks_confirmed/) | [View →](./javascript/blocks_confirmed/) | [View →](./typescript/blocks_confirmed/) | [View →](./rust/blocks_confirmed/) | [View →](./go/blocks_confirmed/) | [View →](./csharp/blocks_confirmed/) | [View →](./java/blocks_confirmed/) |
| **transfers** | [View →](./python/transfers/) | [View →](./javascript/transfers/) | [View →](./typescript/transfers/) | [View →](./rust/transfers/) | [View →](./go/transfers/) | [View →](./csharp/transfers/) | [View →](./java/transfers/) |
| **swaps_partitionless** | [View →](./python/swaps_partitionless/) | [View →](./javascript/swaps_partitionless/) | [View →](./typescript/swaps_partitionless/) | [View →](./rust/swaps_partitionless/) | [View →](./go/swaps_partitionless/) | [View →](./csharp/swaps_partitionless/) | [View →](./java/swaps_partitionless/) |

All implementations use gRPC over TLS, JSON payloads, and an `x-api-key` metadata header. Swap out the topic string, keep the transport.

## Quickstart

Python is the shortest path to "subscribed and printing." Other languages have the same three-step flow — see the README inside each task folder.

```bash
git clone https://github.com/nolimitnodes/ultimate-solana-programs-streaming-reference
cd ultimate-solana-programs-streaming-reference/system/python/blocks_confirmed

pip install grpcio grpcio-tools

export NLN_API_KEY=sk_live_your_key_here
python3 blocks_confirmed.py
```

Expected output:

```
→ subscribing to prod.rpc.solana.system.blocks-confirmed
slot= 413130534  txs= 1101  ts=1776156614554  offset=9577432
slot= 413130535  txs= 1264  ts=1776156614875  offset=9577433
slot= 413130536  txs= 1157  ts=1776156615348  offset=9577434
```

## What you can build

Three topics, a lot of surface area:

- **MEV / backrun detection** — `swaps_partitionless` gives you every DEX trade with `net_sol` and `tx_index` inside the slot. Index by pool, watch the window after a large swap, front-run or back-run.
- **Wallet activity indexing** — `transfers` is the raw feed behind wallet notifiers, portfolio trackers, and "whale alert" bots. Filter by `from_wallet` / `to_wallet` or `token_address`.
- **DEX aggregators & price oracles** — join `swaps_partitionless` by `pool` to derive per-pool price, volume, and slippage curves across every major Solana DEX without running separate integrations.
- **Treasury and compliance analytics** — point `transfers` at a set of known wallets and stream their inflows/outflows with sub-second latency.
- **Block-level dashboards** — `blocks_confirmed` emits one event per slot with `tx_count`, so network TPS and congestion dashboards become a two-line subscriber.
- **Copy-trading & leaderboards** — bucket `swaps_partitionless` by `trader`, rank by PnL using `net_sol`, replay in real time.

## Get an API key

Grab one at **[nolimitnodes.com](https://nolimitnodes.com)**. The **free tier works for everything in this folder** — it's rate-limited, not feature-limited. When you're ready to scale concurrent streams or remove the rate cap, see [pricing](https://nolimitnodes.com).

## Links

- [Root README](../README.md) — full program matrix (system + 5 DEX programs)
- [Event schemas](../docs/schemas.md) — field-by-field reference for Block, TransferEntry, Swap
- Tasks: [blocks_confirmed](./python/blocks_confirmed/) · [transfers](./python/transfers/) · [swaps_partitionless](./python/swaps_partitionless/)
