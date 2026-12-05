# StreamTier

[![Tests](https://github.com/reqviuem/StreamTier/actions/workflows/tests.yml/badge.svg)](https://github.com/reqviuem/StreamTier/actions/workflows/tests.yml)

Subscription billing API built with ASP.NET Core and Stripe. Users sign up, choose a plan (Free / Standard / Premium) and pay through Stripe Checkout. Stripe is the source of truth: local subscriptions and invoices are updated from webhook events.

**Stack:** .NET 10 · ASP.NET Core · Identity · JWT · PostgreSQL · EF Core · Redis · Stripe · Hangfire · MailKit · Docker

## Key design decisions
- **Idempotent webhooks:** if Stripe sends the same event twice, no duplicate is created. Unique indexes back this up.
- **Signature verification:** every webhook is checked against Stripe's signing secret.
- **One active subscription per user:** enforced by a partial unique index in the database.
- **One payable checkout link:** when a user opens a new checkout, the previous unpaid session is expired.
- **Background emails:** receipts are sent through Hangfire, so webhook responses are not delayed.
- **Cached plan list:** `GET /plans` is served from Redis for 2 minutes, so most requests skip the database. In a local load test this raised throughput from ~10k to ~16.5k requests/sec and cut p95 latency from 11 ms to 7 ms.

## Endpoints
| Method | Route | Auth |
|---|---|---|
| POST | /auth/register, /auth/login | — |
| GET | /plans | User |
| POST | /checkout/session | User |
| POST | /admin/bootstrap | Admin |
| POST | /webhooks/stripe | Stripe signature |

## Run
cp .env.example .env
docker compose up --build

Then log in as the admin and call `POST /admin/bootstrap` once to create the plans in Stripe.

## Tests
dotnet test --project StreamTierUnitTests
