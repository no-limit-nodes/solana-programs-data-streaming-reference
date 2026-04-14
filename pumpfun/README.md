# PumpFun streams — real-time memecoin launches, trades, graduations

> Solana's #1 memecoin launchpad, streamed event-by-event over gRPC.

[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![Languages](https://img.shields.io/badge/languages-7-blue)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../LICENSE)

PumpFun is the dominant launch venue for Solana memecoins. Tokens start life on a bonding curve, trade via `buy`/`sell` instructions, and eventually graduate to an AMM pool once they hit the liquidity threshold. These five streams give you the full lifecycle — creation, every curve trade, graduation, raw transaction metadata for custom decoders, and a normalized `Swap` pipe for cross-DEX analytics.

Everything here is runnable. One API key, seven languages, 35 end-to-end examples.

## Streams

| Task | Topic | Event | Volume | Folder |
|---|---|---|---|---|
| Create | `prod.rpc.solana.pumpfun.create` | `CreateEntry` | ~1-5 / min | [`create/`](./create/) |
| Trade | `prod.rpc.solana.pumpfun.trade` | `TradeEntry` | ~50-100 / sec | [`trade/`](./trade/) |
| Graduate | `prod.rpc.solana.pumpfun.graduate` | `GraduateEvent` | ~1-5 / min | [`graduate/`](./graduate/) |
| Transaction | `prod.rpc.solana.pumpfun.transaction` | `PumpfunTransaction` | 100+ / sec | [`transaction/`](./transaction/) |
| Swaps (normalized) | `prod.mat.solana.program.swaps.pumpfun` | `Swap` | high | [`swaps/`](./swaps/) |

Pick the `create` / `trade` / `graduate` streams when you want decoded PumpFun semantics. Pick `transaction` when you want to roll your own decoder and need every metadata field. Pick `swaps` when you want PumpFun trades as the same `Swap` shape Raydium, Orca, Meteora and PumpSwap emit — one normalizer for all DEXes.

## Languages

Every task ships in all seven languages. Pick your stack:

| Task | Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|---|
| Create | [View](./python/create/) | [View](./javascript/create/) | [View](./typescript/create/) | [View](./rust/create/) | [View](./go/create/) | [View](./csharp/create/) | [View](./java/create/) |
| Trade | [View](./python/trade/) | [View](./javascript/trade/) | [View](./typescript/trade/) | [View](./rust/trade/) | [View](./go/trade/) | [View](./csharp/trade/) | [View](./java/trade/) |
| Graduate | [View](./python/graduate/) | [View](./javascript/graduate/) | [View](./typescript/graduate/) | [View](./rust/graduate/) | [View](./go/graduate/) | [View](./csharp/graduate/) | [View](./java/graduate/) |
| Transaction | [View](./python/transaction/) | [View](./javascript/transaction/) | [View](./typescript/transaction/) | [View](./rust/transaction/) | [View](./go/transaction/) | [View](./csharp/transaction/) | [View](./java/transaction/) |
| Swaps | [View](./python/swaps/) | [View](./javascript/swaps/) | [View](./typescript/swaps/) | [View](./rust/swaps/) | [View](./go/swaps/) | [View](./csharp/swaps/) | [View](./java/swaps/) |

Each folder is self-contained: install deps, set an API key, run one command.

## Quickstart

The fastest path is Python. Tail PumpFun token creations from your laptop in under a minute:

```bash
pip install grpcio grpcio-tools
export NLN_API_KEY=sk_live_your_key_here
cd python/create
python3 create.py
```

```text
-> subscribing to prod.rpc.solana.pumpfun.create
slot=413130253  name=WE ALL EAT     symbol=LASTSUPPER  mint=gD3yeiki..  creator=AUZdBz58..
slot=413130261  name=UnstoppableLeak symbol=unstopleak  mint=EBiPM8E6..  creator=9m8UjuXJ..
slot=413130266  name=crypto x        symbol= b          mint=6w8depGV..  creator=Fun8omY5..
```

Prefer JavaScript, Go, or Rust? Each task folder has a README with a one-command quickstart for every language.

## Event shapes

Jump straight to the JSON payload for the stream you care about:

- **`CreateEntry`** — new launches. Fields: `mint`, `name`, `symbol`, `uri`, `creator`, `bonding_curve`, `virtual_sol_reserves`, `virtual_token_reserves`, `real_token_reserves`, `token_total_supply`, `token_program`, `is_mayhem_mode`, `slot`, `block_time`, `signature`, `tx_index`.
- **`TradeEntry`** — curve buys/sells. Fields: `mint`, `user`, `sol_amount`, `token_amount`, `ix_name` (`buy` / `sell` — may be absent on older events), `virtual_*_reserves`, `real_*_reserves`, `fee`, `fee_basis_points`, `creator_fee`, `creator_fee_basis_points`, `fee_recipient`, `creator`, `slot`, `signature`.
- **`GraduateEvent`** — curve → AMM migration. Fields: `mint`, `bonding_curve`, `pool`, `mint_amount`, `sol_amount`, `pool_migration_fee`, `user`, `slot`, `signature`, `timestamp`.
- **`PumpfunTransaction`** — raw tx metadata, **every field optional**. Fields: `signature`, `slot`, `tx_index`, `first_signer`, `num_signers`, `compute_unit_limit`, `compute_unit_price`, `priority_fee`, `is_inner_instruction`, `ix_count`, `iix_count`, `unique_programs`.
- **`Swap`** — the normalized swap envelope (same shape across all DEXes in this repo). Fields: `signature`, `slot`, `tx_index`, `dex`, `trader`, `pool`, `input_amount`, `output_amount`, `input_mint`, `output_mint`, `input_amount_decimal`, `output_amount_decimal`, `input_decimals`, `output_decimals`. Optional: `direction`, `net_sol`, `is_atomic`.

Full schema reference: [`docs/schemas.md`](../docs/schemas.md) at the repo root.

## What people build with this

- **Snipe bots.** Listen to `create`, decide in <200 ms whether to buy, submit a bundled transaction. The `create` stream is typically the first public signal of a new mint.
- **Graduation sniping.** Watch `graduate` to buy (or sell) into the AMM pool the moment liquidity migrates. Many graduation plays are won in the first handful of blocks.
- **Copy-trade engines.** Filter `trade` by a watchlist of `user` wallets. Latency is measured in network hops, not polling intervals.
- **PnL trackers & leaderboards.** Aggregate `trade` by `mint` or `user` into ClickHouse / DuckDB. Use `virtual_*_reserves` and `real_*_reserves` to back-calculate mark prices per block.
- **Analytics dashboards.** Pair `swaps` across PumpFun + PumpSwap + Raydium + Orca + Meteora to get a single DEX-agnostic feed for volume, unique traders, and top mints.
- **Decoder pipelines.** Use `transaction` as the raw feed, apply your own Anchor IDLs, and emit whatever shape your product needs.

## Get an API key

The snippets above use `NLN_API_KEY`. Grab one at **[nolimitnodes.com](https://nolimitnodes.com)** — the free tier is enough to run every example in this folder.

Higher throughput, more concurrent streams, and regional routing come with the paid plans. See [pricing](https://nolimitnodes.com).

## Links

- Repo root: [`../README.md`](../README.md)
- Schemas: [`../docs/schemas.md`](../docs/schemas.md)
- Sibling programs: [`../pumpswap/`](../pumpswap/) · [`../raydium/`](../raydium/) · [`../orca/`](../orca/) · [`../meteora/`](../meteora/) · [`../system/`](../system/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
