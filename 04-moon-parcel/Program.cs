Parcel first = new("MX-101", "Luna Station", 12);
Parcel second = new("MX-102", "Crater Lab", 7);
Parcel third = new("MX-123", "Der bak", 1337);

Console.WriteLine($"{first.TrackingCode} -> {first.Destination} ({first.Weight} kg)");
Console.WriteLine($"{second.TrackingCode} -> {second.Destination} ({second.Weight} kg)");
Console.WriteLine($"{third.TrackingCode} -> {third.Destination} ({third.Weight} kg)");