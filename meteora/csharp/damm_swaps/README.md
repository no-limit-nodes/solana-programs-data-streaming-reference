# Meteora DAMM Swaps — C#

> Stream every decoded swap on Meteora's DAMM program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-C%23-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.meteora_damm` — every swap on Meteora's Dynamic AMM program (the newer DAMM).

**Sample event:**

```json
{
  "signature": "...",
  "slot": "413135059",
  "tx_index": 1,
  "dex": "meteora_damm",
  "trader": "HSoF9swX...",
  "pool": "...",
  "input_amount": "409286905",
  "output_amount": "78759145335",
  "direction": true,
  "input_mint": "...",
  "output_mint": "...",
  "input_amount_decimal": "0.409286905",
  "output_amount_decimal": "78759.145335",
  "input_decimals": 9,
  "output_decimals": 6,
  "net_sol": -0.409292905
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
→ subscribing to prod.mat.solana.program.swaps.meteora_damm
slot=413135059  dex=meteora_damm  trader=HSoF9swX..  in=0.409286905  out=78759.145335  net_sol=-0.409292905
slot=413135059  dex=meteora_damm  trader=4zBew2bz..  in=98.385218  out=0.000099900  net_sol=9.449E-05
slot=413135059  dex=meteora_damm  trader=DgVycycX..  in=8414.683250  out=0.006995835  net_sol=0.006990425
```

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- `Grpc.Net.Client` `GrpcChannel.ForAddress("https://stream-1.nln.clr3.org:443")` — TLS by default.
- `x-api-key` attached via a `Metadata` header on the call.
- `Grpc.Tools` generates the stubs from `stream_service.proto` at build time (see [`DammSwaps.csproj`](./DammSwaps.csproj)).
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

| [✓ Python](../../python/damm_swaps/) | [✓ JS](../../javascript/damm_swaps/) | [✓ TS](../../typescript/damm_swaps/) | [✓ Rust](../../rust/damm_swaps/) | [✓ Go](../../go/damm_swaps/) | [✓ Java](../../java/damm_swaps/) |
|---|---|---|---|---|---|

Other Meteora streams:

- [DLMM](../dlmm_swaps/) — flagship dynamic-liquidity market maker
- [Pools](../pools_swaps/) — legacy constant-product pools

Related DEX streams: [pumpswap](../../../pumpswap/csharp/swaps/) · [raydium clmm](../../../raydium/csharp/clmm_swaps/) · [orca whirlpool](../../../orca/csharp/whirlpool_swaps/) · [cross-DEX firehose](../../../system/csharp/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
