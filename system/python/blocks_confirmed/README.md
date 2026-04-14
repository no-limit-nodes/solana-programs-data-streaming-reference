# Confirmed Blocks — Python

> Stream one event per Solana slot with slot number and transaction count, using NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Python-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.system.blocks-confirmed` — one message per confirmed Solana slot, ~2-3 per second.

**Sample event:**
```json
{"slot": "413130534", "tx_count": "1101"}
```

Full schema reference: [`docs/schemas.md#block`](../../../docs/schemas.md#block)

## Quickstart

```bash
# 1. Install dependencies
pip install grpcio grpcio-tools

# 2. Export your NoLimitNodes API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
python3 blocks_confirmed.py
```

**Sample output:**
```
→ subscribing to prod.rpc.solana.system.blocks-confirmed
slot= 413130534  txs= 1101  ts=1776156614554  offset=9577432
slot= 413130535  txs= 1264  ts=1776156614875  offset=9577433
slot= 413130536  txs= 1157  ts=1776156615348  offset=9577434
```

> Don't have a key yet? Grab one free at [nolimitnodes.com](https://nolimitnodes.com).

## How it works

- Opens a TLS gRPC channel to `stream-1.nln.clr3.org:443`.
- Sends the API key as `x-api-key` call metadata on every RPC.
- Compiles a minimal `StreamService` proto at startup (no checked-in stubs).
- Calls `Subscribe(topic=...)` and iterates server-streamed `SubscribeResponse` messages.
- Each `payload` is UTF-8 JSON — `json.loads` straight into a dict, then print.

See [`blocks_confirmed.py`](./blocks_confirmed.py) for the full source (~100 lines).

## Adapting this example

Common tweaks:

- **Filter in-stream** — only process busy blocks:
  ```python
  if int(block["tx_count"]) >= 2000:
      handle(block)
  ```
- **Reconnect on disconnect** — wrap the `for msg in stub.Subscribe(...)` loop in a `while True` with `time.sleep(backoff)` after `grpc.RpcError`. Double the backoff on each failure, cap at ~30s.
- **Multiple topics** — keep one `secure_channel`, call `stub.Subscribe(...)` once per topic, and fan the iterators out onto threads or asyncio tasks. Your API key supports multiple concurrent streams up to your plan tier.

## Production considerations

- **Backpressure** — `for msg in stub.Subscribe(...)` blocks the calling thread. For `blocks_confirmed` (~3/s) this is fine inline, but push any slow downstream work (DB writes, HTTP calls) onto `concurrent.futures.ThreadPoolExecutor` or swap to the `grpc.aio` async stub.
- **TLS / certs** — `grpc.ssl_channel_credentials()` with no args uses the system trust store via gRPC's bundled CA roots. Works on Linux, macOS, and Windows without config.
- **Error handling** — catch `grpc.RpcError`; inspect `.code()` for `UNAUTHENTICATED` (bad key), `UNAVAILABLE` (transient), `CANCELLED` (clean shutdown).
- **Rate limits** — the free tier is rate-limited, not feature-limited. See your plan at [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| Python | [JS](../../javascript/blocks_confirmed/) | [TS](../../typescript/blocks_confirmed/) | [Rust](../../rust/blocks_confirmed/) | [Go](../../go/blocks_confirmed/) | [C#](../../csharp/blocks_confirmed/) | [Java](../../java/blocks_confirmed/) |
|---|---|---|---|---|---|---|
| ✓ (you are here) | View → | View → | View → | View → | View → | View → |

Other system topics:
- [Transfers](../transfers/) — every SOL + SPL transfer network-wide
- [Swaps (partitionless firehose)](../swaps_partitionless/) — every DEX trade in one stream

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
