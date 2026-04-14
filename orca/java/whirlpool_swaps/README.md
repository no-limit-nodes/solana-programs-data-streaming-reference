# Orca Whirlpool Swaps — Java

> Stream every decoded Orca Whirlpool concentrated-liquidity swap on Solana, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Java-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.orca_whirlpool` — every decoded Whirlpool swap.

**Sample event:**

```json
{
  "signature": "...",
  "slot": "413135142",
  "tx_index": 7,
  "dex": "orca_whirlpool",
  "trader": "...",
  "pool": "...",
  "input_mint": "...",
  "output_mint": "...",
  "input_amount": "132170",
  "output_amount": "98889987",
  "input_amount_decimal": "0.00132170",
  "output_amount_decimal": "98.889987",
  "input_decimals": 8,
  "output_decimals": 6,
  "direction": true,
  "net_sol": -8.93e-06
}
```

Full schema: [`docs/schemas.md#swap`](../../../docs/schemas.md#swap)

## Quickstart

```bash
# 1. Install — Maven pulls grpc-java + jackson on first build

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
mvn -q compile exec:java
```

**Sample output:**

```
→ subscribing to prod.mat.solana.program.swaps.orca_whirlpool
slot=413135142  dex=orca_whirlpool  trader=6E6EC11e..  in=0.00132170  out=98.889987  net_sol=-8.93E-6
slot=413135142  dex=orca_whirlpool  trader=Kkb8BKVc..  in=0.273455  out=1498.135802441  net_sol=null
slot=413135142  dex=orca_whirlpool  trader=HvQNwkAc..  in=1498.135802441  out=16.971667  net_sol=null
slot=413135142  dex=orca_whirlpool  trader=7ZWfvugG..  in=0.718296  out=3909.577180644  net_sol=null
```

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- `src/main/proto/stream_service.proto` holds the service definition; the
  `protobuf-maven-plugin` generates Java stubs under `com.nln.stream.v1` on
  every `mvn compile`.
- Opens a TLS channel via
  `Grpc.newChannelBuilder(ENDPOINT, TlsChannelCredentials.create())`, which
  uses the JVM default trust store.
- Attaches `NLN_API_KEY` as `x-api-key` metadata on every RPC via
  `MetadataUtils.newAttachHeadersInterceptor`, so the header travels with every
  call without explicit plumbing.
- Requests `OutputFormat.JSON`; each `SubscribeResponse.getPayload()` is UTF-8
  JSON bytes, parsed with Jackson's `ObjectMapper.readTree`.
- The blocking stub returns an `Iterator<SubscribeResponse>` — a `while
  (it.hasNext())` loop provides backpressure for free.
- A shutdown hook calls `channel.shutdownNow()` on Ctrl+C, which exits the
  iterator cleanly.

See [`src/main/java/com/nln/reference/WhirlpoolSwaps.java`](src/main/java/com/nln/reference/WhirlpoolSwaps.java) for the source.

## Adapting this example

- **Filter whales:** `Double.parseDouble(textOrNull(swap, "input_amount_decimal"))
  > 1.0`.
- **Track a pool:** `if (textOrNull(swap, "pool").equals("<addr>"))`.
- **Cross-DEX arb:** pair with [`raydium/java/clmm_swaps`](../../../raydium/java/clmm_swaps/)
  and [`meteora/java/dlmm_swaps`](../../../meteora/java/dlmm_swaps/) for
  CLMM-to-CLMM opportunities.
- **Reconnect:** wrap the `subscribe` call in a loop that catches
  `StatusRuntimeException` and sleeps with exponential backoff.

## Production considerations

- **Backpressure:** the blocking-stub iterator pulls one message at a time;
  slow work inside the loop naturally slows the server. For fan-out, hand
  decoded events to a bounded `BlockingQueue` or a
  `SubmissionPublisher<JsonNode>` so consumers dictate pace. Call
  `channel.shutdownNow()` to interrupt a blocked iterator at shutdown.
- **Optional fields:** `direction`, `net_sol`, and `is_atomic` may be absent;
  the `textOrNull` helper returns the literal string `"null"` so you see
  explicit absence in the output instead of an NPE.
- **TLS:** `TlsChannelCredentials.create()` uses the JVM default trust store.
- **Rate limits:** free tier is enough for this demo;
  see [nolimitnodes.com](https://nolimitnodes.com) for
  production limits.

## More examples

Same task in another language:

- [Python](../../python/whirlpool_swaps/) · [JavaScript](../../javascript/whirlpool_swaps/) · [TypeScript](../../typescript/whirlpool_swaps/) · [Rust](../../rust/whirlpool_swaps/) · [Go](../../go/whirlpool_swaps/) · [C#](../../csharp/whirlpool_swaps/)

Other CLMM-style DEX streams:

- [Raydium CLMM](../../../raydium/java/clmm_swaps/)
- [Meteora DLMM](../../../meteora/java/dlmm_swaps/)
- [Cross-DEX firehose](../../../system/java/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
