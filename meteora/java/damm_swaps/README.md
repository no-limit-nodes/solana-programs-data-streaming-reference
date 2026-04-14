# Meteora DAMM Swaps — Java

> Stream every decoded swap on Meteora's DAMM program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Java-blue)]()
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
#    (none — Maven resolves dependencies on build)

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
mvn -q compile exec:java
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

- `io.grpc:grpc-netty-shaded` channel built via `ManagedChannelBuilder.forTarget("stream-1.nln.clr3.org:443").useTransportSecurity()`.
- `x-api-key` added via a `Metadata` instance and `MetadataUtils.attachHeaders(stub, md)`.
- `protobuf-maven-plugin` generates stubs from `src/main/proto/stream_service.proto` at build time.
- Uses the blocking stub's iterator — `hasNext()` / `next()` drives the loop; `channel.shutdownNow()` on `Runtime.getRuntime().addShutdownHook(...)` terminates cleanly.
- Payloads decoded with Jackson into a `SwapEvent` POJO.

See [`src/main/java/com/nln/reference/DammSwaps.java`](./src/main/java/com/nln/reference/DammSwaps.java) for the source.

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

| [✓ Python](../../python/damm_swaps/) | [✓ JS](../../javascript/damm_swaps/) | [✓ TS](../../typescript/damm_swaps/) | [✓ Rust](../../rust/damm_swaps/) | [✓ Go](../../go/damm_swaps/) | [✓ C#](../../csharp/damm_swaps/) |
|---|---|---|---|---|---|

Other Meteora streams:

- [DLMM](../dlmm_swaps/) — flagship dynamic-liquidity market maker
- [Pools](../pools_swaps/) — legacy constant-product pools

Related DEX streams: [pumpswap](../../../pumpswap/java/swaps/) · [raydium clmm](../../../raydium/java/clmm_swaps/) · [orca whirlpool](../../../orca/java/whirlpool_swaps/) · [cross-DEX firehose](../../../system/java/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
