# PumpFun Create — Java

> Stream new PumpFun token launches (mint, name, symbol, creator) in real time via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Java-blue)]()
[![Runtime](https://img.shields.io/badge/runtime-grpc--java-brightgreen)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.create` — one `CreateEntry` per new token minted on PumpFun. Volume is ~1-5/min.

**Sample event:**
```json
{
  "signature": "4p2ajDW5...",
  "bonding_curve": "8J5Yt9Qy5...",
  "creator": "Ggv9eQ...",
  "mint": "9FYVRJAFa...pump",
  "name": "the nick Pirate",
  "symbol": "CAT",
  "uri": "https://ipfs.io/ipfs/bafk...",
  "slot": "413125217",
  "block_time": "1776154516"
}
```

Full schema: [`docs/schemas.md#createentry`](../../../docs/schemas.md#createentry)

## Quickstart

```bash
# 1. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 2. Run (compiles + executes; Maven fetches deps on first run)
mvn -q compile exec:java
```

**Sample output:**
```text
-> subscribing to prod.rpc.solana.pumpfun.create
slot=413130253  name=WE ALL EAT       symbol=LASTSUPPER  mint=gD3yeiki..  creator=AUZdBz58..
slot=413130261  name=UnstoppableLeak  symbol=unstopleak  mint=EBiPM8E6..  creator=9m8UjuXJ..
slot=413130266  name=crypto x         symbol= b          mint=6w8depGV..  creator=Fun8omY5..
slot=413130276  name=PATCHED METHOD   symbol=METHOD      mint=cfBE9Z5D..  creator=5ZDoj84t..
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- `grpc-java` client; `io.grpc.TlsChannelCredentials.create()` for TLS.
- `protobuf-maven-plugin` generates stubs into `target/generated-sources/...` — no manual codegen.
- `x-api-key` attached with `MetadataUtils.newAttachHeadersInterceptor(...)`.
- JSON parsed with Jackson `ObjectMapper.readTree(...)` + `JsonNode.path(...)` for null-tolerant field access.
- Blocking iterator: `stub.subscribe(request)` returns `Iterator<SubscribeResponse>`.
- Shutdown hook calls `channel.shutdownNow()` for a clean exit.

See [`src/main/java/com/nln/reference/Create.java`](src/main/java/com/nln/reference/Create.java) for the full source.

## Adapting this example

- **Typed POJOs.** Swap the `JsonNode` reads for a Jackson-annotated `CreateEvent` class if you want compile-time safety:
  ```java
  CreateEvent ev = json.readValue(msg.getPayload().toByteArray(), CreateEvent.class);
  ```
- **Filter client-side.**
  ```java
  if (ev.path("symbol").asText("").isEmpty()) continue;
  ```
- **Save to Kafka / DB.** Offload writes to a `ThreadPoolExecutor` with a bounded `LinkedBlockingQueue` — blocking `offer()` gives backpressure.
- **Reconnect on disconnect.** Wrap the iterator in a `while (true)` with exponential backoff; the service always resumes from current.
- **Concurrent topics.** Reuse the `ManagedChannel`; create multiple blocking stubs. Plan tier caps concurrent streams — see [pricing](https://nolimitnodes.com).

## Production considerations

- **Backpressure.** The blocking iterator lets you pace consumption naturally. If downstream IO is slow, offload to an executor + bounded queue; otherwise `hasNext()` will simply block.
- **Optional fields.** Jackson's `.path()` returns `MissingNode` when absent — pair with `.asText("")` or `.asLong(0L)` for defaults.
- **Error handling.** Server cancels / timeouts surface as `StatusRuntimeException`. Shut down via `channel.shutdownNow()`.
- **Rate limits.** Free tier is plenty for `create`. See [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/create/) | [View](../../javascript/create/) | [View](../../typescript/create/) | [View](../../rust/create/) | [View](../../go/create/) | [View](../../csharp/create/) | you are here |

Other PumpFun streams:
- [Trade](../../trade/) — bonding-curve buys/sells
- [Graduate](../../graduate/) — AMM migrations
- [Transaction](../../transaction/) — raw tx metadata
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
