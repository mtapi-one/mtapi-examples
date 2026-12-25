import os, signal, sys, time
from pmt5api import Client, LicenseError, ServerError, WmtError

login, password, host = int(os.environ["MT5_LOGIN"]), os.environ["MT5_PASSWORD"], os.environ["MT5_HOST"]

try:
    with Client(login, password, host, 443, auto_reconnect=True) as c:
        signal.signal(signal.SIGTERM, lambda *_: sys.exit(0))   # docker stop: leave this block and disconnect

        a = c.account()
        print("connected:", a.currency, "balance", a.balance)

        for q in c.quotes(c.find_symbol("EURUSD")):             # runs until you stop it; reconnects by itself
            print(q.time, q.symbol, q.bid, q.ask)
except WmtError as e:
    print("stopped:", e)
    refused = isinstance(e, (LicenseError, ServerError))        # wrong key, login or password
    time.sleep(300 if refused else 30)                          # Docker restarts us: do not hammer the broker
    sys.exit(1)
