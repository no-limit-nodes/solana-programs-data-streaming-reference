# PumpFun Create — Python

> Stream new PumpFun token launches (mint, name, symbol, creator) in real time via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Python-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.create` — one `CreateEntry` per new token minted on PumpFun. Volume is ~1-5/min, bursty around promoted launches.

**Sample event:**
```json
{
  "signature": "4p2ajDW5...",
  "tx_index": "9",
  "bonding_curve": "8J5Yt9Qy5...",
  "creator": "Ggv9eQ...",
  "is_mayhem_mode": false,
  "mint": "9FYVRJAFa...pump",
  "name": "the nick Pirate",
  "real_token_reserves": "793100000000000",
  "symbol": "CAT",
  "timestamp": "1776154516",
  "token_program": "Tokenz...",
  "token_total_supply": "1000000000000000",
  "uri": "https://ipfs.io/ipfs/bafk...",
  "user": "Ggv9eQ...",
  "virtual_sol_reserves": "30000000000",
  "virtual_token_reserves": "1073000000000000",
  "slot": "413125217",
  "block_time": "1776154516"
}
```

Full schema: [`docs/schemas.md#createentry`](../../../docs/schemas.md#createentry)

## Quickstart

```bash
# 1. Install
pip install grpcio grpcio-tools

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
python3 create.py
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

- Opens a TLS gRPC channel to `stream-1.nln.clr3.org:443`.
- Attaches `x-api-key` as call metadata on the `Subscribe` RPC.
- Compiles the service definition with `grpc_tools.protoc` at startup — no separate codegen step.
- Iterates the server stream with `for msg in stub.Subscribe(...)` and decodes each `payload` as UTF-8 JSON.
- Prints one line per event; `Ctrl+C` exits cleanly via `signal.SIGINT`.

See [`create.py`](create.py) for the full source.

## Adapting this example

- **Filter client-side.** Skip low-effort launches by dropping events where `symbol` is empty or `uri` is missing:
  ```python
  if not ev.get("symbol") or not ev.get("uri"):
      continue
  ```
- **Save to disk / Kafka / DB.** The hot loop is a great fit for `queue.Queue` + a writer thread, or `asyncio.Queue` if the rest of your service is async. Decouple network from processing.
- **Reconnect on disconnect.** Wrap `stub.Subscribe(...)` in a retry loop with exponential backoff. The service always resumes from the latest offset — you never miss "current."
- **Concurrent topics.** One `grpc.secure_channel` can multiplex many `Subscribe` calls. Your plan tier caps concurrent streams — see [pricing](https://nolimitnodes.com).

## Production considerations

- **Backpressure.** The iterator is blocking; if your downstream IO (DB insert, HTTP post) is slower than the stream, you'll fall behind. Wrap it in `concurrent.futures.ThreadPoolExecutor` or `asyncio` with a bounded queue.
- **Optional fields.** `token_program` and `is_mayhem_mode` may be absent on some events — the code uses `ev.get(...)` to handle that.
- **Error handling.** Server-side cancels surface as `grpc.RpcError` with `StatusCode.CANCELLED`. Retry on `UNAVAILABLE`, back off on `RESOURCE_EXHAUSTED`.
- **Rate limits.** Free tier is generous for `create` (low volume). See [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| you are here | [View](../../javascript/create/) | [View](../../typescript/create/) | [View](../../rust/create/) | [View](../../go/create/) | [View](../../csharp/create/) | [View](../../java/create/) |

Other PumpFun streams:
- [Trade](../../trade/) — bonding-curve buys/sells
- [Graduate](../../graduate/) — AMM migrations
- [Transaction](../../transaction/) — raw tx metadata
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
