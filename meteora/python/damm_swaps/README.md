# Meteora DAMM Swaps — Python

> Stream every decoded swap on Meteora's DAMM program, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Python-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.meteora_damm` — every swap on Meteora's Dynamic AMM program (the newer DAMM).

**Sample event:**

```json
{
  "signature": "...",
  "slot": "413135059",
  "tx_index": 1,
  "dex": "meteora_damm",
  "trader": "HSoF9swX...",
  "pool": "...",
  "input_amount": "409286905",
  "output_amount": "78759145335",
  "direction": true,
  "input_mint": "...",
  "output_mint": "...",
  "input_amount_decimal": "0.409286905",
  "output_amount_decimal": "78759.145335",
  "input_decimals": 9,
  "output_decimals": 6,
  "net_sol": -0.409292905
}
```

Full schema: [`docs/schemas.md#swap`](../../../docs/schemas.md#swap)

## Quickstart

```bash
# 1. Install
pip install grpcio grpcio-tools

# 2. API key (free tier works)
export NLN_API_KEY=sk_live_your_key_here

# 3. Run
python3 damm_swaps.py
```

**Sample output:**

```
→ subscribing to prod.mat.solana.program.swaps.meteora_damm
slot=413135059  dex=meteora_damm  trader=HSoF9swX..  in=0.409286905  out=78759.145335  net_sol=-0.409292905
slot=413135059  dex=meteora_damm  trader=4zBew2bz..  in=98.385218  out=0.000099900  net_sol=9.449e-05
slot=413135059  dex=meteora_damm  trader=DgVycycX..  in=8414.683250  out=0.006995835  net_sol=0.006990425
```

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- Opens a TLS gRPC channel to `stream-1.nln.clr3.org:443`.
- Sends your API key via `x-api-key` call metadata.
- Subscribes with `format=JSON`; each `SubscribeResponse.payload` is UTF-8 JSON bytes.
- Iterates the server stream with a blocking `for` loop — `SIGINT` cancels cleanly.
- Inlines the `.proto` and compiles stubs at startup so the script is single-file.

See [`damm_swaps.py`](./damm_swaps.py) for the source.

## Adapting this example

- **Filter large SOL-in swaps:** `if swap.get("net_sol", 0) < -10: ...`
- **Track a single pool:** `if swap["pool"] == "<pool address>": ...`
- **Cross-DEX arb:** pair with [`raydium/`](../../../raydium/python/clmm_swaps/), [`orca/`](../../../orca/python/whirlpool_swaps/), [`pumpswap/`](../../../pumpswap/python/swaps/).
- **Reconnect:** wrap the `Subscribe` call in a retry loop with exponential backoff on `grpc.RpcError`.

## Production considerations

- **Backpressure:** the blocking `for msg in stub.Subscribe(...)` loop naturally applies backpressure. If you forward to a queue, use an `asyncio.Queue` or a `multiprocessing.Queue` and measure lag.
- **Optional fields:** `direction`, `net_sol`, `is_atomic` may be absent — the example uses `.get()` with defaults.
- **TLS:** `grpc.ssl_channel_credentials()` uses the system trust store. No cert pinning required.
- **Rate limits:** see [nolimitnodes.com](https://nolimitnodes.com).

## More examples

Same task in another language:

| [✓ JS](../../javascript/damm_swaps/) | [✓ TS](../../typescript/damm_swaps/) | [✓ Rust](../../rust/damm_swaps/) | [✓ Go](../../go/damm_swaps/) | [✓ C#](../../csharp/damm_swaps/) | [✓ Java](../../java/damm_swaps/) |
|---|---|---|---|---|---|

Other Meteora streams:

- [DLMM](../dlmm_swaps/) — flagship dynamic-liquidity market maker
- [Pools](../pools_swaps/) — legacy constant-product pools

Related DEX streams: [pumpswap](../../../pumpswap/python/swaps/) · [raydium clmm](../../../raydium/python/clmm_swaps/) · [orca whirlpool](../../../orca/python/whirlpool_swaps/) · [cross-DEX firehose](../../../system/python/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
