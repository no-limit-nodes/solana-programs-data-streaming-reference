# PumpSwap Swaps — Java

> Stream every decoded PumpSwap AMM swap on Solana in real time, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Java-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.pumpswap` — every decoded swap on the PumpSwap AMM program, where PumpFun tokens trade after graduation. Volume runs ~5-10 swaps/s at peak.

**Sample event:**
```json
{"signature":"...","slot":"413095415","tx_index":720,"dex":"pumpswap","trader":"AWaD63Jg8...","pool":"FxyiyAxFf...","input_amount":"7591754643","output_amount":"5874421992039","direction":true,"input_mint":"So11...112","output_mint":"DgCbAU5J...","input_amount_decimal":"7.591754643","output_amount_decimal":"5874421.992039","input_decimals":9,"output_decimals":6,"net_sol":-7.591764643}
```

Full schema: [`docs/schemas.md#swap`](../../../docs/schemas.md#swap)

## Quickstart

```bash
# 1. Install — Maven fetches grpc-java + protoc on first build. Requires JDK 17+.
# (nothing to install manually)

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
mvn -q compile exec:java
```

`protobuf-maven-plugin` codegens the client from `src/main/proto/stream_service.proto` into `target/generated-sources/`.

**Sample output:**
```
→ subscribing to prod.mat.solana.program.swaps.pumpswap
slot=413134868  dex=pumpswap  trader=J1nfq236..  in=0.118671261  out=444726.396602364  net_sol=-0.118676261
slot=413134868  dex=pumpswap  trader=7m7x3Ru5..  in=0.241352728  out=1863036.750764121 net_sol=-0.241357728
slot=413134868  dex=pumpswap  trader=7HEWgrzQ..  in=2.470355730  out=3927827.229039    net_sol=-2.50435908
slot=413134868  dex=pumpswap  trader=BidR1rCJ..  in=816943.958949 out=0.562595665      net_sol=0.564654745
slot=413134868  dex=pumpswap  trader=78dgCY4L..  in=4.251472714  out=4535698.446063    net_sol=-4.251482714
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com).

## How it works

- Opens a TLS gRPC channel to `stream-1.nln.clr3.org:443` with `Grpc.newChannelBuilder(..., TlsChannelCredentials.create())` — uses the JVM's default trust store.
- Attaches the API key via a `ClientInterceptor` from `MetadataUtils.newAttachHeadersInterceptor`, which sets `x-api-key` on every RPC.
- Calls `stub.subscribe(request)` — a **blocking** iterator that yields `SubscribeResponse` until the server closes the stream or the channel is shut down.
- Each `msg.getPayload()` is a `com.google.protobuf.ByteString` of UTF-8 JSON — parsed with Jackson's `ObjectMapper.readTree(...)` into a `JsonNode`.
- A JVM shutdown hook calls `channel.shutdownNow()`, which unblocks the iterator and exits cleanly.

See [`src/main/java/com/nln/reference/Swaps.java`](./src/main/java/com/nln/reference/Swaps.java) for the source.

## Adapting this example

- **Filter client-side** — e.g. only buys of 10 SOL or more:
  ```java
  double netSol = swap.get("net_sol").asDouble();
  if (netSol <= -10) handle(swap);
  ```
- **Track a specific pool** — `if ("FxyiyAxFf...".equals(swap.get("pool").asText())) { ... }`.
- **Compare against other DEXes** — pair with `raydium/`, `orca/`, `meteora/` streams for cross-DEX arb; join on `input_mint` / `output_mint`.
- **Reconnect on disconnect** — wrap the iterator in an outer loop; catch `StatusRuntimeException`, sleep with exponential backoff on `Status.Code.UNAVAILABLE`, cap at ~30s.

## Production considerations

- **Backpressure.** The blocking stub iterates on the calling thread — any slow downstream work blocks the stream. For PumpSwap's ~5-10/s volume, hand each `SubscribeResponse` to an `ExecutorService` (bounded `ArrayBlockingQueue` + thread pool) or switch to the async stub with a `StreamObserver` if you need fine-grained flow control.
- **Optional fields.** `direction`, `net_sol`, and `is_atomic` may be absent — use `JsonNode.path("net_sol").isMissingNode()` or pre-check with `has(...)` before calling `asDouble()`.
- **TLS.** `TlsChannelCredentials.create()` uses the JVM's trust store. Works out of the box on any modern JDK.
- **Error handling.** Catch `io.grpc.StatusRuntimeException`; inspect `e.getStatus().getCode()` for `UNAUTHENTICATED` (bad key), `UNAVAILABLE` (transient), `CANCELLED` (clean shutdown).
- **Rate limits.** Free tier is rate-limited, not feature-limited. See [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [Python](../../python/swaps/) | [JS](../../javascript/swaps/) | [TS](../../typescript/swaps/) | [Rust](../../rust/swaps/) | [Go](../../go/swaps/) | [C#](../../csharp/swaps/) | Java |
|---|---|---|---|---|---|---|
| View → | View → | View → | View → | View → | View → | ✓ (you are here) |

Related streams:
- [PumpFun bonding-curve trades](../../../pumpfun/java/trade/)
- [PumpFun graduations](../../../pumpfun/java/graduate/)
- [Raydium AMM v4 swaps](../../../raydium/java/amm_v4_swaps/)
- [Orca Whirlpool swaps](../../../orca/java/whirlpool_swaps/)
- [Meteora DLMM swaps](../../../meteora/java/dlmm_swaps/)
- [Cross-DEX swap firehose](../../../system/java/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
