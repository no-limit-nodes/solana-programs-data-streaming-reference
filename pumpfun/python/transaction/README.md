# PumpFun Transaction — Python

> Stream raw PumpFun transaction metadata (compute budget, signer, instruction counts) for custom decoders via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Python-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.transaction` — one `PumpfunTransaction` per on-chain tx that touches the PumpFun program. Volume is 100+ events/second. **Every field is optional** — the stream is designed for decoder pipelines that pull their own instruction data and only need tx-level context.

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
# 1. Install
pip install grpcio grpcio-tools

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
python3 transaction.py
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

- Opens a TLS gRPC channel to `stream-1.nln.clr3.org:443`.
- Attaches `x-api-key` as call metadata.
- Compiles the service definition with `grpc_tools.protoc` at startup.
- Iterates the server stream and decodes each `payload` as UTF-8 JSON.
- Uses an `_s(v)` helper to render optional fields as `-` when missing — since every field on `PumpfunTransaction` is optional.
- Prints one summary line per tx; `Ctrl+C` exits cleanly.

See [`transaction.py`](transaction.py) for the full source.

## Adapting this example

- **Join with signature lookups.** Pair `signature` with your own RPC call (`getTransaction`) to get full instruction data when a tx passes a cheap filter (e.g., `cu_limit >= 200000`).
- **Fee / priority-fee analytics.** Histogram `priority_fee` and `compute_unit_price` by slot to profile congestion pricing for the PumpFun program.
- **Save to disk / Kafka / DB.** At 100+ events/sec, batch writes. A bounded `queue.Queue` in front of a writer thread keeps the gRPC iterator hot.
- **Reconnect on disconnect.** Exponential backoff; the service always resumes from current.

## Production considerations

- **Backpressure.** The iterator is blocking. Wrap downstream IO in `concurrent.futures.ThreadPoolExecutor` or switch to `grpc.aio` with an `asyncio.Queue`. At this volume, any per-event blocking work >5 ms will fall behind.
- **Optional fields.** **All fields are optional.** The code uses `ev.get(...)` plus the `_s()` helper that renders `None` as `-`. Build your decoders defensively — a real production `first_signer` filter should be `ev.get("first_signer") or ""`.
- **Error handling.** Catch `grpc.RpcError`; retry on `UNAVAILABLE`, back off on `RESOURCE_EXHAUSTED`. `CANCELLED` is expected on `Ctrl+C`.
- **Rate limits.** This is the highest-volume PumpFun stream. Production use typically needs paid tier — see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| you are here | [View](../../javascript/transaction/) | [View](../../typescript/transaction/) | [View](../../rust/transaction/) | [View](../../go/transaction/) | [View](../../csharp/transaction/) | [View](../../java/transaction/) |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Trade](../../trade/) — bonding-curve buys/sells
- [Graduate](../../graduate/) — AMM migrations
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
