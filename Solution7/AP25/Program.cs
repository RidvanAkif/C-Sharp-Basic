    var cities = new List<String> { "İzmir", "İstanbul", "Ağrı", "Muş","İstanbul" };
    var ordinalSorted = new List<string>(cities);
    ordinalSorted.Sort(StringComparer.Ordinal);
    foreach (var item in ordinalSorted)
    {
        Console.WriteLine(item); 
    }