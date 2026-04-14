//! Stream PumpFun bonding-curve trades from NoLimitNodes.
//!
//! Topic:    prod.rpc.solana.pumpfun.trade
//! Endpoint: stream-1.nln.clr3.org:443 (gRPC over TLS)
//! Auth:     x-api-key metadata

use std::env;

use serde::Deserialize;
use tonic::{
    metadata::MetadataValue,
    transport::{Channel, ClientTlsConfig},
    Request,
};

pub mod nln_stream {
    tonic::include_proto!("nln.stream.v1");
}
use nln_stream::{
    stream_service_client::StreamServiceClient, OutputFormat, SubscribeRequest,
};

const ENDPOINT: &str = "https://stream-1.nln.clr3.org:443";
const TOPIC: &str = "prod.rpc.solana.pumpfun.trade";

#[derive(Deserialize)]
struct TradeEvent {
    signature: String,
    slot: String,
    tx_index: String,
    mint: String,
    sol_amount: String,
    token_amount: String,
    user: String,
    // "buy" | "sell"; may be absent on older events.
    #[serde(default)]
    ix_name: Option<String>,
    virtual_sol_reserves: String,
    virtual_token_reserves: String,
    timestamp: String,
}

#[tokio::main]
async fn main() -> Result<(), Box<dyn std::error::Error>> {
    let api_key = env::var("NLN_API_KEY")
        .map_err(|_| "NLN_API_KEY not set — get a key at https://nolimitnodes.com")?;

    let tls = ClientTlsConfig::new().with_webpki_roots();
    let channel = Channel::from_static(ENDPOINT)
        .tls_config(tls)?
        .connect()
        .await?;

    let api_key_meta: MetadataValue<_> = api_key.parse()?;
    let mut client = StreamServiceClient::with_interceptor(
        channel,
        move |mut req: Request<()>| {
            req.metadata_mut().insert("x-api-key", api_key_meta.clone());
            Ok(req)
        },
    );

    let request = Request::new(SubscribeRequest {
        topic: TOPIC.to_string(),
        format: OutputFormat::Json as i32,
    });

    println!("→ subscribing to {TOPIC}");
    let mut stream = client.subscribe(request).await?.into_inner();

    while let Some(msg) = stream.message().await? {
        let ev: TradeEvent = serde_json::from_slice(&msg.payload)?;
        let _ = (&ev.signature, &ev.tx_index, &ev.virtual_sol_reserves,
                 &ev.virtual_token_reserves, &ev.timestamp);
        let mint_short = &ev.mint[..ev.mint.len().min(8)];
        let user_short = &ev.user[..ev.user.len().min(8)];
        let side = ev.ix_name.as_deref().unwrap_or("-");
        println!(
            "slot={}  mint={}..  user={}..  sol={}  tok={}  side={}",
            ev.slot, mint_short, user_short, ev.sol_amount, ev.token_amount, side
        );
    }

    Ok(())
}
