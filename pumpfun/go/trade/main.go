// Stream PumpFun bonding-curve trades from NoLimitNodes.
//
// Topic:    prod.rpc.solana.pumpfun.trade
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
	"syscall"

	"google.golang.org/grpc"
	"google.golang.org/grpc/credentials"
	"google.golang.org/grpc/metadata"

	pb "nln-pumpfun-trade/pb"
)

const (
	endpoint = "stream-1.nln.clr3.org:443"
	topic    = "prod.rpc.solana.pumpfun.trade"
)

type tradeEvent struct {
	Signature            string  `json:"signature"`
	Slot                 string  `json:"slot"`
	TxIndex              string  `json:"tx_index"`
	Mint                 string  `json:"mint"`
	SolAmount            string  `json:"sol_amount"`
	TokenAmount          string  `json:"token_amount"`
	User                 string  `json:"user"`
	IxName               *string `json:"ix_name,omitempty"`
	VirtualSolReserves   string  `json:"virtual_sol_reserves"`
	VirtualTokenReserves string  `json:"virtual_token_reserves"`
	Timestamp            string  `json:"timestamp"`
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
		var ev tradeEvent
		if err := json.Unmarshal(msg.Payload, &ev); err != nil {
			log.Fatalf("decode: %v", err)
		}
		side := "-"
		if ev.IxName != nil {
			side = *ev.IxName
		}
		fmt.Printf("slot=%s  mint=%s..  user=%s..  sol=%s  tok=%s  side=%s\n",
			ev.Slot, first(ev.Mint, 8), first(ev.User, 8),
			ev.SolAmount, ev.TokenAmount, side)
	}
}
