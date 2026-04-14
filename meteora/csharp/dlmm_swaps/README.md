# Meteora DLMM Swaps — C#

> Stream every decoded swap on Meteora's DLMM program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-C%23-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.meteora_dlmm` — every swap on Meteora's Dynamic Liquidity Market Maker, the flagship high-volume DEX.

**Sample event:**

```json
{
  "signature": "...",
  "slot": "413135049",
  "tx_index": 3,
  "dex": "meteora_dlmm",
  "trader": "HQE876dG...",
  "pool": "...",
  "input_amount": "49400000",
  "output_amount": "9527",
  "direction": true,
  "input_mint": "...",
  "output_mint": "...",
  "input_amount_decimal": "0.049400",
  "output_amount_decimal": "0.000009527",
  "input_decimals": 9,
  "output_decimals": 6,
  "net_sol": -5.001e-06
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
→ subscribing to prod.mat.solana.program.swaps.meteora_dlmm
slot=413135049  dex=meteora_dlmm  trader=HQE876dG..  in=0.049400  out=0.000009527  net_sol=-5.001E-06
slot=413135049  dex=meteora_dlmm  trader=CoytskTK..  in=219.745123  out=257.642671  net_sol=-5.001E-06
slot=413135049  dex=meteora_dlmm  trader=HU23r7Uo..  in=7038.956737  out=0.024187211  net_sol=
```

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- `Grpc.Net.Client` `GrpcChannel.ForAddress("https://stream-1.nln.clr3.org:443")` — TLS by default.
- `x-api-key` attached via a `Metadata` header on the call.
- `Grpc.Tools` generates the stubs from `stream_service.proto` at build time (see [`DlmmSwaps.csproj`](./DlmmSwaps.csproj)).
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

| [✓ Python](../../python/dlmm_swaps/) | [✓ JS](../../javascript/dlmm_swaps/) | [✓ TS](../../typescript/dlmm_swaps/) | [✓ Rust](../../rust/dlmm_swaps/) | [✓ Go](../../go/dlmm_swaps/) | [✓ Java](../../java/dlmm_swaps/) |
|---|---|---|---|---|---|

Other Meteora streams:

- [Pools](../pools_swaps/) — legacy constant-product pools
- [DAMM](../damm_swaps/) — newer dynamic AMM

Related DEX streams: [pumpswap](../../../pumpswap/csharp/swaps/) · [raydium clmm](../../../raydium/csharp/clmm_swaps/) · [orca whirlpool](../../../orca/csharp/whirlpool_swaps/) · [cross-DEX firehose](../../../system/csharp/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
