class Inventory
{
    private readonly Dictionary<string, int> _parts = new();
    private readonly Dictionary<string, int> _drones = new();

    public Inventory()
    {
        foreach (var part in DroneData.AllParts)
            _parts[part] = 10;
        foreach (var drone in DroneData.Drones)
            _drones[drone.Name] = 0;
    }

    public void DisplayAll()
    {
        foreach (var (name, qty) in _drones)
            Console.WriteLine($"{qty} {name}");
        foreach (var (name, qty) in _parts)
            Console.WriteLine($"{qty} {name}");
    }

    public bool HasEnoughParts(Dictionary<string, int> needed)
    {
        foreach (var (part, qty) in needed)
        {
            if (!_parts.TryGetValue(part, out int available) || available < qty)
                return false;
        }
        return true;
    }

    public void ConsumeParts(Dictionary<string, int> needed)
    {
        foreach (var (part, qty) in needed)
            _parts[part] -= qty;
    }

    public void AddDrone(string name, int qty)
    {
        _drones[name] = _drones.GetValueOrDefault(name, 0) + qty;
    }
}
