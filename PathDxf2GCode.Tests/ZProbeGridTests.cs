namespace de.hmmueller.PathDxf2GCode.Tests;

using netDxf;
using netDxf.Entities;

[TestClass]
public class ZProbeGridTests {
    private static ZProbe ProbeAt(double x, double y) {
        Vector2 position = new(x, y);
        return new ZProbe(position, position, new Line(), ParamsText.EMPTY);
    }

    [TestMethod]
    public void SnapRoundsToNearestGridPoint() {
        ZProbeGrid grid = new([], gridWidth_mm: 10);
        Assert.AreEqual(new Vector2(0, 10), grid.Snap(new Vector2(3, 7)));
        Assert.AreEqual(new Vector2(20, -30), grid.Snap(new Vector2(15, -25)));
        Assert.AreEqual(new Vector2(0, -10), grid.Snap(new Vector2(-3, -7)));
        Assert.AreEqual(Vector2.Zero, grid.Snap(Vector2.Zero));
    }

    [TestMethod]
    public void SnapMapsWholeCellToSameGridPoint() {
        ZProbeGrid grid = new([], gridWidth_mm: 10);
        Assert.AreEqual(new Vector2(0, 0), grid.Snap(new Vector2(1, 1)));
        Assert.AreEqual(new Vector2(0, 0), grid.Snap(new Vector2(4, -4)));
        Assert.AreEqual(grid.Snap(new Vector2(1, 1)), grid.Snap(new Vector2(4, -4)));
    }

    [TestMethod]
    public void NearestZProbeFindsProbeNearestToGridPoint() {
        ZProbe a = ProbeAt(0, 0);
        ZProbe b = ProbeAt(100, 0);
        ZProbe c = ProbeAt(0, 100);
        ZProbeGrid grid = new([(a, new Vector2(0, 0)), (b, new Vector2(100, 0)), (c, new Vector2(0, 100))], gridWidth_mm: 10);

        Assert.AreSame(a, grid.NearestZProbe(new Vector2(4, 4)));
        Assert.AreSame(b, grid.NearestZProbe(new Vector2(96, 4)));
        Assert.AreSame(c, grid.NearestZProbe(new Vector2(4, 96)));
    }

    [TestMethod]
    public void NearestZProbeCachesLazilyPerGridPoint() {
        ZProbe a = ProbeAt(0, 0);
        ZProbe b = ProbeAt(100, 0);
        ZProbeGrid grid = new([(a, new Vector2(0, 0)), (b, new Vector2(100, 0))], gridWidth_mm: 10);

        Assert.AreEqual(0, grid.CachedGridPointCount);

        ZProbe first = grid.NearestZProbe(new Vector2(4, 4));
        Assert.AreSame(a, first);
        Assert.AreEqual(1, grid.CachedGridPointCount);

        ZProbe second = grid.NearestZProbe(new Vector2(3, 3));
        Assert.AreSame(first, second);
        Assert.AreEqual(1, grid.CachedGridPointCount);

        ZProbe third = grid.NearestZProbe(new Vector2(96, 4));
        Assert.AreSame(b, third);
        Assert.AreEqual(2, grid.CachedGridPointCount);
    }

    [TestMethod]
    public void NearestZProbeWithoutProbesThrows() {
        ZProbeGrid grid = new([], gridWidth_mm: 10);
        Assert.ThrowsException<InvalidOperationException>(() => grid.NearestZProbe(Vector2.Zero));
    }

    [TestMethod]
    public void GridWidthMustBePositive() {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new ZProbeGrid([], gridWidth_mm: 0));
    }
}
