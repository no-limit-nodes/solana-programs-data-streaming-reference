# Transfers — Java

> Stream every native SOL and SPL token transfer across the entire Solana network, using NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Java-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.system.transfers` — every SOL and SPL token transfer network-wide. Volume is high: thousands of events per second at peak.

**Sample event:**
```json
{
  "signature": "5X1kRWv...",
  "tx_index": "1034",
  "slot": "412708443",
  "from_wallet": "H8wcjKfQc...",
  "to_wallet": "862wYuE...",
  "amount": "247727",
  "token_address": "So11111...1112",
  "instruction_index": 15
}
```

Full schema reference: [`docs/schemas.md#transferentry`](../../../docs/schemas.md#transferentry)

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
→ subscribing to prod.rpc.solana.system.transfers
slot=412837419  from=91yxXBrB..  to=D95hqxuP..  amount=253421410  mint=Dv3C2dxq..
slot=412837419  from=5jFQZMKR..  to=D95hqxuP..  amount=223629258  mint=Dv3C2dxq..
slot=412837419  from=AZ62Wm5b..  to=FsvkkTWJ..  amount=8248351  mint=solana..
slot=412837419  from=H1M9nKXU..  to=FsvkkTWJ..  amount=7958912  mint=solana..
```

> Don't have a key yet? Grab one free at [nolimitnodes.com](https://nolimitnodes.com).

## How it works

- `pom.xml` configures `protobuf-maven-plugin` to compile `stream_service.proto` into Java + gRPC stubs during `compile`.
- Builds a `ManagedChannel` with `ManagedChannelBuilder.forAddress(host, 443).useTransportSecurity()`.
- A `ClientInterceptor` attaches the API key as `x-api-key` metadata on every call.
- `blockingStub.subscribe(SubscribeRequest...)` returns an `Iterator<SubscribeResponse>`.
- Uses Jackson to parse each `Payload` `ByteString` into a `TransferEntry` POJO.

See [`src/main/java/com/nln/reference/Transfers.java`](./src/main/java/com/nln/reference/Transfers.java) for the full source (~110 lines).

## Adapting this example

Common tweaks:

- **Filter in-stream** — watch a set of wallets, or ignore dust:
  ```java
  Set<String> watch = Set.of("H8wcjKfQc...", "862wYuE...");
  if (watch.contains(t.fromWallet) || watch.contains(t.toWallet)) handle(t);
  ```
- **Reconnect on disconnect** — wrap the iterator loop in a `while (true)` that catches `StatusRuntimeException` and sleeps with exponential backoff. `Status.UNAUTHENTICATED` is terminal.
- **Multiple topics** — reuse the same `ManagedChannel` and submit one task per topic to an `ExecutorService`. Your API key supports multiple concurrent streams up to your plan tier.

## Production considerations

- **Backpressure** — transfers is **high-volume** (thousands/s). The blocking iterator is fine if your handler is fast; push slow work onto a bounded `LinkedBlockingQueue` + worker threads. For heavy topics, prefer the non-blocking stub with a `StreamObserver` and call `request(n)` to control demand.
- **TLS / certs** — `useTransportSecurity()` uses the JVM's default truststore (`cacerts`).
- **Error handling** — gRPC surfaces failures as `StatusRuntimeException`; inspect `getStatus().getCode()`. Clean shutdown: call `channel.shutdownNow()` from a JVM shutdown hook.
- **Rate limits** — see your plan at [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [Python](../../python/transfers/) | [JS](../../javascript/transfers/) | [TS](../../typescript/transfers/) | [Rust](../../rust/transfers/) | [Go](../../go/transfers/) | [C#](../../csharp/transfers/) | Java |
|---|---|---|---|---|---|---|
| View → | View → | View → | View → | View → | View → | ✓ (you are here) |

Other system topics:
- [Confirmed Blocks](../blocks_confirmed/) — one event per slot
- [Swaps (partitionless firehose)](../swaps_partitionless/) — every DEX trade in one stream

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
