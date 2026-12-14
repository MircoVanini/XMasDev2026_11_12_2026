namespace DemoDiagnostic;

public record Gift(string Child, string Toy, double WeightKg);

public static class SleighLoader
{
    public const double CapacityKg = 100;

    public static IReadOnlyList<Gift> ChristmasEveGifts() =>
    [
        new("Alice", "Casa delle bambole", 25),
        new("Bruno", "Trenino elettrico", 20),
        new("Carla", "Bicicletta", 15),
        new("Davide", "Set di LEGO", 10),
        new("Elena", "Telescopio", 10),
        new("Filippo", "Chitarra", 8),
        new("Giulia", "Pattini", 7),
        new("Hugo", "Peluche di renna", 5),
    ];

    public static List<List<Gift>> PlanTrips(IEnumerable<Gift> gifts)
    {
        var trips = new List<List<Gift>>();
        var current = new List<Gift>();
        double load = 0;

        foreach (var gift in gifts)
        {
            if (load + gift.WeightKg >= CapacityKg)
            {
                trips.Add(current);
                current = new List<Gift>();
                load = 0;
            }

            current.Add(gift);
            load += gift.WeightKg;
        }

        if (current.Count > 0)
        {
            trips.Add(current);
        }

        return trips;
    }
}
