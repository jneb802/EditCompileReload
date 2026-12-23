namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}

namespace TestAssembly1
{
    public record Record1
    {
        public int A { get; init; }
        public int B { get; init; } = 5;
        public int Version() => 1;
    }

    public record Record2 : Record1
    {
        public int C { get; init; }
    }

    public static class Records
    {
        public static object[] TestRecords()
        {
            var first = new Record1 { A = 3 };
            Record1 copy = first with { A = 4 };
            Record1 derived = new Record2 { C = 7 };
            Record1 derivedCopy = derived with { A = 4 };
            return [
                (copy.A, "Changed property of a copy"),
                (copy.B, "Kept property of a copy"),
                (first.A, "The copied record is unchanged"),
                (copy.Version(), "Instance method on a copy"),
                (derivedCopy is Record2 { C: 7 } ? 1 : 0, "A copy made through the base type keeps its own type and properties"),
                (first == (copy with { A = 3 }) ? 1 : 0, "Equality of records"),
                (derived.Equals(derivedCopy with { A = 0 }) ? 1 : 0, "Equality through the base type"),
                (first.ToString().Contains("A = 3") ? 1 : 0, "Printing a record"),
            ];
        }
    }
}
