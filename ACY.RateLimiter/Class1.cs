using System.Collections.Concurrent;

namespace ACY.RateLimiter;

public class RateLimiter
{
    private readonly int _limit;
    private readonly TimeSpan _interval;
    private readonly ConcurrentQueue<DateTime> _requests;

    public RateLimiter(int limit, TimeSpan interval)
    {
        _limit = limit;
        _interval = interval;
        _requests = new ConcurrentQueue<DateTime>();
    }

    public bool AllowRequest()
    {
        var now = DateTime.UtcNow;
        while (_requests.TryPeek(out var oldest) && (now - oldest) > _interval)
        {
            _requests.TryDequeue(out _);
        }

        if (_requests.Count < _limit)
        {
            _requests.Enqueue(now);
            return true;
        }

        return false;
    }
}