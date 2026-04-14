# Meteora Pools Swaps — C#

> Stream every decoded swap on Meteora's Pools program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-C%23-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.meteora_pools` — every swap on Meteora's classic constant-product Pools program (low-volume legacy).

**Sample event:**

<!-- pools_swaps is sparse; live sample not captured -->

```json
{
  "signature": "...",
  "slot": "...",
  "tx_index": 0,
  "dex": "meteora_pools",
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

Full schema: [`docs/schemas.md#swap`](../../../docs/schemas.md#swap)

## Quickstart

```bash
# 1. Install
#    (none — dotnet restores on first run)

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
dotnet run
```

**Sample output:**

```
→ subscribing to prod.mat.solana.program.swaps.meteora_pools
(no events during this capture window)
```

> **Note on volume:** Meteora's legacy Pools program is currently low activity — the stream may be quiet for extended periods. The code is correct; the program is simply idle. For a live-by-default demo try [DLMM](../dlmm_swaps/) or [DAMM](../damm_swaps/).

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- `Grpc.Net.Client` `GrpcChannel.ForAddress("https://stream-1.nln.clr3.org:443")` — TLS by default.
- `x-api-key` attached via a `Metadata` header on the call.
- `Grpc.Tools` generates the stubs from `stream_service.proto` at build time (see [`PoolsSwaps.csproj`](./PoolsSwaps.csproj)).
- Consumes the stream with `await foreach (var msg in call.ResponseStream.ReadAllAsync(cts.Token))`.
- `CancellationTokenSource` wired to `Console.CancelKeyPress` for clean shutdown on `Ctrl+C`.

See [`Program.cs`](./Program.cs) for the source.

## Adapting this example

- **Filter large SOL-in swaps:** `if (swap.NetSol is double n && n < -10) { ... }`
- **Track a single pool:** `if (swap.Pool == "<pool address>") { ... }`
- **Cross-DEX arb:** pair with [`raydium/`](../../../raydium/csharp/clmm_swaps/), [`orca/`](../../../orca/csharp/whirlpool_swaps/), [`pumpswap/`](../../../pumpswap/csharp/swaps/).
- **Reconnect:** catch `RpcException`, reconnect with exponential backoff and jitter.

## Production considerations

- **Backpressure:** `await foreach` naturally paces. For multi-consumer fan-out, use `System.Threading.Channels` with a bounded channel.
- **Optional fields:** model `direction`, `net_sol`, `is_atomic` as `bool?` / `double?` in the DTO.
- **TLS:** `GrpcChannel.ForAddress` uses the platform trust store; no extra config.
- **Rate limits:** see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [✓ Python](../../python/pools_swaps/) | [✓ JS](../../javascript/pools_swaps/) | [✓ TS](../../typescript/pools_swaps/) | [✓ Rust](../../rust/pools_swaps/) | [✓ Go](../../go/pools_swaps/) | [✓ Java](../../java/pools_swaps/) |
|---|---|---|---|---|---|

Other Meteora streams:

- [DLMM](../dlmm_swaps/) — flagship dynamic-liquidity market maker
- [DAMM](../damm_swaps/) — newer dynamic AMM

Related DEX streams: [pumpswap](../../../pumpswap/csharp/swaps/) · [raydium clmm](../../../raydium/csharp/clmm_swaps/) · [orca whirlpool](../../../orca/csharp/whirlpool_swaps/) · [cross-DEX firehose](../../../system/csharp/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
