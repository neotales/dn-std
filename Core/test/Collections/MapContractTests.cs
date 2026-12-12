using Neotales.Collections.Generic;

namespace Neotales.Collections.Tests;

public static class MapContractTests
{
    [Fact]
    public static void GenericMapHonorsComparerAndCopiesDictionary()
    {
        var input = new Dictionary<string, int> { ["First"] = 1 };
        var map = new Map<string, int>(input, StringComparer.OrdinalIgnoreCase);
        input["First"] = 9;
        Assert.Equal(1, map["FIRST"]);
        Assert.Same(map, map.Add(("Second", 2)).AddRange([("Third", 3)]));
        Assert.Throws<ArgumentException>(() => map.Add(("first", 4)));
        Assert.True(map.Remove("SECOND"));
        Assert.False(map.ContainsKey("second"));
        Assert.Equal(2, map.Count);
    }

    [Fact]
    public static void OrderedMapMutationKeepsOrderAndComparer()
    {
        var map = new OrderedMap<string, int>(StringComparer.OrdinalIgnoreCase);
        Assert.Same(map, map.Add(("one", 1)).AddRange([("two", 2), ("three", 3)]));
        map["TWO"] = 20;
        Assert.Equal(20, map["two"]);
        Assert.Equal(new[] { "one", "two", "three" }, map.Select(pair => pair.Key));
        Assert.Throws<ArgumentException>(() => map.Add(("ONE", 9)));
        Assert.True(map.Remove("TWO"));
        map.Add(("four", 4));
        Assert.Equal(new[] { "one", "three", "four" }, map.Select(pair => pair.Key));
        Assert.Equal(new[] { 1, 3, 4 }, map.Select(pair => pair.Value));
    }

    [Fact]
    public static void OrderedMapTupleConstructorPreservesOrder()
    {
        var map = new OrderedMap<string, int>([("z", 1), ("a", 2)]);
        Assert.Equal(new[] { "z", "a" }, map.Select(pair => pair.Key));
        Assert.True(map.TryGetValue("a", out var value));
        Assert.Equal(2, value);
        Assert.False(map.TryGetValue("missing", out _));
    }
}
