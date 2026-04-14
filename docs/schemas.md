# Event schemas

Every topic on the NoLimitNodes streaming service emits a single fixed payload type, serialized as UTF-8 JSON inside the `SubscribeResponse.payload` field.

This page is the authoritative reference for what you'll see on the wire. If anything here disagrees with what you're actually receiving, [open an issue](https://github.com/nolimitnodes/ultimate-solana-programs-streaming-reference/issues) — this document is supposed to track production.

All schemas share these envelope fields from the gRPC response:

| Field | Type | Notes |
|---|---|---|
| `topic` | string | The topic name you subscribed to |
| `partition` | int64 | Server shard identifier; not needed for most clients |
| `offset` | int64 | Monotonic offset within the stream |
| `timestamp_ms` | int64 | Server publish time in ms since epoch |
| `payload` | bytes | UTF-8 JSON body. Schema depends on topic (below). |

The rest of this document covers the `payload` schemas.

---

## Table of contents

- [`Block`](#block) — confirmed block notifications
- [`TransferEntry`](#transferentry) — SOL + SPL transfers
- [`CreateEntry`](#createentry) — PumpFun token launches
- [`TradeEntry`](#tradeentry) — PumpFun bonding-curve trades
- [`GraduateEvent`](#graduateevent) — PumpFun graduations to AMM
- [`PumpfunTransaction`](#pumpfuntransaction) — raw PumpFun transaction metadata
- [`Swap`](#swap) — normalized DEX swap (all DEX topics)

---

## Block

**Topic:** `prod.rpc.solana.system.blocks-confirmed`
**Cadence:** ~2-3/s (one per Solana slot)

```json
{
  "slot": "413122633",
  "tx_count": "1141"
}
```

| Field | Type | Required | Notes |
|---|---|---|---|
| `slot` | string | yes | Solana slot number (u64 as string to avoid JS precision loss) |
| `tx_count` | string | yes | Number of transactions in the block |

---

## TransferEntry

**Topic:** `prod.rpc.solana.system.transfers`
**Cadence:** very high (thousands/s — every SOL and SPL token transfer network-wide)

```json
{
  "signature": "5X1kRWvLAy9tjFBe...",
  "tx_index": "1034",
  "slot": "412708443",
  "from_wallet": "H8wcjKfQcgH5N3kmam83n4qke1rLHRj22Nz25tEvaF1r",
  "to_wallet": "862wYuEnNWZ2dCFahZB7BNmV8gsTQwnZQ26wbG76ipiZ",
  "amount": "247727",
  "token_address": "So11111111111111111111111111111111111111112",
  "instruction_index": 15
}
```

| Field | Type | Required | Notes |
|---|---|---|---|
| `signature` | string | yes | Transaction signature |
| `tx_index` | string | yes | Index of the transaction within its block |
| `slot` | string | yes | Solana slot |
| `from_wallet` | string | yes | Sender pubkey |
| `to_wallet` | string | yes | Recipient pubkey |
| `amount` | string | yes | Raw amount (u64 as string for precision) |
| `token_address` | string | yes | SPL mint address, or `So11111...112` for native SOL |
| `instruction_index` | int | yes | Index of the transfer instruction within the transaction |

**Tip:** to distinguish native SOL from wrapped SOL, check `token_address` against `So11111111111111111111111111111111111111112` (native SOL sentinel).

---

## CreateEntry

**Topic:** `prod.rpc.solana.pumpfun.create`
**Cadence:** low (~1-5/min — new PumpFun launches)

```json
{
  "signature": "4p2ajDW5...",
  "tx_index": "9",
  "bonding_curve": "8J5Yt9Qy5ucm96Ggao8gorG76Rg5bUGCeuX4MxUWLi4a",
  "creator": "Ggv9eQTn2v41TLUdW2wYsqYJuEgf5HEjxnMsqktJALLY",
  "is_mayhem_mode": false,
  "mint": "9FYVRJAFa1DwtjZao34Cyfd9GYHwgDzRiQTC864ppump",
  "name": "the nick Pirate",
  "real_token_reserves": "793100000000000",
  "symbol": "CAT",
  "timestamp": "1776154516",
  "token_program": "TokenzQdBNbLqP5VEhdkAS6EPFLC1PHnBqCXEpPxuEb",
  "token_total_supply": "1000000000000000",
  "uri": "https://ipfs.io/ipfs/bafkreiexdtovssvlptspkddmeuukt3ahm5pizt6sgwlmewynaxyrddmshi",
  "user": "Ggv9eQTn2v41TLUdW2wYsqYJuEgf5HEjxnMsqktJALLY",
  "virtual_sol_reserves": "30000000000",
  "virtual_token_reserves": "1073000000000000",
  "slot": "413125217",
  "block_time": "1776154516"
}
```

| Field | Type | Required | Notes |
|---|---|---|---|
| `signature` | string | yes | |
| `tx_index` | string | yes | |
| `bonding_curve` | string | yes | Bonding curve PDA |
| `creator` | string | yes | Token creator wallet |
| `is_mayhem_mode` | bool | **optional** | Present on some events; absent on others |
| `mint` | string | yes | New token mint address |
| `name` | string | yes | Display name |
| `real_token_reserves` | string | yes | |
| `symbol` | string | yes | Ticker |
| `timestamp` | string | yes | Unix seconds |
| `token_program` | string | **optional** | Usually `Tokenz...` (Token-2022) |
| `token_total_supply` | string | yes | |
| `uri` | string | yes | Metadata JSON URI (IPFS/HTTP) |
| `user` | string | yes | Usually equals `creator` |
| `virtual_sol_reserves` | string | yes | |
| `virtual_token_reserves` | string | yes | |
| `slot` | string | yes | |
| `block_time` | string | yes | |

---

## TradeEntry

**Topic:** `prod.rpc.solana.pumpfun.trade`
**Cadence:** very high (~50-100/s — bonding-curve buys and sells)

```json
{
  "signature": "CmJ9asPr...",
  "tx_index": "766",
  "mint": "HEXKjnmYvX2eSHkW29oCQ3fma327irPdhxYUoaKpump",
  "sol_amount": "390007272",
  "token_amount": "10756340646952",
  "user": "97jv9pjCf5D7VUZEyj6XnXBC5JF23Vsagc3bvSF6GRmL",
  "timestamp": "1776154470",
  "virtual_sol_reserves": "33969226759",
  "virtual_token_reserves": "947622394775434",
  "real_sol_reserves": "3969226759",
  "real_token_reserves": "667722394775434",
  "fee_recipient": "7VtfL8fvgNfhz17qKRMjzQEXgbdpnHHHQRh54R9jP2RJ",
  "fee_basis_points": "95",
  "fee": "3705070",
  "creator": "EJZxhkHa454rTM7k5nyG5yb99eWRfcEVspQTvtARBJc6",
  "creator_fee_basis_points": "30",
  "creator_fee": "1170022",
  "total_unclaimed_tokens": "0",
  "total_claimed_tokens": "0",
  "current_sol_volume": "0",
  "last_update_timestamp": "0",
  "ix_name": "sell",
  "slot": "413125099",
  "block_time": "1776154470"
}
```

| Field | Type | Required | Notes |
|---|---|---|---|
| `signature` | string | yes | |
| `tx_index` | string | yes | |
| `mint` | string | yes | |
| `sol_amount` | string | yes | Lamports in / out |
| `token_amount` | string | yes | Raw token units (pre-decimals) |
| `user` | string | yes | Trader wallet |
| `timestamp` | string | yes | |
| `virtual_sol_reserves` | string | yes | Post-trade virtual reserves |
| `virtual_token_reserves` | string | yes | |
| `real_sol_reserves` | string | yes | |
| `real_token_reserves` | string | yes | |
| `fee_recipient` | string | yes | |
| `fee_basis_points` | string | yes | |
| `fee` | string | yes | |
| `creator` | string | yes | |
| `creator_fee_basis_points` | string | yes | |
| `creator_fee` | string | yes | |
| `total_unclaimed_tokens` | string | yes | |
| `total_claimed_tokens` | string | yes | |
| `current_sol_volume` | string | yes | |
| `last_update_timestamp` | string | yes | |
| `ix_name` | string | **optional** | `"buy"` or `"sell"`; may be absent on older events |
| `slot` | string | yes | |
| `block_time` | string | yes | |

**Tip:** to know buy vs sell, use `ix_name` when present. For older events that omit it, compare `virtual_sol_reserves` against the prior event for the same mint — an increase means a buy.

---

## GraduateEvent

**Topic:** `prod.rpc.solana.pumpfun.graduate`
**Cadence:** very low (~1-5/min — memorable moment when a token migrates from bonding curve to AMM)

```json
{
  "signature": "2KC4WvYu...",
  "slot": "413125125",
  "tx_index": 563,
  "user": "9C4nRvhhVquCKATjDCx5FKvNS9PNgNqgyWy9AcoDjYv5",
  "mint": "8NU1NGvbBvTHexaiw29fdxzUKid8vYWSJmLZ5vh5pump",
  "mint_amount": "206900000000000",
  "sol_amount": "84990359081",
  "pool_migration_fee": "15000001",
  "bonding_curve": "8W7Dc26weNMeh2QLJMKwXb6YucMSWAgreQwfQDDTqh5H",
  "timestamp": "1776154480",
  "pool": "rEkeVSg4sidwHGjTrH4ZqczqWvZ7FtKgiDMGqDEJNYP"
}
```

| Field | Type | Required | Notes |
|---|---|---|---|
| `signature` | string | yes | |
| `slot` | string | yes | |
| `tx_index` | int | yes | |
| `user` | string | yes | Wallet that triggered graduation |
| `mint` | string | yes | |
| `mint_amount` | string | yes | Tokens migrated |
| `sol_amount` | string | yes | SOL migrated (typically ~85 SOL = graduation threshold) |
| `pool_migration_fee` | string | yes | Lamports |
| `bonding_curve` | string | yes | Source curve (now empty) |
| `timestamp` | string | yes | |
| `pool` | string | yes | Destination AMM pool (typically PumpSwap) |

---

## PumpfunTransaction

**Topic:** `prod.rpc.solana.pumpfun.transaction`
**Cadence:** high (~100+/s — raw tx metadata for every PumpFun-touching transaction)

**Every field on this event is optional.** Code expecting any specific field present will break eventually.

```json
{
  "signature": "2yB1YyV2...",
  "slot": "412221650",
  "tx_index": 1135,
  "first_signer": "DwQB2B5x5nTtAF6hez7xvS21fZTdNMkfM1a3ZPxA1Mqa",
  "num_signers": 1,
  "signers_hashed": "81d4eb8e9b133c1d85896538ffefdb38",
  "compute_unit_limit": "300000",
  "compute_unit_price": "0",
  "priority_fee": "0",
  "tip_provider": 0,
  "tip_wallet": "",
  "tip_amount": "0",
  "is_inner_instruction": true,
  "parent_program_discriminants": "6EF8rrecthR5...",
  "ix_count": 3,
  "iix_count": 10,
  "unique_programs": "11111111...,ComputeBudget...,..."
}
```

All fields are optional strings / ints / bools. The full field list (from the proto):

- `signature`, `slot`, `tx_index`
- `first_signer`, `num_signers`, `signers_hashed`
- `compute_unit_limit`, `compute_unit_price`, `priority_fee`
- `tip_provider`, `tip_wallet`, `tip_amount`
- `is_inner_instruction`
- `parent_program_discriminants`, `first_parent_program_discriminant`
- `ordered_unique_parent_program_discriminants`, `ordered_unique_parent_program_discriminants_hash`
- `ix_iix`, `ix_iix_hash`, `ix_iix_programs`
- `ix_count`, `iix_count`
- `unique_programs`

See the [pumpfun-kafka-publish plugin proto](https://github.com/nolimitnodes) for the exhaustive definition.

---

## Swap

**Topics (shared schema):**

| Topic | DEX |
|---|---|
| `prod.rpc.solana.program.swaps-partitionless` | cross-DEX firehose |
| `prod.mat.solana.program.swaps.pumpswap` | PumpSwap AMM |
| `prod.mat.solana.program.swaps.pumpfun` | PumpFun (via swap pipeline) |
| `prod.mat.solana.program.swaps.raydium_amm_v4` | Raydium AMM v4 |
| `prod.mat.solana.program.swaps.raydium_clmm` | Raydium CLMM |
| `prod.mat.solana.program.swaps.raydium_cpmm` | Raydium CPMM |
| `prod.mat.solana.program.swaps.raydium_stable` | Raydium stable pools |
| `prod.mat.solana.program.swaps.orca_whirlpool` | Orca Whirlpools |
| `prod.mat.solana.program.swaps.meteora_dlmm` | Meteora DLMM |
| `prod.mat.solana.program.swaps.meteora_pools` | Meteora classic pools |
| `prod.mat.solana.program.swaps.meteora_damm` | Meteora DAMM |

```json
{
  "signature": "Weggd...",
  "slot": "413125145",
  "tx_index": 869,
  "dex": "pumpswap",
  "trader": "FUFNBqwY1sMFBsdqQPp5iz26a9Xni35h9Dzq5pwp9c6b",
  "pool": "ANXLnoEqAdxprdYYerUvHCyhTSc2kCtEskiWzJp5AeUx",
  "input_amount": "6754698",
  "output_amount": "7857936215",
  "direction": true,
  "input_mint": "So11111111111111111111111111111111111111112",
  "output_mint": "2kVteX52kN5BpmuTpxdh5ucJqhTJc739yi7bzQqNpump",
  "input_amount_decimal": "0.006754698",
  "output_amount_decimal": "7857.936215",
  "input_decimals": 9,
  "output_decimals": 6,
  "net_sol": -0.008924836
}
```

| Field | Type | Required | Notes |
|---|---|---|---|
| `signature` | string | yes | |
| `slot` | string | yes | |
| `tx_index` | int | yes | Position of the swap tx in its block |
| `dex` | string | yes | DEX identifier; matches the topic suffix |
| `trader` | string | yes | Trader wallet |
| `pool` | string | yes | AMM pool address |
| `input_amount` | string | yes | Raw u64 as string |
| `output_amount` | string | yes | Raw u64 as string |
| `direction` | bool | **optional** | `true` = normalized "buy"; absent on some events |
| `input_mint` | string | yes | May be empty string if unavailable |
| `output_mint` | string | yes | May be empty string if unavailable |
| `input_amount_decimal` | string | yes | Human-readable (decimals applied) |
| `output_amount_decimal` | string | yes | |
| `input_decimals` | int | yes | |
| `output_decimals` | int | yes | |
| `net_sol` | float | **optional** | Net SOL delta for the transaction; absent on a significant fraction of events |
| `is_atomic` | bool | **optional** | Present on some events |

**Optional fields callout:** Across every language in this repo, `direction`, `net_sol`, and `is_atomic` are modeled as nullable. Don't assume they're present.

**Amount precision:** `input_amount` and `output_amount` are strings because Solana's u64 doesn't fit in a JavaScript `number`. Parse as `BigInt` / `int64` / `decimal` in your language of choice.

**Cross-DEX arb:** subscribe to multiple topics in parallel and compare prices on the same mint pair.

---

## Updating this reference

If you find a field not documented here, or a field that's stopped arriving, open an issue. This doc tracks production behavior against live NoLimitNodes streams.
