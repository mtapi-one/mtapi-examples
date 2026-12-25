# MT4 in C# / .NET, in Docker

`Program.cs` connects to your MT4 account with `wmt4api`, prints the balance, then prints every quote of the symbol you choose until you stop it. It needs no terminal and no Wine. It only reads: it places no orders.

## What you need

- An x86-64 Linux server or PC with Docker and Docker Compose. ARM is not verified.
- An API key from [mtapi.one](https://mtapi.one).
- Your broker's access server, login and password. The investor (read-only) password is enough. Start with a demo account.
- `wmt4api.dll`: download `wmt4api` from your dashboard (*Downloads*) and put the DLL from the zip in this folder.

## Run it

```sh
cp .env.example .env && chmod 600 .env   # then put your own values in .env
docker compose up -d --build             # build and start
docker compose logs -f                   # watch it
docker compose stop                      # stop and disconnect
```

In `.env`, keep the single quotes: without them, Compose drops part of a password that contains `$`. Never commit `.env`.
Set `SYMBOL` to your broker's exact name for the symbol, for example `EURUSD` or `EURUSDm`.

The output looks like this:

```text
connected: USD balance 10000
2026-12-24 23:58:40 EURUSD 1.07008 1.07078
…
```

## Good to know

- **Times** are your broker's server time, not UTC.
- **Keep the wait before exit.** Docker restarts a container that exits. Without the wait, a wrong password becomes a login attempt every few seconds, and brokers block that.

Step by step, with the reasons: [Run MT5 and MT4 code in Docker on a Linux VPS](https://mtapi.one/docs/guides/deploy-docker-linux-vps).

---

`wmt4api.dll` is proprietary and closed-source: you download it with your account, and it needs an API key to run. The example code is MIT-licensed. mtapi.one is not affiliated with, endorsed by or sponsored by MetaQuotes Ltd.
