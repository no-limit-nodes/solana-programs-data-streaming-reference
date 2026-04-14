# PumpFun Graduate — Python

> Stream PumpFun graduations (bonding curve -> AMM pool migrations) in real time via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Python-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.rpc.solana.pumpfun.graduate` — one `GraduateEvent` every time a PumpFun token fills its bonding curve and migrates liquidity to an AMM pool. Low volume (~1-5/min), very high signal.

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
# 1. Install
pip install grpcio grpcio-tools

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
python3 graduate.py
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

- Opens a TLS gRPC channel to `stream-1.nln.clr3.org:443`.
- Attaches `x-api-key` as call metadata.
- Compiles the service definition with `grpc_tools.protoc` at startup.
- Iterates the server stream and decodes each `payload` as UTF-8 JSON.
- Prints one line per graduation; `Ctrl+C` exits cleanly.

See [`graduate.py`](graduate.py) for the full source.

## Adapting this example

- **Filter on graduation size.** Only care about well-capitalized migrations?
  ```python
  if int(ev.get("sol_amount", 0)) < 90_000_000_000:  # >= 90 SOL at graduation
      continue
  ```
- **Fire a webhook / alert.** One graduation per couple of minutes is a perfect trigger for Slack/Discord bots — wrap each event in an HTTP POST.
- **Chain with swaps.** Use `pool` from the graduation event to immediately subscribe to pool-level swap streams (PumpSwap / Raydium) for the newly-migrated token.
- **Reconnect on disconnect.** Exponential backoff; the service always resumes from current.

## Production considerations

- **Backpressure.** At ~1-5 events/min, backpressure is a non-issue. Still, the iterator is blocking — don't hold it while doing long synchronous work.
- **Optional fields.** All core fields are typically present on `GraduateEvent`. Use `ev.get(...)` defensively anyway.
- **Error handling.** Catch `grpc.RpcError`; retry on `UNAVAILABLE`. `CANCELLED` is expected on `Ctrl+C`.
- **Rate limits.** Graduation volume is low; free tier is plenty. See [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| you are here | [View](../../javascript/graduate/) | [View](../../typescript/graduate/) | [View](../../rust/graduate/) | [View](../../go/graduate/) | [View](../../csharp/graduate/) | [View](../../java/graduate/) |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Trade](../../trade/) — bonding-curve buys/sells
- [Transaction](../../transaction/) — raw tx metadata
- [Swaps (normalized)](../../swaps/) — via the unified `Swap` pipeline

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
