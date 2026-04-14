# PumpFun Transaction — C# (.NET)

> Stream raw PumpFun transaction metadata (compute budget, signer, instruction counts) for custom decoders via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-C%23-blue)]()
[![Runtime](https://img.shields.io/badge/runtime-.NET-512BD4)]()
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
dotnet run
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

- `Grpc.Net.Client` + `System.Text.Json`; stubs via `<Protobuf>`.
- `x-api-key` sent as metadata header.
- `TxEvent` record wraps every field in a nullable reference / nullable value type since all fields are optional on the wire.
- Helpers render missing fields as `-` in the log line.
- `CancellationTokenSource` wired to `Console.CancelKeyPress`.

See [`Program.cs`](Program.cs) for the full source.

## Adapting this example

- **Cheap filter before decode.** Skip txs with small CU limits or the wrong `first_signer` before you pay for a `getTransaction` + Anchor decode.
- **Fee analytics.** Histogram `priority_fee` / `compute_unit_price` by slot; parse strings with `ulong.TryParse`.
- **Save to Kafka / DB.** Bounded `Channel<TxEvent>` + writer tasks. Gives natural backpressure.
- **Reconnect on disconnect.** Loop with exponential backoff; the service always resumes from current.

## Production considerations

- **Backpressure.** High volume. `await foreach ... ReadAllAsync(token)` is pull-based, so slow consumers throttle naturally via gRPC flow control. Don't `.Wait()` or do blocking IO inside the loop.
- **Optional fields.** **All fields are optional.** Use `string?`, `ulong?`, `bool?` on every field. Guard every access.
- **Error handling.** Catch `RpcException`. Retry on `StatusCode.Unavailable`, back off on `ResourceExhausted`, ignore `Cancelled` on shutdown.
- **Rate limits.** Highest-volume PumpFun stream. Production use typically needs paid tier — see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| [View](../../python/transaction/) | [View](../../javascript/transaction/) | [View](../../typescript/transaction/) | [View](../../rust/transaction/) | [View](../../go/transaction/) | you are here | [View](../../java/transaction/) |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Trade](../../trade/) — bonding-curve buys/sells
- [Graduate](../../graduate/) — AMM migrations
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
