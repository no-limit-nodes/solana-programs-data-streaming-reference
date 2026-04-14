# Swaps (partitionless firehose) — Java

> Stream every DEX swap on Solana — pumpfun, pumpswap, raydium, orca, meteora and more — in one unified topic, using NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Java-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.program.swaps-partitionless` — every DEX trade across all supported programs, normalized into a single `Swap` schema. Volume is 10+ events per second.

**Sample event:**
```json
{
  "signature": "Weggd...",
  "slot": "413125145",
  "tx_index": 869,
  "dex": "pumpswap",
  "trader": "FUFNBqwY...",
  "pool": "ANXLno...",
  "input_amount_decimal": "0.006754698",
  "output_amount_decimal": "7857.936215",
  "input_mint": "So111...112",
  "output_mint": "2kVteX5...pump",
  "net_sol": -0.008924836
}
```

Optional fields (may be absent on some DEXs): `Boolean direction`, `Double netSol`, `Boolean isAtomic`. Use boxed types so Jackson can deserialize missing fields as `null`.

Full schema reference: [`docs/schemas.md#swap`](../../../docs/schemas.md#swap)

## Quickstart

```bash
# 1. No separate install step — mvn handles it
#    (protoc-plugin generates stubs at compile time)

# 2. Export your NoLimitNodes API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
mvn -q compile exec:java
```

**Sample output:**
```
→ subscribing to prod.rpc.solana.program.swaps-partitionless
slot=413131445  dex=meteora_damm  trader=2TMHkMR1..  in=1.262734938  out=734156.346709  net_sol=-1.262739938
slot=413131445  dex=meteora_damm  trader=ADsCtZmm..  in=6.414974306  out=13040045.297774  net_sol=-6.414984306
```

> Don't have a key yet? Grab one free at [nolimitnodes.com](https://nolimitnodes.com).

## How it works

- `pom.xml` configures `protobuf-maven-plugin` to compile `stream_service.proto` into Java + gRPC stubs during `compile`.
- Builds a `ManagedChannel` with `ManagedChannelBuilder.forAddress(host, 443).useTransportSecurity()`.
- A `ClientInterceptor` attaches the API key as `x-api-key` metadata.
- `blockingStub.subscribe(SubscribeRequest...)` returns an `Iterator<SubscribeResponse>`.
- Uses Jackson to parse each `Payload` `ByteString` into a `Swap` POJO with boxed-type optional fields.

See [`src/main/java/com/nln/reference/SwapsPartitionless.java`](./src/main/java/com/nln/reference/SwapsPartitionless.java) for the full source (~120 lines).

## Adapting this example

Common tweaks:

- **Filter in-stream** — only large sells:
  ```java
  if (s.netSol != null && s.netSol < -10.0) handle(s);
  ```
  Or filter by DEX: `if ("raydium_clmm".equals(s.dex)) ...`
- **Reconnect on disconnect** — wrap the iterator loop in a `while (true)` that catches `StatusRuntimeException` and sleeps with exponential backoff. `Status.UNAUTHENTICATED` is terminal.
- **Multiple topics** — reuse the same `ManagedChannel` and submit one task per topic to an `ExecutorService`. Your API key supports multiple concurrent streams up to your plan tier.

## Production considerations

- **Backpressure** — 10+/s is fine for the blocking iterator if your handler is fast. For complex work, push onto a bounded `LinkedBlockingQueue` + worker threads, or use the non-blocking stub with `StreamObserver` and `request(n)` demand control.
- **Optional fields** — use boxed types (`Boolean`, `Double`) so Jackson deserializes missing keys as `null`. Annotate the POJO with `@JsonIgnoreProperties(ignoreUnknown = true)`.
- **TLS / certs** — `useTransportSecurity()` uses the JVM's default truststore (`cacerts`).
- **Error handling** — gRPC surfaces failures as `StatusRuntimeException`; inspect `getStatus().getCode()`. Clean shutdown via `channel.shutdownNow()` in a JVM shutdown hook.
- **Rate limits** — see your plan at [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [Python](../../python/swaps_partitionless/) | [JS](../../javascript/swaps_partitionless/) | [TS](../../typescript/swaps_partitionless/) | [Rust](../../rust/swaps_partitionless/) | [Go](../../go/swaps_partitionless/) | [C#](../../csharp/swaps_partitionless/) | Java |
|---|---|---|---|---|---|---|
| View → | View → | View → | View → | View → | View → | ✓ (you are here) |

Other system topics:
- [Confirmed Blocks](../blocks_confirmed/) — one event per slot
- [Transfers](../transfers/) — every SOL + SPL transfer network-wide

Prefer a single-DEX, partitioned stream? See the sibling programs: [pumpfun](../../../pumpfun/), [pumpswap](../../../pumpswap/), [raydium](../../../raydium/), [orca](../../../orca/), [meteora](../../../meteora/).

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
