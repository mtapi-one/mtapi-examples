# MT4 in Python, in Docker

`bot.py` connects to your MT4 account with [`pmt4api`](https://pypi.org/project/pmt4api/), prints the balance, then prints every EURUSD quote until you stop it. It needs no terminal and no Wine. It only reads: it places no orders.

## What you need

- An x86-64 Linux server or PC with Docker and Docker Compose. ARM is not verified.
- An API key from [mtapi.one](https://mtapi.one).
- Your broker's access server, login and password. The investor (read-only) password is enough. Start with a demo account.

## Run it

```sh
cp .env.example .env && chmod 600 .env   # then put your own values in .env
docker compose up -d --build             # build and start
docker compose logs -f                   # watch it
docker compose stop                      # stop and disconnect
```

In `.env`, keep the single quotes: without them, Compose drops part of a password that contains `$`. Never commit `.env`.

The output looks like this:

```text
connected: USD balance 10000.0
2026-12-24 23:58:40 EURUSD 1.07008 1.07078
…
```

## Good to know

- **Times** are your broker's server time, not UTC.
- **Keep the wait before exit.** Docker restarts a container that exits. Without the wait, a wrong password becomes a login attempt every few seconds, and brokers block that.
- **Another symbol:** change `EURUSD` in `bot.py`. The broker's own ending, such as `EURUSDm`, is found for you. If several names match, the log lists them: write the exact one.
- **Do not use an Alpine image.** The package installs there, but its runtime does not start.
- **Pin the version** once it works, for example `pmt4api==5.0.0`, so that a rebuild does not change it.

Step by step, with the reasons: [Run MT5 and MT4 code in Docker on a Linux VPS](https://mtapi.one/docs/guides/deploy-docker-linux-vps).

---

`pmt4api` is a proprietary, closed-source package on PyPI, and it needs an API key to run. The example code is MIT-licensed. mtapi.one is not affiliated with, endorsed by or sponsored by MetaQuotes Ltd.
