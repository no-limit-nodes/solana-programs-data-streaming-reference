# Orca Whirlpool Swaps — Python

> Stream every decoded Orca Whirlpool concentrated-liquidity swap on Solana, via NoLimitNodes.

[![Language](https://img.shields.io/badge/language-Python-blue)]()
[![Transport](https://img.shields.io/badge/transport-gRPC%2FTLS-green)]()
[![Format](https://img.shields.io/badge/format-JSON-orange)]()
[![License](https://img.shields.io/badge/license-MIT-lightgrey)](../../../LICENSE)

## What you'll stream

Topic: `prod.mat.solana.program.swaps.orca_whirlpool` — every decoded Whirlpool swap.

**Sample event:**

```json
{
  "signature": "...",
  "slot": "413134947",
  "tx_index": 42,
  "dex": "orca_whirlpool",
  "trader": "...",
  "pool": "...",
  "input_mint": "...",
  "output_mint": "...",
  "input_amount": "49950000",
  "output_amount": "278683706756",
  "input_amount_decimal": "0.049950000",
  "output_amount_decimal": "278683.706755552",
  "input_decimals": 9,
  "output_decimals": 6,
  "direction": true,
  "net_sol": -0.050010706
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
python3 whirlpool_swaps.py
```

**Sample output:**

```
→ subscribing to prod.mat.solana.program.swaps.orca_whirlpool
slot=413134947  dex=orca_whirlpool  trader=2rbMgYvz..  in=0.005115  out=0.00019952  net_sol=None
slot=413134947  dex=orca_whirlpool  trader=5Jqgtvuv..  in=0.049950000  out=278683.706755552  net_sol=-0.050010706
slot=413134948  dex=orca_whirlpool  trader=CsVdJ8WH..  in=12.093636  out=823.343053409  net_sol=None
slot=413134948  dex=orca_whirlpool  trader=HLnpSz9h..  in=0.003175052  out=67.689498464  net_sol=None
```

> No key yet? [nolimitnodes.com](https://nolimitnodes.com) — free tier handles this demo.

## How it works

- Compiles an inlined `stream_service.proto` at startup with `grpc_tools.protoc`
  into a temp dir, then imports the generated stubs. A production project would
  commit pre-generated `_pb2` modules.
- Opens a TLS channel to `stream-1.nln.clr3.org:443` via `grpc.secure_channel`.
- Sends `NLN_API_KEY` as the `x-api-key` call metadata on the `Subscribe` RPC.
- Requests `format=JSON`, so each `SubscribeResponse.payload` is UTF-8 JSON
  bytes that `json.loads` parses directly into a dict.
- Iterates the response stream with a blocking `for msg in stub.Subscribe(...)`,
  which makes back-pressure natural — if your loop is slow, the server slows down.
- `SIGINT` cancels the call cleanly.

See [`whirlpool_swaps.py`](whirlpool_swaps.py) for the source.

## Adapting this example

- **Filter whales:** `if float(swap['input_amount_decimal']) > 1.0:` before printing.
- **Track a pool:** `if swap['pool'] == '<Whirlpool pool address>':`.
- **Cross-DEX arb:** pair with [`raydium/python/clmm_swaps`](../../../raydium/python/clmm_swaps/)
  and [`meteora/python/dlmm_swaps`](../../../meteora/python/dlmm_swaps/) for
  CLMM-to-CLMM opportunities.
- **Reconnect:** wrap `main()` in a retry loop with exponential backoff on
  `grpc.RpcError`.

## Production considerations

- **Backpressure:** the blocking for-loop is the simplest pattern — hand decoded
  events to a queue or `asyncio.Queue` if your downstream is slow, rather than
  blocking the gRPC thread.
- **Optional fields:** `direction`, `net_sol`, and `is_atomic` may be absent;
  the example uses `.get()` which returns `None` and prints safely.
- **TLS:** `grpc.ssl_channel_credentials()` uses the system trust store.
- **Rate limits:** free tier is enough for this demo;
  see [nolimitnodes.com](https://nolimitnodes.com) for
  production limits.

## More examples

Same task in another language:

- [JavaScript](../../javascript/whirlpool_swaps/) · [TypeScript](../../typescript/whirlpool_swaps/) · [Rust](../../rust/whirlpool_swaps/) · [Go](../../go/whirlpool_swaps/) · [C#](../../csharp/whirlpool_swaps/) · [Java](../../java/whirlpool_swaps/)

Other CLMM-style DEX streams:

- [Raydium CLMM](../../../raydium/python/clmm_swaps/)
- [Meteora DLMM](../../../meteora/python/dlmm_swaps/)
- [Cross-DEX firehose](../../../system/python/swaps_partitionless/)

---

<small>Part of the [NoLimitNodes Solana Streaming Reference](../../../README.md). [Get an API key →](https://nolimitnodes.com)</small>
