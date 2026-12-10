# BudgetAgent

A chat agent that watches a brand's purchase-order (PO) budget and recommends one action: top up the budget, buy
placements, or switch supplier. The model only reads data and proposes. Code checks the limits, decides whether the
action runs automatically, goes to a person, or only notifies, and executes it.

It needs two other services from this repository:

| Service | Folder | URL |
|---|---|---|
| CompanyManagement (mock company API, PostgreSQL) | `../CompanyManagement` | https://localhost:7100 |
| McpServer (data and metrics tools) | `../McpServer` | https://localhost:7200 |
| **BudgetAgent** (this API) | `src/BudgetAgent.Api` | https://localhost:7300 |

## Configure

1. **Requirements:** .NET 10 SDK, PostgreSQL on `localhost:5432` (user `postgres`, password `postgres`; the
   `company_management` database is created on first start), and a trusted HTTPS dev certificate
   (`dotnet dev-certs https --trust`).
2. **Anthropic API key** (create one at https://platform.claude.com, API keys). From the `AiAgent` folder:

   ```
   dotnet user-secrets set Anthropic:ApiKey sk-ant-xxxxxxxx --project BudgetAgent/src/BudgetAgent.Api
   ```

   The `ANTHROPIC_API_KEY` environment variable works too. Never put the key in `appsettings.json`.
3. **Optional settings** in `src/BudgetAgent.Api/appsettings.json`:

   | Setting | Default |
   |---|---|
   | `Anthropic:Model` | `claude-sonnet-5-5` |
   | `Agent:MaxIterations` / `TimeoutInMinutes` / `MaxTokensPerRun` | 8 / 2 / 300000 |
   | `Services:CompanyApi` / `Services:McpServer` | `https://localhost:7100` / `https://localhost:7200/mcp` |
   | `Jwt:Key` / `Jwt:Issuer` / `Jwt:Audience` | dev values in `appsettings.Development.json`, identical in all three services; use user-secrets or env vars outside dev |
   | `SystemAgent:Email` / `SystemAgent:Password` | the seeded `system-agent` account, used for the agent's own tool calls |
   | `Policy:KillSwitch`, `Policy:ShadowMode` | `false`, `false` |
   | `Policy:MaxDataAgeInMinutes` | 1440 (data older than this is stale) |
   | `Policy:DefaultSpendLimit`, `Policy:BrandSpendLimits` | 10000; brand 2: 30000, brand 4: 25000 |
   | `Policy:ActionTypes` | per type: `AutoExecuteEnabled`, `AutoThreshold`, `ApprovalThreshold` |

## Start

Three terminals, from the `AiAgent` folder, in this order:

```
dotnet run --project CompanyManagement/src/CompanyManagement.Api
dotnet run --project McpServer/src/BudgetAgent.McpServer
dotnet run --project BudgetAgent/src/BudgetAgent.Api
```

Swagger: https://localhost:7300/swagger (agent) and https://localhost:7100/swagger (company API).

## Ask

Every request needs an `Authorization: Bearer <token>` header. Get a token from the company API (`POST https://localhost:7100/api/auth/login`); the same JWT is validated by all three services and forwarded on every hop. Brands: Cardiovex 1, Dermalux 2, Neurafen 3, Pulmora 4, Glucentra 5.

| User (seeded) | Password | Sees |
|---|---|---|
| `planner-1@company.local` | `Planner1!Pass` | all five brands |
| `planner-2@company.local` | `Planner2!Pass` | Neurafen and Pulmora only |
| `system-agent@company.local` | `SystemAgent!Pass1` | service account used by the agent itself (all brands) |

New users can sign up with `POST /api/auth/register`; they see no brands until linked to a client. `GET /api/auth/me` returns the current user. `POST /api/auth/refresh` rotates the HttpOnly `refreshToken` cookie set at login and returns a new access token, and `POST /api/auth/logout` revokes all of the user's refresh tokens (the access token stays valid until it expires).

```
TOKEN=$(curl -sk -X POST https://localhost:7100/api/auth/login -H "Content-Type: application/json" -d '{"email":"planner-1@company.local","password":"Planner1!Pass"}' | jq -r .accessToken)
curl -s -X POST https://localhost:7300/api/chat -H "Content-Type: application/json" -H "Authorization: Bearer $TOKEN" -d '{"message":"How is the budget for Dermalux?"}'
```

| User | Prompt | Expected |
|---|---|---|
| `planner-1` | How is the budget for Cardiovex? | On plan, no proposal |
| `planner-1` | How is the budget for Dermalux? | Top-up proposed, executed automatically |
| `planner-2` | How is Neurafen doing? Should we buy more placements? | BuyPlacements, waits for approval |
| `planner-2` | Review the suppliers for Pulmora. | SwitchSupplier (AdWave to MediReach), waits for approval |
| `planner-1` | How is the budget for Glucentra? | Data-quality flags named, no spending |
| `planner-2` | How is the budget for Dermalux? | Access denied (no access to HealthCo) |

The response has `answer`, `grounded` (every figure came from a tool result), `proposal` (status and decision), `toolCalls`
and `usage`.

## Approve or reject a proposal

```
curl -s https://localhost:7300/api/proposals -H "Authorization: Bearer $TOKEN"
curl -s -X POST https://localhost:7300/api/proposals/{id}/accept -H "Authorization: Bearer $TOKEN"
curl -s -X POST https://localhost:7300/api/proposals/{id}/reject -H "Content-Type: application/json" -H "Authorization: Bearer $TOKEN" -d '{"reason":"not now"}'
```

`GET /api/notifications` lists notifications, and `GET /api/audit/{runId}` shows every step of a run, both for the
calling user's brands only.

## Decisions

Checked in this order, first match wins: kill switch, stale data or data-quality flags: notify only. Amount above the
available balance: rejected. Confidence below `ApprovalThreshold`: notify only. Amount above the brand spend limit, or the
action is not reversible (BuyPlacements) or not enabled for automatic execution: ask a person. Confidence at or above
`AutoThreshold`: execute. Otherwise ask a person. Only TopUp is enabled for automatic execution.

`PUT /api/admin/kill-switch` with `{"enabled":true}` stops automatic execution immediately.

## Good to know

- **Reset before testing:** `POST https://localhost:7100/api/mock/reset` restores the seed data. Seed dates are relative to
  when it was seeded, so data older than 24 hours counts as stale. Restart BudgetAgent as well, because proposals,
  notifications and audit are kept in memory.
- **Cost:** each chat is a real model run with several tool calls, billed to your Anthropic account.
- **Answers vary:** the model chooses the wording and the amount, so check the proposal and the decision, not exact text.
