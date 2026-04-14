#!/usr/bin/env python3
"""
Stream PumpFun curve swaps (swap-normalized pipeline) from NoLimitNodes.

Topic:    prod.mat.solana.program.swaps.pumpfun
Endpoint: stream-1.nln.clr3.org:443 (gRPC over TLS)
Auth:     x-api-key metadata

Usage:
    pip install grpcio grpcio-tools
    export NLN_API_KEY=sk_live_...
    python swaps.py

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
TOPIC = "prod.mat.solana.program.swaps.pumpfun"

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

    with grpc.secure_channel(ENDPOINT, grpc.ssl_channel_credentials()) as channel:
        stub = pb_grpc.StreamServiceStub(channel)
        request = pb.SubscribeRequest(topic=TOPIC, format=pb.OutputFormat.JSON)
        metadata = [("x-api-key", api_key)]

        signal.signal(signal.SIGINT, lambda *_: sys.exit(0))

        print(f"→ subscribing to {TOPIC}", flush=True)
        for msg in stub.Subscribe(request, metadata=metadata):
            ev = json.loads(msg.payload)
            trader = ev.get("trader", "")
            print(
                f"slot={ev.get('slot','')}  "
                f"dex={ev.get('dex','')}  "
                f"trader={trader[:8]}..  "
                f"in={ev.get('input_amount_decimal','')}  "
                f"out={ev.get('output_amount_decimal','')}  "
                f"net_sol={ev.get('net_sol','')}",
                flush=True,
            )


if __name__ == "__main__":
    main()
