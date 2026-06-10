var inventory = new Inventory();

while (true)
{
    var line = Console.ReadLine();
    if (line == null) break;

    line = line.Trim();
    if (string.IsNullOrEmpty(line)) continue;

    var spaceIdx = line.IndexOf(' ');
    var command  = spaceIdx < 0 ? line : line[..spaceIdx];
    var cmdArgs  = spaceIdx < 0 ? "" : line[(spaceIdx + 1)..].Trim();

    switch (command.ToUpper())
    {
        case "STOCKS":
            inventory.DisplayAll();
            break;
        case "NEEDED_STOCKS":
            HandleNeededStocks(cmdArgs);
            break;
        case "INSTRUCTIONS":
            HandleInstructions(cmdArgs);
            break;
        case "VERIFY":
            HandleVerify(cmdArgs);
            break;
        case "PRODUCE":
            HandleProduce(cmdArgs);
            break;
        default:
            Console.WriteLine($"ERROR Unknown command `{command}`");
            break;
    }
}

void HandleNeededStocks(string args)
{
    if (!OrderParser.TryParse(args, out var order, out var error))
    {
        Console.WriteLine($"ERROR {error}");
        return;
    }

    var totals = new Dictionary<string, int>();

    foreach (var (droneName, qty) in order)
    {
        var model = DroneData.Find(droneName)!;
        Console.WriteLine($"{qty} {droneName} :");
        foreach (var part in model.GetParts())
        {
            Console.WriteLine($"{qty} {part}");
            totals[part] = totals.GetValueOrDefault(part, 0) + qty;
        }
    }

    Console.WriteLine("Total :");
    foreach (var (part, qty) in totals)
        Console.WriteLine($"{qty} {part}");
}

void HandleInstructions(string args)
{
    if (!OrderParser.TryParse(args, out var order, out var error))
    {
        Console.WriteLine($"ERROR {error}");
        return;
    }

    foreach (var (droneName, qty) in order)
    {
        var model = DroneData.Find(droneName)!;
        for (int i = 0; i < qty; i++)
            PrintAssembly(model);
    }
}

void PrintAssembly(DroneModel model)
{
    Console.WriteLine($"PRODUCING {model.Name}");
    Console.WriteLine($"GET_OUT_STOCK 1 {model.Hull}");
    Console.WriteLine($"GET_OUT_STOCK 1 {model.Core}");
    Console.WriteLine($"GET_OUT_STOCK 1 {model.Generator}");
    Console.WriteLine($"GET_OUT_STOCK 1 {model.Move}");
    Console.WriteLine($"GET_OUT_STOCK 1 {model.Processor}");
    Console.WriteLine($"INSTALL {model.System} {model.Core}");
    Console.WriteLine($"ASSEMBLE TMP1 {model.Hull} {model.Generator}");
    Console.WriteLine($"ASSEMBLE TMP2 TMP1 {model.Move}");
    Console.WriteLine($"ASSEMBLE TMP2 {model.Core}{{{model.System}}}");
    Console.WriteLine($"ASSEMBLE [TMP2, {model.Core}{{{model.System}}}] {model.Processor}");
    Console.WriteLine($"FINISHED {model.Name}");
}

void HandleVerify(string args)
{
    if (!OrderParser.TryParse(args, out var order, out var error))
    {
        Console.WriteLine($"ERROR {error}");
        return;
    }

    var needed = ComputeNeededParts(order);
    Console.WriteLine(inventory.HasEnoughParts(needed) ? "AVAILABLE" : "UNAVAILABLE");
}

void HandleProduce(string args)
{
    if (!OrderParser.TryParse(args, out var order, out var error))
    {
        Console.WriteLine($"ERROR {error}");
        return;
    }

    var needed = ComputeNeededParts(order);
    if (!inventory.HasEnoughParts(needed))
    {
        Console.WriteLine("ERROR Stock insuffisant pour produire cette commande");
        return;
    }

    inventory.ConsumeParts(needed);
    foreach (var (droneName, qty) in order)
        inventory.AddDrone(droneName, qty);

    Console.WriteLine("STOCK_UPDATED");
}

static Dictionary<string, int> ComputeNeededParts(Dictionary<string, int> order)
{
    var needed = new Dictionary<string, int>();
    foreach (var (droneName, qty) in order)
    {
        var model = DroneData.Find(droneName)!;
        foreach (var part in model.GetParts())
            needed[part] = needed.GetValueOrDefault(part, 0) + qty;
    }
    return needed;
}
