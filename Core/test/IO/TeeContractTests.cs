using System.Text;

using Neotales.IO;

namespace Neotales.IO.Tests;

public static class TeeContractTests
{
    [Fact]
    public static void TeeDisposesOnlyOwnedWriters()
    {
        using var kept = new StringWriter();
        var owned = new StringWriter();
        var tee = new TeeTextWriter(new (TextWriter writer, bool leaveOpen)[] { (kept, true), (owned, false) });
        tee.Write('x');
        tee.WriteLine("y");
        Assert.Equal(kept.Encoding, tee.Encoding);
        tee.Dispose();
        tee.Dispose();
        kept.Write('z');
        Assert.Equal("xy" + Environment.NewLine + "z", kept.ToString());
        Assert.Throws<ObjectDisposedException>(() => owned.Write('z'));
    }

    [Fact]
    public static async Task SimpleTeeAsyncDisposalHonorsOwnership()
    {
        using var kept = new StringWriter();
        var owned = new StringWriter();
        var tee = new SimpleTeeTextWriter(kept, owned, leaveWriterOpen1: true);
        tee.Write('x');
        await tee.DisposeAsync();
        await tee.DisposeAsync();
        kept.Write('y');
        Assert.Equal("xy", kept.ToString());
        Assert.Throws<ObjectDisposedException>(() => owned.Write('y'));
    }

    [Fact]
    public static void TeeStopsAtFirstWriteErrorAfterEarlierWrites()
    {
        using var first = new StringWriter();
        using var last = new StringWriter();
        using var tee = new TeeTextWriter(true, first, new ThrowingWriter(), last);
        Assert.Throws<IOException>(() => tee.Write('x'));
        Assert.Equal("x", first.ToString());
        Assert.Equal(string.Empty, last.ToString());
    }

    private sealed class ThrowingWriter : TextWriter
    {
        public override Encoding Encoding => Encoding.UTF8;
        public override void Write(char value) => throw new IOException("synthetic write failure");
    }
}
