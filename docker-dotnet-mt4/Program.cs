using System.Runtime.InteropServices;
using wmt4api;

string Env(string name) => Environment.GetEnvironmentVariable(name) ?? throw new Exception(name + " is not set");
var symbol = Env("SYMBOL");                                     // your broker's name for it: EURUSD, EURUSDm, …

using var stop = new ManualResetEventSlim();
using var term = PosixSignalRegistration.Create(PosixSignal.SIGTERM, s => { s.Cancel = true; stop.Set(); });

var api = new MT4API(int.Parse(Env("MT4_LOGIN")), Env("MT4_PASSWORD"), Env("MT4_HOST"), 443);
api.ApiKey = Env("WMT4API_KEY");
api.AutoReconnect = true;
api.OnQuote += (_, q) =>
{
    if (q.Symbol == symbol) Console.WriteLine($"{q.Time:yyyy-MM-dd HH:mm:ss} {q.Symbol} {q.Bid} {q.Ask}");
};

try
{
    api.Connect();
    Console.WriteLine($"connected: {api.Account.Currency} balance {api.Account.Balance}");
    api.Subscribe(symbol);
    stop.Wait();                                                // until docker stop
    api.Disconnect();
    return 0;
}
catch (Exception e)
{
    Console.WriteLine("stopped: " + e.Message);
    var refused = e is LicenseException or LoginRejectedException;  // wrong key, login or password
    stop.Wait(TimeSpan.FromSeconds(refused ? 300 : 30));        // Docker restarts us: do not hammer the broker
    return 1;
}
