# PumpFun Graduate — Java

> Stream PumpFun graduations (bonding curve -> AMM pool migrations) in real time via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Java-blue)]()
[![Runtime](https://img.shields.io/badge/runtime-grpc--java-brightgreen)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.graduate` — one `GraduateEvent` each time a token fills its bonding curve and migrates liquidity to an AMM pool. Low volume (~1-5/min).

**Sample event:**
```json
{
  "signature": "2KC4WvYu...",
  "slot": "413125125",
  "tx_index": 563,
  "user": "9C4nRvh...",
  "mint": "8NU1NGvb...pump",
  "mint_amount": "206900000000000",
  "sol_amount": "84990359081",
  "pool_migration_fee": "15000001",
  "bonding_curve": "8W7Dc26w...",
  "timestamp": "1776154480",
  "pool": "rEkeVSg4s..."
}
```

Full schema: [`docs/schemas.md#graduateevent`](../../../docs/schemas.md#graduateevent)

## Quickstart

```bash
# 1. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 2. Run
mvn -q compile exec:java
```

**Sample output:**
```text
-> subscribing to prod.rpc.solana.pumpfun.graduate
slot=413128440  mint=8NU1NGvb..  pool=rEkeVSg4..  sol=84990359081
slot=413129117  mint=7kFmQxRu..  pool=5aZt1KkT..  sol=85001238410
```

<!-- no live sample captured this run; values from schema reference -->

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- `grpc-java` + `TlsChannelCredentials.create()`.
- Jackson `ObjectMapper.readTree(...)` with `.path(...).asText("")` for defensive reads.
- `x-api-key` via `MetadataUtils.newAttachHeadersInterceptor(...)`.
- Blocking iterator; shutdown hook on `channel.shutdownNow()`.

See [`src/main/java/com/nln/reference/Graduate.java`](src/main/java/com/nln/reference/Graduate.java) for the full source.

## Adapting this example

- **Filter on graduation size.**
  ```java
  long sol = Long.parseLong(ev.path("sol_amount").asText("0"));
  if (sol < 90_000_000_000L) continue;
  ```
- **Fire a webhook.** At 1-5/min, a synchronous `HttpClient.send(...)` inside the loop is fine.
- **Chain with AMM swaps.** Use the `pool` field to spawn a new subscription on PumpSwap / Raydium for the freshly-migrated pool.
- **Reconnect on disconnect.** Loop with exponential backoff; the service always resumes from current.

## Production considerations

- **Backpressure.** Very low event rate; not a concern. Don't block in the iterator for anything heavy just to stay clean.
- **Optional fields.** Core fields usually present; `.path(...).asText("")` / `.asLong(0L)` handle anomalies.
- **Error handling.** `StatusRuntimeException` wraps server-side errors. Retry on `UNAVAILABLE`, ignore `CANCELLED` on shutdown.
- **Rate limits.** Free tier is plenty. See [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/graduate/) | [View](../../javascript/graduate/) | [View](../../typescript/graduate/) | [View](../../rust/graduate/) | [View](../../go/graduate/) | [View](../../csharp/graduate/) | you are here |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Trade](../../trade/) — bonding-curve buys/sells
- [Transaction](../../transaction/) — raw tx metadata
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
