static class OrderParser
{
    public static bool TryParse(string args, out Dictionary<string, int> order, out string error)
    {
        order = new Dictionary<string, int>();
        error = "";

        if (string.IsNullOrWhiteSpace(args))
        {
            error = "No order specified";
            return false;
        }

        foreach (var segment in args.Split(','))
        {
            var trimmed = segment.Trim();
            if (string.IsNullOrEmpty(trimmed)) continue;

            var tokens = trimmed.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length != 2 || !int.TryParse(tokens[0], out int qty) || qty <= 0)
            {
                error = $"Invalid order format: `{trimmed}`";
                return false;
            }

            var droneName = tokens[1].Trim();
            if (DroneData.Find(droneName) == null)
            {
                error = $"`{droneName}` is not a recognized drone";
                return false;
            }

            order[droneName] = order.GetValueOrDefault(droneName, 0) + qty;
        }

        if (order.Count == 0)
        {
            error = "No valid drone specified";
            return false;
        }

        return true;
    }
}
