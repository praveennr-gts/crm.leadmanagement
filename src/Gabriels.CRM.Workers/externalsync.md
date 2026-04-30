# External Sync — Setup & Run Instructions

Replaces two legacy Node.js microservices:
- `H:\CRM\GoogleSync` → **GoogleSyncWorker**
- `H:\CRM\ExchangeWebServicesIntegration` + `Gabriels.CRM.ExchangeWebServicesSync.exe` → **ExchangeSyncWorker**

---

## 1. Database prerequisites

Run once before first startup. These are the only new DB objects required — all other stored procedures already exist.

### Create SyncTokens table

```sql
CREATE TABLE SyncTokens (
    IdAppUser        INT            NOT NULL,
    SyncProviderType TINYINT        NOT NULL,  -- 1=Office365  2=Google  3=ExchangeServer
    SyncType         TINYINT        NOT NULL,  -- 10=Calendar  20=Contacts  30=SentMail  40=Inbox
    Token            NVARCHAR(500)  NULL,
    LastSyncAt       DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT PK_SyncTokens PRIMARY KEY (IdAppUser, SyncProviderType, SyncType)
);
```

### Create usp_CRM_GetSyncToken

```sql
CREATE PROCEDURE usp_CRM_GetSyncToken
    @IdAppUser       INT,
    @SyncProviderType TINYINT,
    @SyncType        TINYINT
AS
    SELECT Token
    FROM   SyncTokens
    WHERE  IdAppUser = @IdAppUser
      AND  SyncProviderType = @SyncProviderType
      AND  SyncType = @SyncType;
```

### Create usp_CRM_SaveSyncToken

```sql
CREATE PROCEDURE usp_CRM_SaveSyncToken
    @IdAppUser        INT,
    @SyncProviderType TINYINT,
    @SyncType         TINYINT,
    @Token            NVARCHAR(500)
AS
    MERGE SyncTokens AS target
    USING (SELECT @IdAppUser, @SyncProviderType, @SyncType, @Token)
          AS source (IdAppUser, SyncProviderType, SyncType, Token)
    ON    target.IdAppUser        = source.IdAppUser
      AND target.SyncProviderType = source.SyncProviderType
      AND target.SyncType         = source.SyncType
    WHEN MATCHED THEN
        UPDATE SET Token = source.Token, LastSyncAt = GETUTCDATE()
    WHEN NOT MATCHED THEN
        INSERT (IdAppUser, SyncProviderType, SyncType, Token)
        VALUES (source.IdAppUser, source.SyncProviderType, source.SyncType, source.Token);
```

### Update usp_Utility_GetExchangeSyncAppUser

Make params optional so the .NET worker can request all sync types in one call:

```sql
-- Change the parameter declarations to add defaults:
ALTER PROCEDURE usp_Utility_GetExchangeSyncAppUser
    @IsInitSync      BIT  = 0,
    @SyncType        INT  = 0,   -- 0 = all types
    @SyncProviderType INT = 1
AS
    -- Add to existing WHERE clause:
    -- AND (@SyncType = 0 OR <existing SyncType condition>)
    ...
```

---

## 2. Configuration

Add the following sections to `appsettings.json` (or per-environment `appsettings.Production.json`):

```json
{
  "MicrosoftGraph": {
    "TenantId": "<Azure AD tenant ID>",
    "ClientId": "<App registration client ID>",
    "ClientSecret": "<App registration client secret>",
    "DefaultWebsiteId": 1,
    "DefaultContextId": 1,
    "SyncIntervalSeconds": 300
  },
  "Google": {
    "ClientId": "<Google OAuth client ID>",
    "ClientSecret": "<Google OAuth client secret>",
    "Scopes": [
      "https://www.googleapis.com/auth/calendar",
      "https://www.googleapis.com/auth/contacts",
      "https://mail.google.com/"
    ],
    "SyncIntervalSeconds": 300,
    "DefaultWebsiteId": 1,
    "DefaultContextId": 1
  }
}
```

### Azure App Registration (Exchange / Office 365)

The app registration needs **Application permissions** (not delegated):

| Permission | Purpose |
|---|---|
| `Calendars.ReadWrite` | Read and write all users' calendars |
| `Contacts.ReadWrite` | Read and write all users' contacts |
| `Mail.ReadWrite` | Read and write all users' mail |

Grant admin consent after adding these permissions.

### Google OAuth Credentials

1. Go to [Google Cloud Console](https://console.cloud.google.com) → APIs & Services → Credentials
2. Create an OAuth 2.0 Client ID (type: Web application)
3. Enable APIs: **Google Calendar API**, **People API**, **Gmail API**
4. Per-agent OAuth flow stores refresh tokens in `AppUser.GoogleSyncRefreshToken` — the OAuth callback in `AuthController` handles the initial authorization

---

## 3. Running the service

### Development

```bash
cd h:\CRM\LeadManagement\src\Gabriels.CRM.Workers
dotnet run
```

### As a Windows Service

```bash
# Install
sc create "Gabriels.CRM.Workers" binPath="h:\CRM\LeadManagement\src\Gabriels.CRM.Workers\Gabriels.CRM.Workers.exe" start=auto

# Start
sc start "Gabriels.CRM.Workers"

# Stop
sc stop "Gabriels.CRM.Workers"

# Remove
sc delete "Gabriels.CRM.Workers"
```

### As a Linux systemd service

```bash
# Publish first
dotnet publish -c Release -r linux-x64 --self-contained false -o /opt/gabriels/workers

# Create service file
cat > /etc/systemd/system/gabriels-crm-workers.service << EOF
[Unit]
Description=Gabriels CRM Workers
After=network.target

[Service]
Type=notify
WorkingDirectory=/opt/gabriels/workers
ExecStart=/opt/gabriels/workers/Gabriels.CRM.Workers
Restart=always
RestartSec=10
Environment=DOTNET_ENVIRONMENT=Production

[Install]
WantedBy=multi-user.target
EOF

systemctl daemon-reload
systemctl enable gabriels-crm-workers
systemctl start gabriels-crm-workers
```

### Docker

```bash
docker build -t gabriels-crm-workers .
docker run -d \
  --name crm-workers \
  --env-file .env \
  gabriels-crm-workers
```

---

## 4. Retiring the Node.js projects

Once the .NET workers have run successfully for at least one full sync cycle:

**Step 1 — Stop Node.js processes on the server**

```bash
# If running via PM2:
pm2 stop googleintegrationservice
pm2 stop ewsintegrationservice
pm2 delete googleintegrationservice
pm2 delete ewsintegrationservice
pm2 save

# If running as Windows scheduled tasks:
schtasks /Delete /TN "GoogleSync" /F
schtasks /Delete /TN "EWSIntegration" /F
```

**Step 2 — Remove Node.js runtime dependency** (optional, once confirmed stable)

**Step 3 — Archive source** — the two Node.js projects can be kept in source control for reference but are no longer deployed:
- `H:\CRM\GoogleSync`
- `H:\CRM\ExchangeWebServicesIntegration`

---

## 5. Verifying sync is working

### Exchange / Office 365

Check logs for these messages after the first interval:

```
Exchange sync: {N} users to process
Exchange calendar inbound: user=agent@domain.com processed={N}
Exchange contacts inbound: user=agent@domain.com processed={N}
Exchange mail [SentItems] inbound: user=agent@domain.com processed={N}
Exchange mail [Inbox] inbound: user=agent@domain.com processed={N}
```

Confirm delta tokens are being saved:

```sql
SELECT * FROM SyncTokens WHERE SyncProviderType = 1;
```

### Google

Check logs for setup phase (runs once per new user):

```
Created CRM calendar for agent@domain.com: <calendarId>
Created CRM contact group for agent@domain.com: contactGroups/<id>
```

Then regular sync messages:

```
Google sync: {N} users to process
Google calendar inbound: user=agent@domain.com processed={N}
Google contacts inbound: user=agent@domain.com processed={N}
Gmail SENT inbound: user=agent@domain.com processed={N}
```

Confirm tokens:

```sql
SELECT * FROM SyncTokens WHERE SyncProviderType = 2;
```

### Health check

```bash
curl http://localhost:5000/health
```

Expected: `{"status":"Healthy",...}` with SQL, Redis, Elasticsearch all green.

---

## 6. Sync type reference

| SyncProviderType | SyncType | Direction | Description |
|---|---|---|---|
| 1 (Office365) | 10 | Bidirectional | Calendar — Graph delta |
| 1 (Office365) | 20 | Bidirectional | Contacts — Graph delta |
| 1 (Office365) | 30 | Inbound | Sent mail → contact activity |
| 1 (Office365) | 40 | Inbound | Inbox mail → contact activity |
| 2 (Google) | 10 | Bidirectional | Calendar — syncToken delta |
| 2 (Google) | 20 | Bidirectional | Contacts (People API) — syncToken delta |
| 2 (Google) | 30 | Inbound | Gmail SENT → contact activity (historyId delta) |
| 3 (ExchangeServer) | 10–40 | Bidirectional | On-premises Exchange (same workers, SyncProviderType=3) |

---

## 7. Troubleshooting

| Symptom | Cause | Fix |
|---|---|---|
| `Google calendar sync token expired` warning | syncToken older than ~7 days | Token cleared automatically; full resync runs next cycle |
| `Gmail historyId expired` warning | historyId too old (Gmail purges after ~7 days) | Token cleared; re-anchors to current historyId |
| `Failed to retrieve Exchange sync users` | DB connectivity or SP param issue | Check `usp_Utility_GetExchangeSyncAppUser` accepts `@SyncType=0` |
| `Google sync skipped — calendar/contact group not yet set up` | New agent hasn't completed Google OAuth | Agent must complete OAuth flow in the CRM UI first |
| Exchange sync shows 0 users | `ExchangeSyncEnabled=0` on all users | Verify AppUser table has users with sync enabled and refresh token set |
| Token refresh fails (Google) | Refresh token revoked or scopes changed | Agent must re-authorize via Google OAuth in CRM settings |
