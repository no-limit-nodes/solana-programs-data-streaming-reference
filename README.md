<h1 align="center">Solana Streaming API: Real-Time Data for PumpFun, Raydium, Orca, Meteora, PumpSwap</h1>

<p align="center">
  <b>Stream every Solana DEX swap, PumpFun launch, bonding-curve trade, token graduation, SPL transfer, and confirmed block in real time.</b><br>
  <sub>Reference gRPC clients in Python, TypeScript, JavaScript, Rust, Go, Java, and C# for the <a href="https://nolimitnodes.com">NoLimitNodes</a> Solana streaming service. Clone, run, and start receiving decoded on-chain events in under 30 seconds.</sub>
</p>

<p align="center">
  <a href="./LICENSE"><img alt="MIT License" src="https://img.shields.io/badge/license-MIT-lightgrey?style=flat-square"></a>
  <a href="#supported-languages"><img alt="7 languages" src="https://img.shields.io/badge/languages-7-blue?style=flat-square"></a>
  <a href="#what-you-can-stream-17-solana-topics"><img alt="17 topics" src="https://img.shields.io/badge/topics-17-green?style=flat-square"></a>
  <a href="https://nolimitnodes.com"><img alt="Powered by NoLimitNodes" src="https://img.shields.io/badge/powered%20by-NoLimitNodes-FBDE00?style=flat-square&labelColor=000000"></a>
  <a href="#how-it-works"><img alt="gRPC TLS" src="https://img.shields.io/badge/transport-gRPC%2FTLS-brightgreen?style=flat-square"></a>
  <a href="https://solana.com"><img alt="Solana Mainnet" src="https://img.shields.io/badge/solana-mainnet-9945FF?style=flat-square"></a>
  <a href="https://nolimitnodes.com"><img alt="<50ms latency" src="https://img.shields.io/badge/latency-%3C50ms-critical?style=flat-square"></a>
</p>

<p align="center">
  <a href="#quickstart-stream-solana-in-30-seconds">Quickstart</a> ·
  <a href="#what-you-can-stream-17-solana-topics">Topics</a> ·
  <a href="#supported-languages">Languages</a> ·
  <a href="#use-cases">Use cases</a> ·
  <a href="#comparison-vs-other-solana-data-providers">Compare</a> ·
  <a href="./docs/schemas.md">Schemas</a> ·
  <a href="#faq">FAQ</a>
</p>

---

## What this is

A reference repo for real-time Solana data streaming. 119 working examples across 7 programming languages and 17 on-chain event topics. Every one is a standalone, copy-and-run mini-project. No framework overhead.

Built on top of the [NoLimitNodes](https://nolimitnodes.com) Solana streaming service. Delivers decoded on-chain events over gRPC with median latency under 50ms from block confirmation. Powers production trading bots, arb engines, DEX aggregators, analytics dashboards, and indexers.

**If you've been looking for any of these, you're in the right place:**

- A **Solana gRPC streaming API** with pre-decoded events (no raw transaction parsing)
- A **PumpFun API** covering every new token launch, bonding-curve trade, and AMM graduation
- A **Raydium swap stream** for AMM v4, CLMM, CPMM, and stable pools
- A real-time **Orca Whirlpool swap feed**
- **Meteora DLMM, Pools, and DAMM swap streams**
- A **PumpSwap AMM swap stream** for post-graduation memecoin trading
- A firehose of **every SPL token transfer** on Solana
- Confirmed **Solana block notifications** for slot-by-slot indexing
- A **cross-DEX swap firehose** that normalizes Raydium, Orca, Meteora, PumpFun, and PumpSwap into one schema
- Reference clients for **Solana streaming in Python, TypeScript, JavaScript, Rust, Go, Java, or C#**

All of the above is covered below with working code, tested output, and production tips.

## Who this is for

Developers who need real-time Solana on-chain data and don't want to parse raw transactions. Specifically:

- **Solana trading bot developers** building snipe bots, copy-traders, arb engines, and MEV / backrunning strategies
- **DeFi analytics teams** computing volume leaderboards, DEX market share, TVL movements, and protocol P&L
- **Indexers and search backends** building token registries, creator profiles, holder lookups, and trade history
- **Memecoin trackers** watching PumpFun launches and graduations as they land
- **DEX aggregators** quoting across 11 AMM programs from a single normalized swap schema
- **Infrastructure engineers** looking for a Yellowstone gRPC alternative or a Helius / Shyft / Triton alternative with decoded events out of the box
- **Solana developers learning gRPC**. These 119 examples show how to subscribe, handle TLS, pass API-key metadata, and decode payloads in the language you already know

## Quickstart: stream Solana in 30 seconds

### Step 1. Grab an API key

Head to **[app.nolimitnodes.com/register](https://app.nolimitnodes.com/register)** and create an account. You'll get a 5-day free trial of the Pro plan automatically, no credit card required. Once you're in, open the dashboard and copy your API key. That's all you need to run anything in this repo.

### Step 2. Clone the repo and run the Python example

```bash
git clone https://github.com/no-limit-nodes/solana-programs-data-streaming-reference.git
cd solana-programs-data-streaming-reference/system/python/blocks_confirmed
pip install grpcio grpcio-tools
export NLN_API_KEY=sk_live_paste_your_key_here
python3 blocks_confirmed.py
```

Output:

```
→ subscribing to prod.rpc.solana.system.blocks-confirmed
slot= 413124444  txs=  978  ts=1776154216338  offset=9571342
slot= 413124445  txs= 1088  ts=1776154216879  offset=9571343
slot= 413124446  txs= 1173  ts=1776154217211  offset=9571344
slot= 413124447  txs= 1105  ts=1776154217569  offset=9571345
```

### Other languages (one-liner each)

| Language | Quickstart |
|---|---|
| **Python** | `pip install grpcio grpcio-tools && python3 blocks_confirmed.py` |
| **JavaScript (Node.js)** | `npm install && node blocks_confirmed.js` |
| **TypeScript** | `npm install && npm start` |
| **Rust** | `cargo run --release` |
| **Go** | `go mod tidy && go run .` |
| **C# / .NET** | `dotnet run` |
| **Java / Maven** | `mvn -q compile exec:java` |

Every language reads `NLN_API_KEY` from an environment variable, opens a TLS gRPC stream to `stream-1.nln.clr3.org:443`, attaches an `x-api-key` metadata header, subscribes, decodes the UTF-8 JSON payload, and prints events. The full matrix of 119 working examples is [below](#supported-languages).

## What you can stream: 17 Solana topics

Every topic produces one decoded event type. See [`docs/schemas.md`](./docs/schemas.md) for the full field reference. Volume figures come from live measurement on Solana mainnet.

| Program | Topic | Event | Volume | Folder |
|---|---|---|---|---|
| system | `prod.rpc.solana.system.blocks-confirmed` | [`Block`](./docs/schemas.md#block) | ~2-3/s | [`system/<lang>/blocks_confirmed`](./system/) |
| system | `prod.rpc.solana.system.transfers` | [`TransferEntry`](./docs/schemas.md#transferentry) | thousands/s | [`system/<lang>/transfers`](./system/) |
| system | `prod.rpc.solana.program.swaps-partitionless` | [`Swap`](./docs/schemas.md#swap) | 10+/s | [`system/<lang>/swaps_partitionless`](./system/) |
| pumpfun | `prod.rpc.solana.pumpfun.create` | [`CreateEntry`](./docs/schemas.md#createentry) | ~1-5/min | [`pumpfun/<lang>/create`](./pumpfun/) |
| pumpfun | `prod.rpc.solana.pumpfun.trade` | [`TradeEntry`](./docs/schemas.md#tradeentry) | ~50-100/s | [`pumpfun/<lang>/trade`](./pumpfun/) |
| pumpfun | `prod.rpc.solana.pumpfun.graduate` | [`GraduateEvent`](./docs/schemas.md#graduateevent) | ~1-5/min | [`pumpfun/<lang>/graduate`](./pumpfun/) |
| pumpfun | `prod.rpc.solana.pumpfun.transaction` | [`PumpfunTransaction`](./docs/schemas.md#pumpfuntransaction) | 100+/s | [`pumpfun/<lang>/transaction`](./pumpfun/) |
| pumpfun | `prod.mat.solana.program.swaps.pumpfun` | [`Swap`](./docs/schemas.md#swap) | high | [`pumpfun/<lang>/swaps`](./pumpfun/) |
| pumpswap | `prod.mat.solana.program.swaps.pumpswap` | [`Swap`](./docs/schemas.md#swap) | ~5-10/s | [`pumpswap/<lang>/swaps`](./pumpswap/) |
| raydium | `prod.mat.solana.program.swaps.raydium_amm_v4` | [`Swap`](./docs/schemas.md#swap) | high | [`raydium/<lang>/amm_v4_swaps`](./raydium/) |
| raydium | `prod.mat.solana.program.swaps.raydium_clmm` | [`Swap`](./docs/schemas.md#swap) | 50-60/s | [`raydium/<lang>/clmm_swaps`](./raydium/) |
| raydium | `prod.mat.solana.program.swaps.raydium_cpmm` | [`Swap`](./docs/schemas.md#swap) | medium | [`raydium/<lang>/cpmm_swaps`](./raydium/) |
| raydium | `prod.mat.solana.program.swaps.raydium_stable` | [`Swap`](./docs/schemas.md#swap) | sparse | [`raydium/<lang>/stable_swaps`](./raydium/) |
| orca | `prod.mat.solana.program.swaps.orca_whirlpool` | [`Swap`](./docs/schemas.md#swap) | medium-high | [`orca/<lang>/whirlpool_swaps`](./orca/) |
| meteora | `prod.mat.solana.program.swaps.meteora_dlmm` | [`Swap`](./docs/schemas.md#swap) | medium-high | [`meteora/<lang>/dlmm_swaps`](./meteora/) |
| meteora | `prod.mat.solana.program.swaps.meteora_pools` | [`Swap`](./docs/schemas.md#swap) | sparse | [`meteora/<lang>/pools_swaps`](./meteora/) |
| meteora | `prod.mat.solana.program.swaps.meteora_damm` | [`Swap`](./docs/schemas.md#swap) | medium | [`meteora/<lang>/damm_swaps`](./meteora/) |

### System topics (network-wide)

- **[`blocks_confirmed`](./system/)**. Notifications for every confirmed Solana slot, with the transaction count. Good fit for slot-aware indexers, block-height-keyed cron jobs, and catch-up workers.
- **[`transfers`](./system/)**. Every native SOL transfer and every SPL token transfer instruction on Solana mainnet. This is the highest-volume topic in the set. Useful for wallet activity trackers, exchange deposit watchers, and treasury analytics.
- **[`swaps_partitionless`](./system/)**. A single unified firehose of every DEX swap on Solana (PumpSwap, PumpFun, Raydium, Orca, Meteora), normalized into the shared `Swap` schema. Subscribe once, see everything.

### PumpFun topics (Solana's #1 memecoin launchpad)

- **[`create`](./pumpfun/)**. Every new PumpFun token launch, including name, symbol, creator wallet, mint, bonding-curve PDA, and metadata URI. Required for snipe bots and launch trackers.
- **[`trade`](./pumpfun/)**. Every buy and sell on PumpFun's bonding curve, with the full fee breakdown, reserve state, and an `ix_name` field indicating buy or sell.
- **[`graduate`](./pumpfun/)**. Fires when a token's bonding curve hits threshold and migrates to an AMM pool (typically PumpSwap). Used by bots that trade the first few seconds of post-graduation liquidity.
- **[`transaction`](./pumpfun/)**. Raw transaction metadata for every PumpFun-touching tx: first signer, compute unit limits, priority fees, tip info (Jito etc.), inner instruction counts. Feeds custom decoders and MEV analytics.
- **[`swaps`](./pumpfun/)**. PumpFun bonding-curve trades rendered through the unified `Swap` schema. Useful if you already have a Swap-shaped pipeline and don't want a second PumpFun-specific decoder.

### DEX swap topics (per-program)

- **[`pumpswap/swaps`](./pumpswap/)**. Every PumpSwap AMM swap. PumpSwap is where graduated PumpFun tokens trade, and it's one of the highest-volume AMMs on Solana.
- **[`raydium/amm_v4_swaps`](./raydium/)**. Classic Raydium AMM v4 swaps. Longest-running Solana AMM; still dominant for many pairs.
- **[`raydium/clmm_swaps`](./raydium/)**. Raydium concentrated liquidity market maker swaps. The single highest-volume Solana DEX stream we measured (50-60 events/sec steady).
- **[`raydium/cpmm_swaps`](./raydium/)**. Raydium's newer constant-product market maker swaps.
- **[`raydium/stable_swaps`](./raydium/)**. Raydium stable-pool swaps. Low volume but high-value pairs (stable/stable, SOL/mSOL, etc.).
- **[`orca/whirlpool_swaps`](./orca/)**. Every Orca Whirlpool swap. Orca Whirlpools are Solana's flagship concentrated-liquidity DEX (Uniswap v3-style).
- **[`meteora/dlmm_swaps`](./meteora/)**. Meteora DLMM (Dynamic Liquidity Market Maker) swaps. Meteora's high-volume flagship.
- **[`meteora/pools_swaps`](./meteora/)**. Meteora's legacy constant-product pools. Low volume. Included for completeness.
- **[`meteora/damm_swaps`](./meteora/)**. Meteora DAMM (Dynamic AMM) swaps. The newer Meteora AMM program.

## Supported languages

Every topic is implemented in every language. Click any cell to open the working example. Each is a self-contained mini-project with its own README, manifest file, proto definitions where needed, and tested output.

| Topic | Python | JS | TS | Rust | Go | C# | Java |
|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
| `blocks_confirmed` | [✓](./system/python/blocks_confirmed/) | [✓](./system/javascript/blocks_confirmed/) | [✓](./system/typescript/blocks_confirmed/) | [✓](./system/rust/blocks_confirmed/) | [✓](./system/go/blocks_confirmed/) | [✓](./system/csharp/blocks_confirmed/) | [✓](./system/java/blocks_confirmed/) |
| `transfers` | [✓](./system/python/transfers/) | [✓](./system/javascript/transfers/) | [✓](./system/typescript/transfers/) | [✓](./system/rust/transfers/) | [✓](./system/go/transfers/) | [✓](./system/csharp/transfers/) | [✓](./system/java/transfers/) |
| `swaps_partitionless` | [✓](./system/python/swaps_partitionless/) | [✓](./system/javascript/swaps_partitionless/) | [✓](./system/typescript/swaps_partitionless/) | [✓](./system/rust/swaps_partitionless/) | [✓](./system/go/swaps_partitionless/) | [✓](./system/csharp/swaps_partitionless/) | [✓](./system/java/swaps_partitionless/) |
| `pumpfun/create` | [✓](./pumpfun/python/create/) | [✓](./pumpfun/javascript/create/) | [✓](./pumpfun/typescript/create/) | [✓](./pumpfun/rust/create/) | [✓](./pumpfun/go/create/) | [✓](./pumpfun/csharp/create/) | [✓](./pumpfun/java/create/) |
| `pumpfun/trade` | [✓](./pumpfun/python/trade/) | [✓](./pumpfun/javascript/trade/) | [✓](./pumpfun/typescript/trade/) | [✓](./pumpfun/rust/trade/) | [✓](./pumpfun/go/trade/) | [✓](./pumpfun/csharp/trade/) | [✓](./pumpfun/java/trade/) |
| `pumpfun/graduate` | [✓](./pumpfun/python/graduate/) | [✓](./pumpfun/javascript/graduate/) | [✓](./pumpfun/typescript/graduate/) | [✓](./pumpfun/rust/graduate/) | [✓](./pumpfun/go/graduate/) | [✓](./pumpfun/csharp/graduate/) | [✓](./pumpfun/java/graduate/) |
| `pumpfun/transaction` | [✓](./pumpfun/python/transaction/) | [✓](./pumpfun/javascript/transaction/) | [✓](./pumpfun/typescript/transaction/) | [✓](./pumpfun/rust/transaction/) | [✓](./pumpfun/go/transaction/) | [✓](./pumpfun/csharp/transaction/) | [✓](./pumpfun/java/transaction/) |
| `pumpfun/swaps` | [✓](./pumpfun/python/swaps/) | [✓](./pumpfun/javascript/swaps/) | [✓](./pumpfun/typescript/swaps/) | [✓](./pumpfun/rust/swaps/) | [✓](./pumpfun/go/swaps/) | [✓](./pumpfun/csharp/swaps/) | [✓](./pumpfun/java/swaps/) |
| `pumpswap/swaps` | [✓](./pumpswap/python/swaps/) | [✓](./pumpswap/javascript/swaps/) | [✓](./pumpswap/typescript/swaps/) | [✓](./pumpswap/rust/swaps/) | [✓](./pumpswap/go/swaps/) | [✓](./pumpswap/csharp/swaps/) | [✓](./pumpswap/java/swaps/) |
| `raydium/amm_v4_swaps` | [✓](./raydium/python/amm_v4_swaps/) | [✓](./raydium/javascript/amm_v4_swaps/) | [✓](./raydium/typescript/amm_v4_swaps/) | [✓](./raydium/rust/amm_v4_swaps/) | [✓](./raydium/go/amm_v4_swaps/) | [✓](./raydium/csharp/amm_v4_swaps/) | [✓](./raydium/java/amm_v4_swaps/) |
| `raydium/clmm_swaps` | [✓](./raydium/python/clmm_swaps/) | [✓](./raydium/javascript/clmm_swaps/) | [✓](./raydium/typescript/clmm_swaps/) | [✓](./raydium/rust/clmm_swaps/) | [✓](./raydium/go/clmm_swaps/) | [✓](./raydium/csharp/clmm_swaps/) | [✓](./raydium/java/clmm_swaps/) |
| `raydium/cpmm_swaps` | [✓](./raydium/python/cpmm_swaps/) | [✓](./raydium/javascript/cpmm_swaps/) | [✓](./raydium/typescript/cpmm_swaps/) | [✓](./raydium/rust/cpmm_swaps/) | [✓](./raydium/go/cpmm_swaps/) | [✓](./raydium/csharp/cpmm_swaps/) | [✓](./raydium/java/cpmm_swaps/) |
| `raydium/stable_swaps` | [✓](./raydium/python/stable_swaps/) | [✓](./raydium/javascript/stable_swaps/) | [✓](./raydium/typescript/stable_swaps/) | [✓](./raydium/rust/stable_swaps/) | [✓](./raydium/go/stable_swaps/) | [✓](./raydium/csharp/stable_swaps/) | [✓](./raydium/java/stable_swaps/) |
| `orca/whirlpool_swaps` | [✓](./orca/python/whirlpool_swaps/) | [✓](./orca/javascript/whirlpool_swaps/) | [✓](./orca/typescript/whirlpool_swaps/) | [✓](./orca/rust/whirlpool_swaps/) | [✓](./orca/go/whirlpool_swaps/) | [✓](./orca/csharp/whirlpool_swaps/) | [✓](./orca/java/whirlpool_swaps/) |
| `meteora/dlmm_swaps` | [✓](./meteora/python/dlmm_swaps/) | [✓](./meteora/javascript/dlmm_swaps/) | [✓](./meteora/typescript/dlmm_swaps/) | [✓](./meteora/rust/dlmm_swaps/) | [✓](./meteora/go/dlmm_swaps/) | [✓](./meteora/csharp/dlmm_swaps/) | [✓](./meteora/java/dlmm_swaps/) |
| `meteora/pools_swaps` | [✓](./meteora/python/pools_swaps/) | [✓](./meteora/javascript/pools_swaps/) | [✓](./meteora/typescript/pools_swaps/) | [✓](./meteora/rust/pools_swaps/) | [✓](./meteora/go/pools_swaps/) | [✓](./meteora/csharp/pools_swaps/) | [✓](./meteora/java/pools_swaps/) |
| `meteora/damm_swaps` | [✓](./meteora/python/damm_swaps/) | [✓](./meteora/javascript/damm_swaps/) | [✓](./meteora/typescript/damm_swaps/) | [✓](./meteora/rust/damm_swaps/) | [✓](./meteora/go/damm_swaps/) | [✓](./meteora/csharp/damm_swaps/) | [✓](./meteora/java/damm_swaps/) |

### Language-specific quickstarts

#### Python, with grpcio

Python is the easiest entry point. Install `grpcio` and `grpcio-tools`, import the generated stubs, subscribe, iterate. Our examples embed the `.proto` in the script and compile it at startup, so every example is a single file with no pre-codegen step.

```python
import grpc, json, os
# (see system/python/blocks_confirmed/blocks_confirmed.py, ~80 lines)
```

[See all 17 Python examples →](./system/python/blocks_confirmed/)

#### TypeScript, with `@grpc/grpc-js`

TypeScript examples use `@grpc/grpc-js` alongside `@grpc/proto-loader` for runtime proto loading. They run under `tsx` for zero-compile dev ergonomics. Type definitions for every payload are included so autocomplete works out of the box.

```ts
import * as grpc from '@grpc/grpc-js';
// (see system/typescript/blocks_confirmed/blocks_confirmed.ts)
```

[See all 17 TypeScript examples →](./system/typescript/blocks_confirmed/)

#### JavaScript (Node.js)

Same stack as the TypeScript examples, just plain CommonJS. Drop into any Node.js project. Works on Node 18+.

[See all 17 JavaScript examples →](./system/javascript/blocks_confirmed/)

#### Rust, with tonic and prost

Rust examples use [tonic](https://github.com/hyperium/tonic) on top of [tokio](https://tokio.rs/), with webpki-roots for TLS (no system truststore dependency). Build with `cargo build --release`. First-time compile of tonic/prost takes around 90 seconds; after that, rebuilds are a few seconds.

[See all 17 Rust examples →](./system/rust/blocks_confirmed/)

#### Go, with `google.golang.org/grpc`

Go examples use the standard `google.golang.org/grpc` client. Generated pb stubs are checked into the repo, so `go run .` works immediately without running `protoc`. Every example ships with `go.mod` and `go.sum`.

[See all 17 Go examples →](./system/go/blocks_confirmed/)

#### C# / .NET, with `Grpc.Net.Client`

C# examples use [`Grpc.Net.Client`](https://www.nuget.org/packages/Grpc.Net.Client) plus [`Grpc.Tools`](https://www.nuget.org/packages/Grpc.Tools), which auto-generates stubs at build time. Targets .NET 10. `dotnet run` handles restore, build, and run.

[See all 17 C# examples →](./system/csharp/blocks_confirmed/)

#### Java, with grpc-java and Maven

Java examples use `grpc-netty-shaded`, `grpc-protobuf`, and `grpc-stub`, with `protobuf-maven-plugin` generating stubs at build time. Targets JDK 21 (`javac --release 21`). Includes Jackson for JSON payload decoding.

[See all 17 Java examples →](./system/java/blocks_confirmed/)

## Use cases

Every topic in this repo maps to real production use cases. A non-exhaustive list:

### Solana trading bots

- **PumpFun snipe bots.** Subscribe to `pumpfun/create`, match tokens against your criteria (creator whitelist, symbol pattern, metadata URL regex), and execute a buy on the bonding curve in the same slot.
- **Graduation snipers.** Subscribe to `pumpfun/graduate`, identify tokens migrating to PumpSwap, front-run the first post-graduation pool liquidity.
- **Copy trading.** Subscribe to `pumpfun/trade` or any swap topic, filter by `user` / `trader`, mirror a whale wallet's moves.
- **Cross-DEX arbitrage.** Subscribe to `raydium/clmm_swaps`, `orca/whirlpool_swaps`, and `meteora/dlmm_swaps` in parallel. Compare quotes on the same mint pair. Execute an atomic swap when the spread crosses your threshold.
- **MEV / backrunning.** Subscribe to `pumpfun/transaction` or `system/transfers`, classify by compute budget, priority fee, and tip amount, and queue profitable reactions for the next slot.

### Solana analytics and indexing

- **DEX volume leaderboards.** Aggregate `Swap` events across every DEX topic live. Compute 24h / 7d rolling volume per pair, per DEX, per pool.
- **Token launch trackers.** Index every `pumpfun/create` event into a searchable database keyed by mint → metadata → creator → trade history.
- **Graduation dashboards.** Track PumpFun bonding-curve fills. Compute time-to-graduation, graduation volume, and post-graduation price action.
- **Wallet activity feeds.** Subscribe to `system/transfers` filtered by `from_wallet` or `to_wallet` for a Solscan-style account timeline.
- **Liquidity flow monitoring.** Track `input_amount` and `output_amount` on specific pools to detect whale LP adds and removes.

### Infrastructure and indexers

- **DEX aggregators.** Ingest the shared `Swap` schema from 11 different AMM programs and surface best-execution quotes without writing per-DEX decoders.
- **Price oracles.** Compute volume-weighted price feeds per mint pair from the full `swaps_partitionless` firehose.
- **Token holder indexers.** Join `system/transfers` by `token_address` to maintain real-time holder counts and balance snapshots.
- **Notification services.** Push wallet-activity alerts, rug warnings, or graduation notifications via webhook, push, or email by subscribing and filtering client-side.

### Learning Solana gRPC

These 119 examples cover 7 different gRPC client libraries across the major languages. If you're trying to understand how `x-api-key` metadata works, how to stream over TLS, or how to handle `SubscribeResponse` bytes in your language, start here.

## How it works

You open a TLS gRPC stream to `stream-1.nln.clr3.org:443`, attach your API key as `x-api-key` metadata, call `nln.stream.v1.StreamService.Subscribe` with a topic name, and consume a long-lived stream of decoded events. Median latency from block confirmation to receipt is under 50ms. That's the entire developer surface.

The gRPC service definition is in each task's `stream_service.proto`. [`docs/schemas.md`](./docs/schemas.md) documents every payload type.

## Comparison vs other Solana data providers

There's no shortage of options for Solana real-time data. Here's how NoLimitNodes stacks up against the alternatives most teams evaluate:

| Feature | This repo / NoLimitNodes | Yellowstone gRPC (generic) | Helius Atlas / Enhanced | Shyft | Triton |
|---|---|---|---|---|---|
| Pre-decoded DEX swaps (single schema across 11 AMMs) | ✓ | ✗ (raw tx) | partial | partial | ✗ (raw tx) |
| PumpFun native events (create/trade/graduate) | ✓ | ✗ | partial | ✓ | ✗ |
| Unified `Swap` schema | ✓ | ✗ | ✗ | ✗ | ✗ |
| 7-language reference clients | ✓ | partial | ✓ | ✓ | partial |
| Free tier sufficient for this repo | ✓ | varies | ✓ | ✓ | ✗ |
| MIT-licensed reference code | ✓ | partial | partial | partial | partial |

**When to pick this over Yellowstone gRPC.** Yellowstone hands you raw transaction and account data. You write the decoders. That's flexible but expensive in eng time. If your goal is "subscribe to every PumpSwap swap," the NoLimitNodes `Swap` stream saves weeks of decoder work per DEX.

**When Yellowstone still makes sense.** You need account-level streams for programs not covered by the NoLimitNodes decoders, or you want raw tx data for custom analytics. Yellowstone is the right primitive.

**When to pick this over Helius Atlas / Enhanced.** You need normalized per-DEX swap streams across Raydium, Orca, Meteora, and PumpSwap, not just "all Solana transactions". The shared `Swap` schema here is significantly easier to work with.

**Migrating from another provider.** Every example here reads `NLN_API_KEY` from env, hits one gRPC endpoint (`stream-1.nln.clr3.org:443`), and uses `x-api-key` metadata. Swap your client's endpoint and auth header; the rest of your pipeline stays the same.

## Common patterns

Every example in this repo is deliberately minimal, ~70-100 lines. Production systems layer on the patterns below. Snippets are Python for brevity; the same logic holds in every language.

### Reconnect with exponential backoff

```python
import time, random
delay = 1.0
while True:
    try:
        stream_blocks()   # your subscribe loop
        delay = 1.0       # reset on clean run
    except Exception as e:
        print(f"disconnected: {e}; reconnecting in {delay:.1f}s")
        time.sleep(delay + random.random())
        delay = min(delay * 2, 60.0)
```

### Client-side filtering

Every `Subscribe` call delivers the full firehose. Filter in your client:

```python
for msg in stub.Subscribe(request, metadata=metadata):
    swap = json.loads(msg.payload)
    # e.g. only Orca whale buys of ≥10 SOL
    if swap.get("dex") == "orca_whirlpool" and (swap.get("net_sol") or 0) < -10:
        handle_whale_buy(swap)
```

### Subscribe to multiple topics in parallel

Open one channel and spawn N `Subscribe` coroutines, threads, or goroutines (one per topic). API-key quotas cap concurrent streams; see [nolimitnodes.com](https://nolimitnodes.com).

### Switch to PROTO for smaller wire size

Change `format=JSON` to `format=PROTO` in the `SubscribeRequest`. Decode the payload with your compiled proto stubs. That cuts wire size by roughly 30-40%. All examples here default to JSON for readability.

### Track offsets for at-least-once processing

Persist `(topic, offset)` after each successfully processed message. On reconnect, resume from the last stored offset.

### Monitor end-to-end latency

`SubscribeResponse.timestamp_ms` is the server publish time. Subtract your client's receipt time for a live latency gauge. Typical reading: under 50ms.

## Why NoLimitNodes

- **Unlimited requests** on the RPC side. No per-request caps or credit systems.
- **Every protocol, one key.** HTTP RPC, WebSocket RPC, gRPC streams (this repo), data streams.
- **Sub-50ms latency** at the median.
- **99.99% uptime** with automatic failover.
- **Normalized schemas.** One `Swap` schema covers 11 AMMs. No per-DEX decoder maintenance.
- **Developer-first.** This repo exists. [Full docs](https://nolimitnodes.com/docs). 24/7 support.

[Register for a 5-day free Pro trial and grab your API key →](https://app.nolimitnodes.com/register)

## Repo layout

```
.
├── system/           # network-wide topics (blocks, transfers, cross-DEX firehose)
├── pumpfun/          # memecoin launchpad (create, trade, graduate, transaction, swaps)
├── pumpswap/         # PumpSwap AMM (post-graduation swaps)
├── raydium/          # AMM v4, CLMM, CPMM, stable pools
├── orca/             # Whirlpool concentrated liquidity
├── meteora/          # DLMM, Pools, DAMM
│
├── docs/
│   └── schemas.md        # payload reference for every topic
│
├── .github/              # issue + PR templates
├── CONTRIBUTING.md
├── SECURITY.md
├── LICENSE               # MIT
└── README.md             # you are here
```

Each program folder (e.g. `pumpfun/`) contains:

```
pumpfun/
├── README.md                     # program overview + use cases + language matrix
├── python/
│   ├── create/
│   │   ├── create.py             # single-file runnable example
│   │   └── README.md             # quickstart, schema, adaptations, production tips
│   ├── trade/
│   ├── graduate/
│   ├── transaction/
│   └── swaps/
├── javascript/
├── typescript/
├── rust/
├── go/
├── csharp/
└── java/
```

One task equals one folder equals one runnable project. Clone a single folder and it runs.

## FAQ

<details>
<summary><b>How do I stream Solana DEX swaps in real time?</b></summary>

Subscribe to one of the `Swap` topics. For all DEXes at once, use `system/swaps_partitionless`. For a specific DEX, use the per-DEX topic (e.g. `raydium/clmm_swaps`). Every language in this repo has a working example that streams decoded swaps in under 30 seconds.
</details>

<details>
<summary><b>How do I get PumpFun launch data?</b></summary>

Subscribe to `prod.rpc.solana.pumpfun.create`. Every new PumpFun launch arrives as a `CreateEntry` event with mint, name, symbol, creator wallet, bonding curve PDA, and metadata URI. See [`pumpfun/<lang>/create/`](./pumpfun/) for your language.
</details>

<details>
<summary><b>How do I detect PumpFun graduations?</b></summary>

Subscribe to `prod.rpc.solana.pumpfun.graduate`. The `GraduateEvent` fires the moment a token's bonding curve hits threshold and migrates to an AMM pool (typically PumpSwap). Low volume (~1-5/min) but every event is high-signal for snipers. See [`pumpfun/<lang>/graduate/`](./pumpfun/).
</details>

<details>
<summary><b>Is there a Yellowstone gRPC alternative for Solana?</b></summary>

Yes. The NoLimitNodes streaming service this repo demonstrates. The key difference: Yellowstone delivers raw transactions and account updates (you write the decoders); NoLimitNodes delivers pre-decoded, normalized events. Both have their place. See [comparison](#comparison-vs-other-solana-data-providers).
</details>

<details>
<summary><b>How fast are the streams?</b></summary>

Median latency from block confirmation to client receipt is under 50ms. The `SubscribeResponse.timestamp_ms` field lets you measure end-to-end latency from your own client.
</details>

<details>
<summary><b>Do I need a paid plan to run the examples?</b></summary>

No. Signing up at [app.nolimitnodes.com/register](https://app.nolimitnodes.com/register) gives you a 5-day free Pro trial with no credit card required. Every example in this repo runs on that trial key.
</details>

<details>
<summary><b>How do I decode a <code>SubscribeResponse.payload</code>?</b></summary>

When you request `format=JSON` (the default here), `payload` is UTF-8 JSON bytes. Decode with your language's JSON parser: `json.loads` in Python, `JSON.parse` in JS/TS, `serde_json` in Rust, `encoding/json` in Go, `System.Text.Json` in C#, Jackson in Java.

For smaller wire size, request `format=PROTO` and decode with compiled proto stubs matching the topic's event type. See [`docs/schemas.md`](./docs/schemas.md) for proto definitions.
</details>

<details>
<summary><b>How do I handle stream disconnects?</b></summary>

Wrap your subscribe loop in exponential backoff on `UNAVAILABLE`, `CANCELLED`, and connection-reset errors. The examples here exit cleanly on Ctrl+C but don't implement auto-reconnect. See the [reconnection pattern](#reconnect-with-exponential-backoff) above for the ten-line addition.
</details>

<details>
<summary><b>Can I use this with Python async / asyncio?</b></summary>

The examples use blocking `grpcio` for simplicity. For async, swap `grpc.secure_channel(...)` for `grpc.aio.secure_channel(...)` and `async for msg in stub.Subscribe(...)`. Everything else is identical. The [grpcio docs](https://grpc.io/docs/languages/python/) have full AsyncIO coverage.
</details>

<details>
<summary><b>Does this work on Windows?</b></summary>

Yes. Python, JS, TS, Rust, Go, C#, and Java all work on Windows 10+. Maven and OpenJDK setup is trickier on Windows than macOS, so consider WSL2 for Java dev.
</details>

<details>
<summary><b>How do I benchmark this against my current provider?</b></summary>

Run two clients side by side (one pointed at your current provider, one at this repo's example). Compare: (a) events received per second, (b) end-to-end latency using the server timestamp, (c) schema completeness for the DEXes you care about.
</details>

<details>
<summary><b>Can I contribute a new language?</b></summary>

Yes. See [CONTRIBUTING.md](./CONTRIBUTING.md). Most-requested candidates: Kotlin, Swift, Elixir, Ruby, PHP.
</details>

## Glossary

**AMM.** Automated Market Maker. On-chain liquidity pool that lets anyone swap between two assets.

**Bonding curve.** PumpFun's pre-graduation pricing mechanism. Each buy raises the price, each sell lowers it, all within a fixed formula.

**CLMM.** Concentrated Liquidity Market Maker. LPs provide liquidity in specific price ranges rather than across the full curve. Orca Whirlpools and Raydium CLMM are the Solana flagships.

**CPMM.** Constant Product Market Maker. `x * y = k`. Simplest AMM math.

**DAMM.** Dynamic AMM. Meteora's newer AMM with dynamic fee adjustment.

**DLMM.** Dynamic Liquidity Market Maker. Meteora's flagship. Bin-based liquidity with dynamic fees.

**Graduation.** When a PumpFun token's bonding curve reaches ~85 SOL and migrates to a PumpSwap AMM pool.

**Partitioned topic.** A streaming topic where messages are split across partitions by a key (e.g. trader wallet) for horizontal scale. Partitionless topics deliver one ordered stream to every subscriber.

**PumpFun.** Solana's #1 memecoin launchpad. Tokens start on bonding curves and graduate to AMMs.

**PumpSwap.** PumpFun's AMM. Post-graduation PumpFun tokens trade here.

**SPL token.** Solana's token standard (analogous to ERC-20 on Ethereum).

**Whirlpool.** Orca's concentrated-liquidity pool type.

## Contributing

PRs welcome. See [CONTRIBUTING.md](./CONTRIBUTING.md) for the checklist, style guide, and guidance on adding new languages, topics, or fixing schema drift.

## License

[MIT](./LICENSE). Free to use for any purpose, commercial or otherwise.

## Related resources

- [NoLimitNodes: Solana RPC and streaming infrastructure](https://nolimitnodes.com)
- [NoLimitNodes documentation](https://nolimitnodes.com/docs)
- [NoLimitNodes blog](https://nolimitnodes.com/blog)
- [gRPC core concepts](https://grpc.io/docs/what-is-grpc/core-concepts/)
- [Solana program library (SPL)](https://spl.solana.com/)
- [PumpFun](https://pump.fun)
- [Raydium](https://raydium.io)
- [Orca](https://www.orca.so)
- [Meteora](https://www.meteora.ag)

## Related repositories

More open-source tools from NoLimitNodes:

- [yellowstone-grpc-typescript-client](https://github.com/no-limit-nodes/yellowstone-grpc-typescript-client): Yellowstone gRPC client in TypeScript with filters, keepalive and reconnects
- [every-solana-program-decoded](https://github.com/no-limit-nodes/every-solana-program-decoded): Instruction and event reference for 37 Solana programs
- [hyperpipes-consumers](https://github.com/no-limit-nodes/hyperpipes-consumers): Read decoded Solana events from Kafka, Redpanda, Redis, NATS and ClickHouse
- [solana-new-pool-alert-bot](https://github.com/no-limit-nodes/solana-new-pool-alert-bot): Detect new Raydium, Meteora, Orca and PumpSwap pools over Yellowstone gRPC
- [solana-mev-data-reference](https://github.com/no-limit-nodes/solana-mev-data-reference): Definitions and a JSON Schema for Solana MEV, arbitrage and DEX data

See [all NoLimitNodes repositories](https://github.com/no-limit-nodes).

---

<p align="center">
  <b>Ready to stream Solana in real time?</b><br>
  <a href="https://app.nolimitnodes.com/register">Register, get a 5-day free Pro trial, grab your API key →</a>
</p>
