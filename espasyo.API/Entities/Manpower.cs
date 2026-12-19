namespace espasyo.API.Entities;

public class Manpower
{
    public Guid Id { get; private set; }
    public Guid PrecinctId { get; private set; }
    public int Shift { get; private set; }
    public int HeadCount { get; private set; }
    public string Status { get; private set; } = "Active";
    public DateTimeOffset LastUpdated { get; private set; }

    protected Manpower() { }

    public Manpower(Guid precinctId, int shift, int headCount)
    {
        Id = Guid.NewGuid();
        PrecinctId = precinctId;
        Shift = shift;
        HeadCount = headCount;
        Status = "Active";
        LastUpdated = DateTimeOffset.UtcNow;
    }

    public void UpdateHeadCount(int newHeadCount)
    {
        if (newHeadCount < 0)
            throw new ArgumentException("Head count cannot be negative");
        HeadCount = newHeadCount;
        LastUpdated = DateTimeOffset.UtcNow;
    }
}
