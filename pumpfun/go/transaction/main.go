// Stream PumpFun raw transaction metadata from NoLimitNodes.
//
// Topic:    prod.rpc.solana.pumpfun.transaction
// Endpoint: stream-1.nln.clr3.org:443 (gRPC over TLS)
// Auth:     x-api-key metadata
package main

//go:generate protoc -I . --go_out=pb --go_opt=paths=source_relative --go-grpc_out=pb --go-grpc_opt=paths=source_relative stream_service.proto

import (
	"context"
	"crypto/tls"
	"encoding/json"
	"fmt"
	"io"
	"log"
	"os"
	"os/signal"
	"strconv"
	"syscall"

	"google.golang.org/grpc"
	"google.golang.org/grpc/credentials"
	"google.golang.org/grpc/metadata"

	pb "nln-pumpfun-transaction/pb"
)

const (
	endpoint = "stream-1.nln.clr3.org:443"
	topic    = "prod.rpc.solana.pumpfun.transaction"
)

// All fields optional; wire JSON may omit any.
type txEvent struct {
	Signature          *string `json:"signature,omitempty"`
	Slot               *string `json:"slot,omitempty"`
	TxIndex            *int64  `json:"tx_index,omitempty"`
	FirstSigner        *string `json:"first_signer,omitempty"`
	NumSigners         *int64  `json:"num_signers,omitempty"`
	ComputeUnitLimit   *string `json:"compute_unit_limit,omitempty"`
	ComputeUnitPrice   *string `json:"compute_unit_price,omitempty"`
	PriorityFee        *string `json:"priority_fee,omitempty"`
	IsInnerInstruction *bool   `json:"is_inner_instruction,omitempty"`
	IxCount            *int64  `json:"ix_count,omitempty"`
	IixCount           *int64  `json:"iix_count,omitempty"`
}

func optStr(p *string) string {
	if p == nil {
		return "-"
	}
	return *p
}

func optInt(p *int64) string {
	if p == nil {
		return "-"
	}
	return strconv.FormatInt(*p, 10)
}

func first(s string, n int) string {
	if len(s) < n {
		return s
	}
	return s[:n]
}

func main() {
	apiKey := os.Getenv("NLN_API_KEY")
	if apiKey == "" {
		log.Fatal("NLN_API_KEY not set — get a key at https://nolimitnodes.com")
	}

	creds := credentials.NewTLS(&tls.Config{MinVersion: tls.VersionTLS12})
	conn, err := grpc.NewClient(endpoint, grpc.WithTransportCredentials(creds))
	if err != nil {
		log.Fatalf("dial: %v", err)
	}
	defer conn.Close()

	ctx, cancel := context.WithCancel(context.Background())
	defer cancel()
	sig := make(chan os.Signal, 1)
	signal.Notify(sig, os.Interrupt, syscall.SIGTERM)
	go func() { <-sig; cancel() }()

	ctx = metadata.AppendToOutgoingContext(ctx, "x-api-key", apiKey)

	client := pb.NewStreamServiceClient(conn)
	stream, err := client.Subscribe(ctx, &pb.SubscribeRequest{
		Topic:  topic,
		Format: pb.OutputFormat_JSON,
	})
	if err != nil {
		log.Fatalf("subscribe: %v", err)
	}

	fmt.Printf("→ subscribing to %s\n", topic)
	for {
		msg, err := stream.Recv()
		if err == io.EOF || ctx.Err() != nil {
			return
		}
		if err != nil {
			log.Fatalf("recv: %v", err)
		}
		var ev txEvent
		if err := json.Unmarshal(msg.Payload, &ev); err != nil {
			log.Fatalf("decode: %v", err)
		}
		sigS := ""
		if ev.Signature != nil {
			sigS = *ev.Signature
		}
		signerS := ""
		if ev.FirstSigner != nil {
			signerS = *ev.FirstSigner
		}
		fmt.Printf("slot=%s  sig=%s..  signer=%s..  ixs=%s/%s  cu_limit=%s\n",
			optStr(ev.Slot),
			first(sigS, 12),
			first(signerS, 8),
			optInt(ev.IxCount),
			optInt(ev.IixCount),
			optStr(ev.ComputeUnitLimit))
	}
}
