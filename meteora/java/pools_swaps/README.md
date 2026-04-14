# Meteora Pools Swaps — Java

> Stream every decoded swap on Meteora's Pools program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Java-blue)]()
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
#    (none — Maven resolves dependencies on build)

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
mvn -q compile exec:java
```

**Sample output:**

```
→ subscribing to prod.mat.solana.program.swaps.meteora_pools
(no events during this capture window)
```

> **Note on volume:** Meteora's legacy Pools program is currently low activity — the stream may be quiet for extended periods. The code is correct; the program is simply idle. For a live-by-default demo try [DLMM](../dlmm_swaps/) or [DAMM](../damm_swaps/).

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- `io.grpc:grpc-netty-shaded` channel built via `ManagedChannelBuilder.forTarget("stream-1.nln.clr3.org:443").useTransportSecurity()`.
- `x-api-key` added via a `Metadata` instance and `MetadataUtils.attachHeaders(stub, md)`.
- `protobuf-maven-plugin` generates stubs from `src/main/proto/stream_service.proto` at build time.
- Uses the blocking stub's iterator — `hasNext()` / `next()` drives the loop; `channel.shutdownNow()` on `Runtime.getRuntime().addShutdownHook(...)` terminates cleanly.
- Payloads decoded with Jackson into a `SwapEvent` POJO.

See [`src/main/java/com/nln/reference/PoolsSwaps.java`](./src/main/java/com/nln/reference/PoolsSwaps.java) for the source.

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

| [✓ Python](../../python/pools_swaps/) | [✓ JS](../../javascript/pools_swaps/) | [✓ TS](../../typescript/pools_swaps/) | [✓ Rust](../../rust/pools_swaps/) | [✓ Go](../../go/pools_swaps/) | [✓ C#](../../csharp/pools_swaps/) |
|---|---|---|---|---|---|

Other Meteora streams:

- [DLMM](../dlmm_swaps/) — flagship dynamic-liquidity market maker
- [DAMM](../damm_swaps/) — newer dynamic AMM

Related DEX streams: [pumpswap](../../../pumpswap/java/swaps/) · [raydium clmm](../../../raydium/java/clmm_swaps/) · [orca whirlpool](../../../orca/java/whirlpool_swaps/) · [cross-DEX firehose](../../../system/java/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
