namespace CryptoChief.Processing.Errors;

/// <summary>Stable error code strings used by the Crypto Chief API.</summary>
public static class ErrorCodes
{
    public const string InsufficientFunds        = "INSUFFICIENT_FUNDS";
    public const string InsufficientCredits      = "INSUFFICIENT_CREDITS";
    public const string DebtLimitExceeded        = "DEBT_LIMIT_EXCEEDED";
    public const string AssetNotEnabled          = "ASSET_NOT_ENABLED";
    public const string OrderAlreadyExists       = "ORDER_ALREADY_EXIST";
    public const string OrderCannotCancel        = "ORDER_CANNOT_CANCEL";
    public const string OrderNotLive             = "ORDER_NOT_LIVE";
    public const string AssetAlreadySelected     = "ASSET_ALREADY_SELECTED";
    public const string InvalidParams            = "INVALID_PARAMS";

    /// <summary>A wallet label over 255 characters — characters, not bytes.</summary>
    public const string LabelTooLong             = "LABEL_TOO_LONG";
    public const string ServiceError             = "SERVICE_ERROR";
    public const string Unauthorized             = "UNAUTHORIZED";
    public const string UrlCallbackRequired      = "URL_CALLBACK_REQUIRED";

    /// <summary>
    /// <c>url_callback</c> of a PayIn, payout, batch payout item or signed transaction: the host is a
    /// non-public IP address, a single-label or local name, or resolves to a non-public address (HTTP 400).
    /// </summary>
    public const string UrlCallbackHostNotAllowed = "url_callback_HOST_NOT_ALLOWED";
    /// <summary><c>url_callback</c>: the scheme is not https or http (HTTP 400).</summary>
    public const string UrlCallbackSchemeInvalid = "url_callback_SCHEME_INVALID";
    /// <summary><c>url_callback</c>: not an absolute URL (HTTP 400).</summary>
    public const string UrlCallbackInvalid       = "url_callback_INVALID";
    /// <summary>Static wallet <c>callback_url</c> (generate, set callback URL) breaks the same rule; the reason is in the message (HTTP 400).</summary>
    public const string CallbackUrlInvalid       = "CALLBACK_URL_INVALID";

    public const string BatchEmpty               = "BATCH_EMPTY";
    public const string BatchTooLarge            = "BATCH_TOO_LARGE";
    public const string BatchDuplicateOrderId    = "BATCH_DUPLICATE_ORDER_ID";
    public const string FromWalletNotOwned       = "FROM_WALLET_NOT_OWNED";
    public const string SignatureExpired         = "SIGNATURE_EXPIRED";
    public const string AlreadyExecuted          = "ALREADY_EXECUTED";
    public const string PreflightFailed          = "PREFLIGHT_FAILED";
    public const string BroadcastFailed          = "BROADCAST_FAILED";

    /// <summary>
    /// EVM execute: a lower nonce of the address is held by another signature that was not
    /// executed. Nothing was sent; the transaction's <c>ErrorReason</c> names that signature
    /// when it is known. Execute it first, then retry the same uuid.
    /// </summary>
    public const string NonceGap                 = "NONCE_GAP";

    /// <summary>EVM execute: the chain already used this transaction's nonce. Nothing was sent by this call.</summary>
    public const string NonceAlreadyUsed         = "NONCE_ALREADY_USED";

    /// <summary>
    /// EVM sign: an earlier signature from the same address has an execute whose outcome is not
    /// known yet. The code may carry that signature's uuid
    /// (<c>PREVIOUS_EXECUTE_UNRESOLVED: uuid=&lt;uuid&gt;</c>); compare with <c>StartsWith</c>.
    /// Retry execute of that uuid instead of signing again.
    /// </summary>
    public const string PreviousExecuteUnresolved = "PREVIOUS_EXECUTE_UNRESOLVED";
    public const string SignedTxMismatch         = "SIGNED_TX_MISMATCH";
    public const string ContractRequired         = "CONTRACT_REQUIRED_FOR_TOKEN";
    public const string TransferFieldsForbid     = "TRANSFER_FIELDS_NOT_ALLOWED_FOR_CONTRACT";
    public const string CallsRequired            = "CALLS_REQUIRED";
    public const string CallsNotAllowed          = "CALLS_NOT_ALLOWED_FOR_TRANSFER";
    public const string ContractCallsUnsupported = "CONTRACT_CALLS_UNSUPPORTED_ON_NETWORK";
    public const string ContractEstimateUnsupported = "CONTRACT_ESTIMATE_UNSUPPORTED";

    /// <summary>
    /// Transaction estimate with <c>full</c> on a network other than Bitcoin, Litecoin, Bitcoin Cash
    /// or Dogecoin, or a type other than <c>native</c> (HTTP 400).
    /// </summary>
    public const string FullEstimateUnsupported = "FULL_ESTIMATE_UNSUPPORTED";

    /// <summary>Transaction estimate with both <c>full</c> and <c>value</c>: with <c>full</c> the estimate returns the value (HTTP 400).</summary>
    public const string ValueNotAllowedWithFull = "VALUE_NOT_ALLOWED_WITH_FULL";

    /// <summary>
    /// Transaction estimate or sign of a token transfer: <c>from_address</c> holds less of the token
    /// than <c>value</c> (HTTP 400). Execute reports it as <c>PREFLIGHT_FAILED: insufficient_balance</c>.
    /// On Bitcoin, Litecoin, Bitcoin Cash and Dogecoin the code carries amounts in base units;
    /// compare with <c>StartsWith</c>: <c>INSUFFICIENT_BALANCE: spendable &lt;n&gt;, required &lt;n&gt;
    /// including fee &lt;n&gt;</c> when <c>value</c> plus the fee exceeds the spendable balance, or,
    /// with <c>full</c>, <c>INSUFFICIENT_BALANCE: spendable &lt;n&gt;, fee &lt;n&gt;</c> when the
    /// spendable balance does not cover the fee and the minimum output. For the exact maximum a
    /// wallet can send, run a <c>full</c> estimate and read <c>value</c> from its response.
    /// </summary>
    public const string InsufficientBalance      = "INSUFFICIENT_BALANCE";

    /// <summary>
    /// Transaction estimate or sign on Bitcoin, Litecoin, Bitcoin Cash and Dogecoin (testnets
    /// included): <c>value</c> is below the network's minimum output — 546 base units on Bitcoin,
    /// Litecoin and Bitcoin Cash, 100000 on Dogecoin (HTTP 400). Nothing is signed. Carries the
    /// amounts as <c>VALUE_BELOW_DUST_LIMIT: value &lt;n&gt;, minimum &lt;n&gt;</c>; compare with
    /// <c>StartsWith</c>. Also appears without a suffix in <c>error_reason</c> of a
    /// <c>system_fail</c> payout (and its webhook) or a <c>failed</c> withdrawal: nothing was
    /// sent and the reserved funds are available again. Create a new payout with a new
    /// <c>order_id</c> (or a new withdrawal) with an amount at or above the minimum.
    /// </summary>
    public const string ValueBelowDustLimit      = "VALUE_BELOW_DUST_LIMIT";

    /// <summary>
    /// EVM sign: the transaction reverted in simulation (HTTP 400). The contract's reason may follow
    /// (<c>SIMULATION_REVERTED: &lt;reason&gt;</c>); compare with <c>StartsWith</c>.
    /// </summary>
    public const string SimulationReverted       = "SIMULATION_REVERTED";

    public const string NetworkError             = "NETWORK_ERROR";

    /// <summary>HTTP 429: another request is using the funds of the wallet; repeat later.</summary>
    public const string PayoutFundsBusy          = "PAYOUT_FUNDS_BUSY";

    /// <summary>HTTP 429: the funds held by active payouts could not be checked; repeat later.</summary>
    public const string FailedToFetchLockedFunds = "FAILED_TO_FETCH_LOCKED_FUNDS";

    /// <summary><c>Merchant</c> or an <c>X-CC-*</c> header is missing, repeated or malformed (HTTP 400).</summary>
    public const string BadAuthHeaders           = "BAD_AUTH_HEADERS";
    /// <summary><c>X-CC-Timestamp</c> is more than 300 s from server time (HTTP 401). The client corrects
    /// its clock offset from <c>server_time</c> and retries once before raising it.</summary>
    public const string SignatureTimestampOutOfRange = "SIGNATURE_TIMESTAMP_OUT_OF_RANGE";
    /// <summary><c>X-CC-Signature</c> does not match (HTTP 401).</summary>
    public const string InvalidSignature         = "INVALID_SIGNATURE";
    /// <summary><c>X-CC-Nonce</c> was already used (HTTP 401).</summary>
    public const string SignatureReplayed        = "SIGNATURE_REPLAYED";
    /// <summary>The request body exceeds the endpoint's size limit (HTTP 413).</summary>
    public const string PayloadTooLarge          = "PAYLOAD_TOO_LARGE";

    /// <summary>The object does not exist OR is not this project's — deliberately indistinguishable.</summary>
    public const string NotFound                 = "NOT_FOUND";
    /// <summary>Webhook resend: a newer event exists for the same object; only the latest may be resent. Permanent.</summary>
    public const string DeliverySuperseded       = "DELIVERY_SUPERSEDED";
    /// <summary>Webhook resend: a worker holds the delivery, or it is already scheduled for a retry.</summary>
    public const string DeliveryInFlight         = "DELIVERY_IN_FLIGHT";
    /// <summary>Webhook resend: resent under a minute ago (HTTP 429, Retry-After).</summary>
    public const string ResendTooSoon            = "RESEND_TOO_SOON";
    /// <summary>Static-deposit resend: no webhook was ever queued — the wallet had no callback_url.</summary>
    public const string NoDeliveries             = "NO_DELIVERIES";
}
