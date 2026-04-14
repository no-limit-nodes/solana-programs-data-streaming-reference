# PumpFun Swaps (normalized) — Python

> Stream PumpFun curve trades as unified `Swap` events — same shape as Raydium, Orca, Meteora, and PumpSwap. One normalizer for all DEXes.

[![Language](https://img.shields.io/badge/language-Python-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.pumpfun` — PumpFun curve trades reshaped into the standard `Swap` envelope used across this repo. High volume.

**Sample event:**
```json
{
  "signature": "5nYZg...",
  "slot": "413134509",
  "tx_index": 88,
  "dex": "pumpfun",
  "trader": "8gQGv878...",
  "pool": "8J5Yt9Qy5...",
  "input_mint": "HEXKjnmY...pump",
  "output_mint": "So11111111111111111111111111111111111111112",
  "input_amount": "2035882648929",
  "output_amount": "98643439",
  "input_amount_decimal": "2035882.648929",
  "output_amount_decimal": "0.098643439",
  "input_decimals": 6,
  "output_decimals": 9,
  "direction": "sell",
  "net_sol": 0.097305395,
  "is_atomic": false
}
```

`direction`, `net_sol`, and `is_atomic` are optional.

Full schema: [`docs/schemas.md#swap`](../../../docs/schemas.md#swap)

## Quickstart

```bash
# 1. Install
pip install grpcio grpcio-tools

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
python3 swaps.py
```

**Sample output:**
```text
-> subscribing to prod.mat.solana.program.swaps.pumpfun
slot=413134509  dex=pumpfun  trader=8gQGv878..  in=2035882.648929   out=0.098643439  net_sol=0.097305395
slot=413134509  dex=pumpfun  trader=BwWK17cb..  in=1412843.623124   out=0.012974320  net_sol=0.01297432
slot=413134509  dex=pumpfun  trader=3jvM9vL8..  in=3866201.970144   out=0.185978473  net_sol=0.183548741
slot=413134510  dex=pumpfun  trader=6aXFYXbF..  in=14567675.419377  out=0.458464592  net_sol=0.444644139
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com) — free tier covers this demo.

## How it works

- Opens a TLS gRPC channel to `stream-1.nln.clr3.org:443`.
- Attaches `x-api-key` as call metadata.
- Compiles the service definition with `grpc_tools.protoc` at startup.
- Iterates the server stream and decodes each `payload` as UTF-8 JSON.
- Prints `dex`, `trader`, and both decimal-normalized amounts plus the optional `net_sol` — one line per swap.

See [`swaps.py`](swaps.py) for the full source.

## Adapting this example

- **Unify all DEXes.** Subscribe to `prod.mat.solana.program.swaps.pumpfun`, `...raydium`, `...orca`, `...meteora`, `...pumpswap` in parallel — every payload uses the same `Swap` shape. One consumer, one schema.
- **Filter by mint.** Track a specific token across both the curve and post-graduation AMMs:
  ```python
  if ev.get("input_mint") != TARGET and ev.get("output_mint") != TARGET:
      continue
  ```
- **Leaderboards.** Aggregate `net_sol` by `trader` over a rolling window to build whale dashboards — `net_sol` is already denominated in SOL so no unit juggling.
- **Reconnect on disconnect.** Exponential backoff; the service always resumes from current.

## Production considerations

- **Backpressure.** High-volume stream; the iterator is blocking. Wrap downstream IO in `concurrent.futures.ThreadPoolExecutor` or switch to `grpc.aio` with an `asyncio.Queue`.
- **Optional fields.** `direction`, `net_sol`, and `is_atomic` are optional. Code already handles missing values via `ev.get(...)`.
- **Error handling.** Catch `grpc.RpcError`; retry on `UNAVAILABLE`, back off on `RESOURCE_EXHAUSTED`. `CANCELLED` is expected on `Ctrl+C`.
- **Rate limits.** High-volume. Production aggregators usually need paid tier — see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task, other languages:

| Python | JavaScript | TypeScript | Rust | Go | C# | Java |
|---|---|---|---|---|---|---|
| you are here | [View](../../javascript/swaps/) | [View](../../typescript/swaps/) | [View](../../rust/swaps/) | [View](../../go/swaps/) | [View](../../csharp/swaps/) | [View](../../java/swaps/) |

Other PumpFun streams:
- [Create](../../create/) — new token launches
- [Trade](../../trade/) — bonding-curve buys/sells (raw)
- [Graduate](../../graduate/) — AMM migrations
- [Transaction](../../transaction/) — raw tx metadata

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key ->](https://nolimitnodes.com)</small>
