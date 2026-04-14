// Stream PumpFun raw transaction metadata from NoLimitNodes.
//
// Topic:    prod.rpc.solana.pumpfun.transaction
// Endpoint: stream-1.nln.clr3.org:443 (gRPC over TLS)
// Auth:     x-api-key metadata
package com.nln.reference;

import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.nln.stream.v1.OutputFormat;
import com.nln.stream.v1.StreamServiceGrpc;
import com.nln.stream.v1.SubscribeRequest;
import com.nln.stream.v1.SubscribeResponse;
import io.grpc.ManagedChannel;
import io.grpc.Metadata;
import io.grpc.Grpc;
import io.grpc.TlsChannelCredentials;
import io.grpc.stub.MetadataUtils;

import java.util.Iterator;

public final class Transaction {
    private static final String ENDPOINT = "stream-1.nln.clr3.org:443";
    private static final String TOPIC = "prod.rpc.solana.pumpfun.transaction";
    private static final Metadata.Key<String> API_KEY_HEADER =
            Metadata.Key.of("x-api-key", Metadata.ASCII_STRING_MARSHALLER);

    private static String head(String s, int n) {
        if (s == null) return "";
        return s.substring(0, Math.min(n, s.length()));
    }

    /** Return the string representation of a field, or "-" if missing/null. */
    private static String opt(JsonNode ev, String field) {
        JsonNode n = ev.get(field);
        return (n == null || n.isNull()) ? "-" : n.asText();
    }

    public static void main(String[] args) throws Exception {
        String apiKey = System.getenv("NLN_API_KEY");
        if (apiKey == null || apiKey.isBlank()) {
            System.err.println("NLN_API_KEY not set — get a key at https://nolimitnodes.com");
            System.exit(1);
        }

        ManagedChannel channel = Grpc.newChannelBuilder(ENDPOINT, TlsChannelCredentials.create())
                .build();

        Metadata metadata = new Metadata();
        metadata.put(API_KEY_HEADER, apiKey);
        StreamServiceGrpc.StreamServiceBlockingStub stub = StreamServiceGrpc
                .newBlockingStub(channel)
                .withInterceptors(MetadataUtils.newAttachHeadersInterceptor(metadata));

        SubscribeRequest request = SubscribeRequest.newBuilder()
                .setTopic(TOPIC)
                .setFormat(OutputFormat.JSON)
                .build();

        Runtime.getRuntime().addShutdownHook(new Thread(channel::shutdownNow));

        System.out.println("→ subscribing to " + TOPIC);
        ObjectMapper json = new ObjectMapper();
        Iterator<SubscribeResponse> it = stub.subscribe(request);
        while (it.hasNext()) {
            SubscribeResponse msg = it.next();
            JsonNode ev = json.readTree(msg.getPayload().toByteArray());
            String sig = ev.path("signature").asText("");
            String signer = ev.path("first_signer").asText("");
            System.out.printf("slot=%s  sig=%s..  signer=%s..  ixs=%s/%s  cu_limit=%s%n",
                    opt(ev, "slot"),
                    head(sig, 12),
                    head(signer, 8),
                    opt(ev, "ix_count"),
                    opt(ev, "iix_count"),
                    opt(ev, "compute_unit_limit"));
        }
    }
}
