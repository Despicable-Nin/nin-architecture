namespace espasyo.API.Entities;

public class Precinct
{
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;

    protected Precinct() { }

    public Precinct(string code, string name)
    {
        Code = code ?? string.Empty;
        Name = name ?? string.Empty;
    }

    public void UpdateName(string newName)
    {
        Name = newName ?? string.Empty;
    }
}
