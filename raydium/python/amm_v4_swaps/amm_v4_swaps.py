#!/usr/bin/env python3
"""
Stream Raydium AMM v4 swaps from NoLimitNodes.

Topic:    prod.mat.solana.program.swaps.raydium_amm_v4
Endpoint: stream-1.nln.clr3.org:443 (gRPC over TLS)
Auth:     x-api-key metadata

Usage:
    pip install grpcio grpcio-tools
    export NLN_API_KEY=sk_live_...
    python amm_v4_swaps.py

Get a key at https://nolimitnodes.com — free tier works for this demo.
"""
import json
import os
import signal
import sys
import tempfile
from pathlib import Path

import grpc
from grpc_tools import protoc

ENDPOINT = "stream-1.nln.clr3.org:443"
TOPIC = "prod.mat.solana.program.swaps.raydium_amm_v4"

# Inlined service definition. In a larger project you'd keep this in a
# stream_service.proto file and commit the generated _pb2 modules.
PROTO_SRC = """\
syntax = "proto3";
package nln.stream.v1;

service StreamService {
  rpc Subscribe(SubscribeRequest) returns (stream SubscribeResponse);
}

message SubscribeRequest { string topic = 1; OutputFormat format = 2; }
enum OutputFormat { PROTO = 0; JSON = 1; }

message SubscribeResponse {
  string topic = 1;
  int64 partition = 2;
  int64 offset = 3;
  int64 timestamp_ms = 4;
  bytes payload = 5;
}
"""


def _load_stubs():
    """Compile the embedded proto into a temp dir and import the stubs."""
    out = Path(tempfile.mkdtemp(prefix="nln_pb_"))
    (out / "stream_service.proto").write_text(PROTO_SRC)
    rc = protoc.main([
        "protoc",
        f"-I{out}",
        f"--python_out={out}",
        f"--grpc_python_out={out}",
        str(out / "stream_service.proto"),
    ])
    if rc != 0:
        sys.exit(f"protoc failed (exit {rc})")
    sys.path.insert(0, str(out))


_load_stubs()
import stream_service_pb2 as pb            # noqa: E402
import stream_service_pb2_grpc as pb_grpc  # noqa: E402


def main() -> None:
    api_key = os.environ.get("NLN_API_KEY")
    if not api_key:
        sys.exit("NLN_API_KEY not set — get a key at https://nolimitnodes.com")

    # TLS channel; API key is sent as call metadata on every RPC.
    with grpc.secure_channel(ENDPOINT, grpc.ssl_channel_credentials()) as channel:
        stub = pb_grpc.StreamServiceStub(channel)
        request = pb.SubscribeRequest(topic=TOPIC, format=pb.OutputFormat.JSON)
        metadata = [("x-api-key", api_key)]

        # Ctrl+C cancels the server stream cleanly.
        signal.signal(signal.SIGINT, lambda *_: sys.exit(0))

        print(f"→ subscribing to {TOPIC}", flush=True)
        for msg in stub.Subscribe(request, metadata=metadata):
            # When format=JSON, payload is UTF-8 JSON bytes.
            swap = json.loads(msg.payload)
            trader = swap.get("trader", "")
            trader_short = f"{trader[:8]}.."
            print(
                f"slot={swap.get('slot')}  "
                f"dex={swap.get('dex')}  "
                f"trader={trader_short}  "
                f"in={swap.get('input_amount_decimal')}  "
                f"out={swap.get('output_amount_decimal')}  "
                f"net_sol={swap.get('net_sol')}",
                flush=True,
            )


if __name__ == "__main__":
    main()
