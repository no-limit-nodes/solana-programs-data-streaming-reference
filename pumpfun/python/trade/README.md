# PumpFun Trade — Python

> Stream every PumpFun bonding-curve buy and sell in real time via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Python-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.trade` — one `TradeEntry` per curve buy/sell. Volume is ~50-100 events/second during active trading, higher during launch waves.

**Sample event:**
```json
{
  "signature": "CmJ9asPr...",
  "tx_index": "766",
  "mint": "HEXKjnmY...pump",
  "sol_amount": "390007272",
  "token_amount": "10756340646952",
  "user": "97jv9pj...",
  "timestamp": "1776154470",
  "virtual_sol_reserves": "33969226759",
  "virtual_token_reserves": "947622394775434",
  "real_sol_reserves": "3969226759",
  "real_token_reserves": "667722394775434",
  "fee_recipient": "7VtfL8f...",
  "fee_basis_points": "95",
  "fee": "3705070",
  "creator": "EJZxhkH...",
  "creator_fee_basis_points": "30",
  "creator_fee": "1170022",
  "ix_name": "sell",
  "slot": "413125099",
  "block_time": "1776154470"
}
```

`ix_name` is `buy`, `sell`, or variants like `buy_exact_sol_in`. It may be absent on older events — handle with `.get("ix_name", "-")`.

Full schema: [`docs/schemas.md#tradeentry`](../../../docs/schemas.md#tradeentry)

## Quickstart

```bash
# 1. Install
pip install grpcio grpcio-tools

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
python3 trade.py
```

**Sample output:**
```text
-> subscribing to prod.rpc.solana.pumpfun.trade
slot=413130454  mint=Ein9bEvM..  user=55xhd5R2..  sol=462892715   tok=3290807482611    side=buy_exact_sol_in
slot=413130454  mint=HpcqkM5p..  user=HK3J9zTF..  sol=1145203228  tok=17021307054487   side=sell
slot=413130455  mint=8yXBDsnN..  user=5ktKCHDK..  sol=0           tok=16626            side=sell
slot=413130455  mint=2Usa8igY..  user=BwWK17cb..  sol=648654900   tok=15643387923546   side=buy
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- Opens a TLS gRPC channel to `stream-1.nln.clr3.org:443`.
- Attaches `x-api-key` as call metadata.
- Compiles the service definition with `grpc_tools.protoc` at startup.
- Iterates the server stream and decodes each `payload` as UTF-8 JSON.
- Prints one line per trade; `Ctrl+C` exits cleanly.

See [`trade.py`](trade.py) for the full source.

## Adapting this example

- **Filter client-side.** Watch a single wallet:
  ```python
  WATCH = {"GgGz...", "HK3J..."}
  if ev.get("user") not in WATCH:
      continue
  ```
- **Compute mark price.** Use `virtual_sol_reserves / virtual_token_reserves` (both lamports / raw tokens) — that's the curve's AMM-equivalent price the moment the trade landed.
- **Save to disk / Kafka / DB.** At 50-100 events/sec, insert via batched `executemany` or a Kafka producer with a local queue. Decouple network from processing.
- **Reconnect on disconnect.** Exponential backoff, resume on latest. The service always serves from current.
- **Concurrent topics.** One `grpc.secure_channel` can multiplex many `Subscribe` calls. Plan tier caps concurrent streams — see [pricing](https://nolimitnodes.com).

## Production considerations

- **Backpressure.** `for msg in stub.Subscribe(...)` is blocking. At full trade volume, any downstream write slower than ~10 ms per event will fall behind. Push events into a `queue.Queue(maxsize=N)` and consume from a worker pool, or move to `grpc.aio` with an `asyncio.Queue`.
- **Optional fields.** `ix_name` may be absent on older events — the code already uses `ev.get("ix_name","-")`. `creator_fee` and `creator_fee_basis_points` can be zero/absent on launches pre-creator-fee rollout.
- **Error handling.** Catch `grpc.RpcError`; retry on `UNAVAILABLE`, back off on `RESOURCE_EXHAUSTED`. `CANCELLED` is expected on `Ctrl+C`.
- **Rate limits.** `trade` is high-volume. Heavy analytics workloads usually need the paid tier — see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| you are here | [View](../../javascript/trade/) | [View](../../typescript/trade/) | [View](../../rust/trade/) | [View](../../go/trade/) | [View](../../csharp/trade/) | [View](../../java/trade/) |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Graduate](../../graduate/) — AMM migrations
- [Transaction](../../transaction/) — raw tx metadata
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
