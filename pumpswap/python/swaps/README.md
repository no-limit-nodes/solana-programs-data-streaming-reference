# PumpSwap Swaps — Python

> Stream every decoded PumpSwap AMM swap on Solana in real time, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Python-blue)]()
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
# 1. Install
pip install grpcio grpcio-tools

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
python3 swaps.py
```

**Sample output:**
```
→ subscribing to prod.mat.solana.program.swaps.pumpswap
slot=413134726  dex=pumpswap  trader=6nfd5VuT..  in=274724.292124  out=0.776712273  net_sol=0.766802624
slot=413134726  dex=pumpswap  trader=8M6Ce6QU..  in=457394.260596  out=0.276911428  net_sol=0.273137314
slot=413134726  dex=pumpswap  trader=2a44oeeM..  in=0.000238657    out=230.901763    net_sol=0.006025797
slot=413134726  dex=pumpswap  trader=2XB1eNqa..  in=0.048913042    out=79996.228726  net_sol=-0.051105
```

> No key yet? [Grab one free at nolimitnodes.com](https://nolimitnodes.com).

## How it works

- Opens a TLS gRPC channel to `stream-1.nln.clr3.org:443`.
- Sends the API key as `x-api-key` call metadata on every RPC.
- Compiles a minimal `StreamService` proto at startup (no checked-in stubs).
- Calls `Subscribe(topic=...)` and iterates server-streamed `SubscribeResponse` messages.
- Each `payload` is UTF-8 JSON — `json.loads` straight into a dict, then print.

See [`swaps.py`](./swaps.py) for the source (~100 lines).

## Adapting this example

- **Filter client-side** — e.g. only buys of 10 SOL or more (`net_sol` is negative when the trader spends SOL):
  ```python
  if swap.get("net_sol", 0) <= -10:
      handle(swap)
  ```
- **Track a specific pool** — `if swap["pool"] == "FxyiyAxFf...": ...`
- **Compare against other DEXes** — pair with the `raydium/`, `orca/`, `meteora/` streams for cross-DEX arb; join on `input_mint` / `output_mint`.
- **Reconnect on disconnect** — wrap the `for msg in stub.Subscribe(...)` loop in a `while True`, sleep with exponential backoff on `grpc.RpcError`, cap at ~30s.

## Production considerations

- **Backpressure.** `for msg in stub.Subscribe(...)` blocks the calling thread. PumpSwap runs hot (5-10/s) — push any slow downstream work (DB writes, HTTP calls, Redis) onto a `concurrent.futures.ThreadPoolExecutor` or switch to the `grpc.aio` async stub so the socket keeps draining.
- **Optional fields.** `direction`, `net_sol`, and `is_atomic` may be absent on older or edge-case trades — use `swap.get("net_sol")` and handle `None`.
- **TLS.** `grpc.ssl_channel_credentials()` with no args uses gRPC's bundled CA roots. Works on Linux, macOS, and Windows without config.
- **Error handling.** Catch `grpc.RpcError`; inspect `.code()` for `UNAUTHENTICATED` (bad key), `UNAVAILABLE` (transient), `CANCELLED` (clean shutdown).
- **Rate limits.** Free tier is rate-limited, not feature-limited. See [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| Python | [JS](../../javascript/swaps/) | [TS](../../typescript/swaps/) | [Rust](../../rust/swaps/) | [Go](../../go/swaps/) | [C#](../../csharp/swaps/) | [Java](../../java/swaps/) |
|---|---|---|---|---|---|---|
| ✓ (you are here) | View → | View → | View → | View → | View → | View → |

Related streams:
- [PumpFun bonding-curve trades](../../../pumpfun/python/trade/)
- [PumpFun graduations](../../../pumpfun/python/graduate/)
- [Raydium AMM v4 swaps](../../../raydium/python/amm_v4_swaps/)
- [Orca Whirlpool swaps](../../../orca/python/whirlpool_swaps/)
- [Meteora DLMM swaps](../../../meteora/python/dlmm_swaps/)
- [Cross-DEX swap firehose](../../../system/python/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
