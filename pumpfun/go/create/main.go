// Stream PumpFun token creation events from NoLimitNodes.
//
// Topic:    prod.rpc.solana.pumpfun.create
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

	pb "nln-pumpfun-create/pb"
)

const (
	endpoint = "stream-1.nln.clr3.org:443"
	topic    = "prod.rpc.solana.pumpfun.create"
)

type createEvent struct {
	Slot    string `json:"slot"`
	Name    string `json:"name"`
	Symbol  string `json:"symbol"`
	Mint    string `json:"mint"`
	Creator string `json:"creator"`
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
		var ev createEvent
		if err := json.Unmarshal(msg.Payload, &ev); err != nil {
			log.Fatalf("decode: %v", err)
		}
		fmt.Printf("slot=%s  name=%s  symbol=%s  mint=%s..  creator=%s..\n",
			ev.Slot, ev.Name, ev.Symbol, first(ev.Mint, 8), first(ev.Creator, 8))
	}
}
