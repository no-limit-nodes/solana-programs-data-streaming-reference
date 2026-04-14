# Meteora DLMM Swaps — Java

> Stream every decoded swap on Meteora's DLMM program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Java-blue)]()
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
#    (none — Maven resolves dependencies on build)

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
mvn -q compile exec:java
```

**Sample output:**

```
→ subscribing to prod.mat.solana.program.swaps.meteora_dlmm
slot=413135049  dex=meteora_dlmm  trader=HQE876dG..  in=0.049400  out=0.000009527  net_sol=-5.001E-06
slot=413135049  dex=meteora_dlmm  trader=CoytskTK..  in=219.745123  out=257.642671  net_sol=-5.001E-06
slot=413135049  dex=meteora_dlmm  trader=HU23r7Uo..  in=7038.956737  out=0.024187211  net_sol=null
```

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- `io.grpc:grpc-netty-shaded` channel built via `ManagedChannelBuilder.forTarget("stream-1.nln.clr3.org:443").useTransportSecurity()`.
- `x-api-key` added via a `Metadata` instance and `MetadataUtils.attachHeaders(stub, md)`.
- `protobuf-maven-plugin` generates stubs from `src/main/proto/stream_service.proto` at build time.
- Uses the blocking stub's iterator — `hasNext()` / `next()` drives the loop; `channel.shutdownNow()` on `Runtime.getRuntime().addShutdownHook(...)` terminates cleanly.
- Payloads decoded with Jackson into a `SwapEvent` POJO.

See [`src/main/java/com/nln/reference/DlmmSwaps.java`](./src/main/java/com/nln/reference/DlmmSwaps.java) for the source.

## Adapting this example

- **Filter large SOL-in swaps:** `if (swap.netSol != null && swap.netSol < -10) { ... }`
- **Track a single pool:** `if ("<pool address>".equals(swap.pool)) { ... }`
- **Cross-DEX arb:** pair with [`raydium/`](../../../raydium/java/clmm_swaps/), [`orca/`](../../../orca/java/whirlpool_swaps/), [`pumpswap/`](../../../pumpswap/java/swaps/).
- **Reconnect:** catch `StatusRuntimeException`, reconnect with exponential backoff.

## Production considerations

- **Backpressure:** the blocking-stub iterator paces itself. For higher throughput, switch to the async stub with a `ClientCallStreamObserver` and manual `request(n)` flow control.
- **Optional fields:** model `direction`, `netSol`, `isAtomic` as boxed `Boolean` / `Double`.
- **TLS:** `useTransportSecurity()` uses the JVM trust store.
- **Rate limits:** see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [✓ Python](../../python/dlmm_swaps/) | [✓ JS](../../javascript/dlmm_swaps/) | [✓ TS](../../typescript/dlmm_swaps/) | [✓ Rust](../../rust/dlmm_swaps/) | [✓ Go](../../go/dlmm_swaps/) | [✓ C#](../../csharp/dlmm_swaps/) |
|---|---|---|---|---|---|

Other Meteora streams:

- [Pools](../pools_swaps/) — legacy constant-product pools
- [DAMM](../damm_swaps/) — newer dynamic AMM

Related DEX streams: [pumpswap](../../../pumpswap/java/swaps/) · [raydium clmm](../../../raydium/java/clmm_swaps/) · [orca whirlpool](../../../orca/java/whirlpool_swaps/) · [cross-DEX firehose](../../../system/java/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
