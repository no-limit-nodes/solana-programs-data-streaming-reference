# PumpFun Transaction — Java

> Stream raw PumpFun transaction metadata (compute budget, signer, instruction counts) for custom decoders via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Java-blue)]()
[![Runtime](https://img.shields.io/badge/runtime-grpc--java-brightgreen)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.transaction` — one `PumpfunTransaction` per on-chain tx touching the PumpFun program. Volume is 100+ events/second. **Every field is optional** — pair with your own instruction decoder.

**Sample event:**
```json
{
  "signature": "2yB1YyV2...",
  "slot": "412221650",
  "tx_index": 1135,
  "first_signer": "DwQB2B5x...",
  "num_signers": 1,
  "compute_unit_limit": "300000",
  "compute_unit_price": "0",
  "priority_fee": "0",
  "is_inner_instruction": true,
  "ix_count": 3,
  "iix_count": 10,
  "unique_programs": "..."
}
```

Full schema: [`docs/schemas.md#pumpfuntransaction`](../../../docs/schemas.md#pumpfuntransaction)

## Quickstart

```bash
# 1. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 2. Run
mvn -q compile exec:java
```

**Sample output:**
```text
-> subscribing to prod.rpc.solana.pumpfun.transaction
slot=413130695  sig=4hDaqLqXcXZY..  signer=C7HxZfXE..  ixs=5/3   cu_limit=78000
slot=413130695  sig=2jP6RfmbtuTP..  signer=s7epdqiF..  ixs=4/6   cu_limit=120000
slot=413130695  sig=4XRDZHhypdX8..  signer=BASiC2AX..  ixs=6/4   cu_limit=240000
slot=413130696  sig=4TPQ4rfDmtb2..  signer=6D2YZukV..  ixs=5/14  cu_limit=150000
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- `grpc-java` + `TlsChannelCredentials.create()`.
- Jackson `JsonNode` reads — `JsonNode.path(name).isMissingNode()` is the idiomatic "is this field present?" check since every field on this stream is optional.
- Helpers render missing fields as `-` in the log line.
- `x-api-key` via `MetadataUtils.newAttachHeadersInterceptor(...)`.
- Blocking iterator; shutdown hook on `channel.shutdownNow()`.

See [`src/main/java/com/nln/reference/Transaction.java`](src/main/java/com/nln/reference/Transaction.java) for the full source.

## Adapting this example

- **Cheap filter before decode.** Skip txs with a small `compute_unit_limit` or unwanted `first_signer` before paying for `getTransaction` + Anchor decode.
- **Fee analytics.** Histogram `priority_fee` and `compute_unit_price` by slot — parse with `Long.parseLong(ev.path(...).asText("0"))`.
- **Save to Kafka / DB.** Offload writes to a `ThreadPoolExecutor` with a bounded queue. Blocking `offer(..., timeout)` gives backpressure.
- **Reconnect on disconnect.** Loop with exponential backoff; the service always resumes from current.

## Production considerations

- **Backpressure.** High volume. The blocking iterator makes backpressure trivial *if* you offload. Do not hold the `while (it.hasNext())` thread for more than a few ms.
- **Optional fields.** **All fields are optional.** `.path(name)` + `.asText("")` / `.asLong(0L)` — never assume presence.
- **Error handling.** `StatusRuntimeException` wraps server errors. Retry on `UNAVAILABLE`, back off on `RESOURCE_EXHAUSTED`, ignore `CANCELLED` on shutdown.
- **Rate limits.** Highest-volume PumpFun stream. Production use typically needs paid tier — see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/transaction/) | [View](../../javascript/transaction/) | [View](../../typescript/transaction/) | [View](../../rust/transaction/) | [View](../../go/transaction/) | [View](../../csharp/transaction/) | you are here |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Trade](../../trade/) — bonding-curve buys/sells
- [Graduate](../../graduate/) — AMM migrations
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
