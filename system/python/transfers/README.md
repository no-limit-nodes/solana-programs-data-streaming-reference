# Transfers — Python

> Stream every native SOL and SPL token transfer across the entire Solana network, using NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Python-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.system.transfers` — every SOL and SPL token transfer network-wide. Volume is high: thousands of events per second at peak.

**Sample event:**
```json
{
  "signature": "5X1kRWv...",
  "tx_index": "1034",
  "slot": "412708443",
  "from_wallet": "H8wcjKfQc...",
  "to_wallet": "862wYuE...",
  "amount": "247727",
  "token_address": "So11111...1112",
  "instruction_index": 15
}
```

Full schema reference: [`docs/schemas.md#transferentry`](../../../docs/schemas.md#transferentry)

## Quickstart

```bash
# 1. Install dependencies
pip install grpcio grpcio-tools

# 2. Export your NoLimitNodes API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
python3 transfers.py
```

**Sample output:**
```
→ subscribing to prod.rpc.solana.system.transfers
slot=412837419  from=91yxXBrB..  to=D95hqxuP..  amount=253421410  mint=Dv3C2dxq..
slot=412837419  from=5jFQZMKR..  to=D95hqxuP..  amount=223629258  mint=Dv3C2dxq..
slot=412837419  from=AZ62Wm5b..  to=FsvkkTWJ..  amount=8248351  mint=solana..
slot=412837419  from=H1M9nKXU..  to=FsvkkTWJ..  amount=7958912  mint=solana..
```

> Don't have a key yet? Grab one free at [nolimitnodes.com](https://nolimitnodes.com).

## How it works

- Opens a TLS gRPC channel to `stream-1.nln.clr3.org:443`.
- Sends the API key as `x-api-key` call metadata on every RPC.
- Compiles a minimal `StreamService` proto at startup (no checked-in stubs).
- Calls `Subscribe(topic=...)` and iterates server-streamed `SubscribeResponse` messages.
- Each `payload` is UTF-8 JSON — `json.loads` into a dict, then project the fields you care about.

See [`transfers.py`](./transfers.py) for the full source (~100 lines).

## Adapting this example

Common tweaks:

- **Filter in-stream** — watch one wallet, or ignore dust:
  ```python
  WATCH = {"H8wcjKfQc...", "862wYuE..."}
  if t["from_wallet"] in WATCH or t["to_wallet"] in WATCH:
      handle(t)
  if int(t["amount"]) < 1_000_000:   # ignore dust
      continue
  ```
- **Reconnect on disconnect** — wrap the `for msg in stub.Subscribe(...)` loop in a `while True` with `time.sleep(backoff)` after `grpc.RpcError`. Double on each failure, cap at ~30s.
- **Multiple topics** — keep one `secure_channel`, call `stub.Subscribe(...)` once per topic, fan the iterators out onto threads or asyncio tasks. Your API key supports multiple concurrent streams up to your plan tier.

## Production considerations

- **Backpressure** — the transfers topic is **high-volume** (thousands/s). Don't do synchronous I/O in the `for` loop. Push events onto a `queue.Queue` or `asyncio.Queue` and consume from a worker pool. With `grpc.aio` you can `async for msg in stub.Subscribe(...)` and `await` downstream calls directly.
- **TLS / certs** — `grpc.ssl_channel_credentials()` uses gRPC's bundled CA roots.
- **Error handling** — catch `grpc.RpcError`; inspect `.code()` for `UNAUTHENTICATED` (bad key), `UNAVAILABLE` (transient), `CANCELLED` (clean shutdown).
- **Rate limits** — see your plan at [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| Python | [JS](../../javascript/transfers/) | [TS](../../typescript/transfers/) | [Rust](../../rust/transfers/) | [Go](../../go/transfers/) | [C#](../../csharp/transfers/) | [Java](../../java/transfers/) |
|---|---|---|---|---|---|---|
| ✓ (you are here) | View → | View → | View → | View → | View → | View → |

Other system topics:
- [Confirmed Blocks](../blocks_confirmed/) — one event per slot
- [Swaps (partitionless firehose)](../swaps_partitionless/) — every DEX trade in one stream

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
