# PumpFun Trade — Java

> Stream every PumpFun bonding-curve buy and sell in real time via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Java-blue)]()
[![Runtime](https://img.shields.io/badge/runtime-grpc--java-brightgreen)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.trade` — one `TradeEntry` per curve buy/sell. Volume is ~50-100 events/second.

**Sample event:**
```json
{
  "signature": "CmJ9asPr...",
  "mint": "HEXKjnmY...pump",
  "sol_amount": "390007272",
  "token_amount": "10756340646952",
  "user": "97jv9pj...",
  "virtual_sol_reserves": "33969226759",
  "virtual_token_reserves": "947622394775434",
  "fee": "3705070",
  "ix_name": "sell",
  "slot": "413125099"
}
```

`ix_name` may be absent on older events.

Full schema: [`docs/schemas.md#tradeentry`](../../../docs/schemas.md#tradeentry)

## Quickstart

```bash
# 1. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 2. Run
mvn -q compile exec:java
```

**Sample output:**
```text
-> subscribing to prod.rpc.solana.pumpfun.trade
slot=413130454  mint=Ein9bEvM..  user=55xhd5R2..  sol=462892715   tok=3290807482611    side=buy_exact_sol_in
slot=413130454  mint=HpcqkM5p..  user=HK3J9zTF..  sol=1145203228  tok=17021307054487   side=sell
slot=413130455  mint=2Usa8igY..  user=BwWK17cb..  sol=648654900   tok=15643387923546   side=buy
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- `grpc-java` client + `TlsChannelCredentials.create()` for TLS.
- `x-api-key` attached via `MetadataUtils.newAttachHeadersInterceptor(...)`.
- Jackson `ObjectMapper.readTree(...)` + `.path("ix_name").asText("-")` gives clean fallback semantics for the optional field.
- Blocking iterator over `SubscribeResponse`.
- Shutdown hook calls `channel.shutdownNow()`.

See [`src/main/java/com/nln/reference/Trade.java`](src/main/java/com/nln/reference/Trade.java) for the full source.

## Adapting this example

- **Parse amounts safely.** `sol_amount` and reserves are string-typed; use `Long.parseLong(...)` or `new BigInteger(...)` for aggregation that might overflow 63 bits.
- **Watchlist filter.**
  ```java
  Set<String> watch = Set.of("GgGz...", "HK3J...");
  if (!watch.contains(ev.path("user").asText())) continue;
  ```
- **Save to Kafka / DB.** Offload writes to a `ThreadPoolExecutor` with a bounded queue. The blocking `offer(ev, timeout)` gives you natural backpressure.
- **Reconnect on disconnect.** Wrap the iterator in `while (true)` with exponential backoff; the service always resumes from current.
- **Concurrent topics.** Reuse the `ManagedChannel`; create multiple stubs. Plan tier caps concurrent streams — see [pricing](https://nolimitnodes.com).

## Production considerations

- **Backpressure.** The blocking iterator is pull-based — don't block on slow IO inside `while (it.hasNext())`. Hand events to an executor + bounded `LinkedBlockingQueue`.
- **Optional fields.** `ix_name` may be absent — use `.asText("-")`. `creator_fee_basis_points` can be zero/absent on pre-creator-fee launches.
- **Error handling.** `StatusRuntimeException` wraps server-side errors. `Status.CANCELLED` is expected on shutdown; retry on `Status.UNAVAILABLE`.
- **Rate limits.** High-volume. Heavy workloads typically need paid tier — see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/trade/) | [View](../../javascript/trade/) | [View](../../typescript/trade/) | [View](../../rust/trade/) | [View](../../go/trade/) | [View](../../csharp/trade/) | you are here |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Graduate](../../graduate/) — AMM migrations
- [Transaction](../../transaction/) — raw tx metadata
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
