//! Stream PumpFun curve swaps (swap-normalized pipeline) from NoLimitNodes.
//!
//! Topic:    prod.mat.solana.program.swaps.pumpfun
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
const TOPIC: &str = "prod.mat.solana.program.swaps.pumpfun";

#[derive(Deserialize)]
struct Swap {
    signature: String,
    slot: String,
    tx_index: u64,
    dex: String,
    trader: String,
    pool: String,
    input_amount: String,
    output_amount: String,
    #[serde(default)]
    direction: Option<bool>,
    input_mint: String,
    output_mint: String,
    input_amount_decimal: String,
    output_amount_decimal: String,
    input_decimals: u32,
    output_decimals: u32,
    net_sol: f64,
    #[serde(default)]
    is_atomic: Option<bool>,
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
        let ev: Swap = serde_json::from_slice(&msg.payload)?;
        let _ = (&ev.signature, &ev.tx_index, &ev.pool, &ev.input_amount,
                 &ev.output_amount, &ev.direction, &ev.input_mint, &ev.output_mint,
                 &ev.input_decimals, &ev.output_decimals, &ev.is_atomic);
        let trader_short = &ev.trader[..ev.trader.len().min(8)];
        println!(
            "slot={}  dex={}  trader={}..  in={}  out={}  net_sol={}",
            ev.slot, ev.dex, trader_short,
            ev.input_amount_decimal, ev.output_amount_decimal, ev.net_sol
        );
    }

    Ok(())
}
