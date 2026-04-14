# Confirmed Blocks — Java

> Stream one event per Solana slot with slot number and transaction count, using NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Java-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.system.blocks-confirmed` — one message per confirmed Solana slot, ~2-3 per second.

**Sample event:**
```json
{"slot": "413130534", "tx_count": "1101"}
```

Full schema reference: [`docs/schemas.md#block`](../../../docs/schemas.md#block)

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
→ subscribing to prod.rpc.solana.system.blocks-confirmed
slot= 413130534  txs= 1101  ts=1776156614554  offset=9577432
slot= 413130535  txs= 1264  ts=1776156614875  offset=9577433
slot= 413130536  txs= 1157  ts=1776156615348  offset=9577434
```

> Don't have a key yet? Grab one free at [nolimitnodes.com](https://nolimitnodes.com).

## How it works

- `pom.xml` configures `protobuf-maven-plugin` to compile `stream_service.proto` into Java + gRPC stubs during `compile`.
- Builds a `ManagedChannel` with `ManagedChannelBuilder.forAddress(host, 443).useTransportSecurity()`.
- Attaches the API key via a `ClientInterceptor` that adds `x-api-key` to outgoing headers.
- Calls `blockingStub.subscribe(SubscribeRequest.newBuilder().setTopic(topic).setFormat(JSON).build())` which returns a blocking `Iterator<SubscribeResponse>`.
- Uses Jackson (or `com.google.gson`) to parse each `Payload` `ByteString` into a `Block` POJO.

See [`src/main/java/com/nln/reference/BlocksConfirmed.java`](./src/main/java/com/nln/reference/BlocksConfirmed.java) for the full source (~110 lines).

## Adapting this example

Common tweaks:

- **Filter in-stream** — only process busy blocks:
  ```java
  if (Integer.parseInt(block.txCount) >= 2000) handle(block);
  ```
- **Reconnect on disconnect** — wrap the iterator loop in a `while (true)` that catches `StatusRuntimeException` and sleeps with exponential backoff. Treat `Status.UNAUTHENTICATED` as terminal.
- **Multiple topics** — reuse the same `ManagedChannel` and submit one task per topic to an `ExecutorService`. Your API key supports multiple concurrent streams up to your plan tier.

## Production considerations

- **Backpressure** — the `BlockingStub`'s `Iterator` blocks the calling thread. Push slow downstream work onto a bounded `LinkedBlockingQueue` + worker threads. For heavy topics consider the non-blocking stub with a `StreamObserver`.
- **TLS / certs** — `useTransportSecurity()` uses the JVM's default truststore (`cacerts`). No extra config on standard JDK installs.
- **Error handling** — gRPC surfaces failures as `StatusRuntimeException`; call `getStatus().getCode()` for `UNAUTHENTICATED`, `UNAVAILABLE`, `CANCELLED`. Clean shutdown: call `channel.shutdownNow()` from a JVM shutdown hook.
- **Rate limits** — see your plan at [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [Python](../../python/blocks_confirmed/) | [JS](../../javascript/blocks_confirmed/) | [TS](../../typescript/blocks_confirmed/) | [Rust](../../rust/blocks_confirmed/) | [Go](../../go/blocks_confirmed/) | [C#](../../csharp/blocks_confirmed/) | Java |
|---|---|---|---|---|---|---|
| View → | View → | View → | View → | View → | View → | ✓ (you are here) |

Other system topics:
- [Transfers](../transfers/) — every SOL + SPL transfer network-wide
- [Swaps (partitionless firehose)](../swaps_partitionless/) — every DEX trade in one stream

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
