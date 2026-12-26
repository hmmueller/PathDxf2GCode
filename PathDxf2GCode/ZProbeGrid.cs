namespace de.hmmueller.PathDxf2GCode;

using netDxf;

public class ZProbeGrid {
    public const double DefaultGridWidth_mm = 10.0;

    private readonly (ZProbe ZProbe, Vector2 Position)[] _zProbes;
    private readonly double _gridWidth_mm;
    private readonly Dictionary<Vector2, ZProbe> _nearestZProbeByGridPoint = new();

    public ZProbeGrid(IEnumerable<(ZProbe ZProbe, Vector2 Position)> zProbes, double gridWidth_mm = DefaultGridWidth_mm) {
        if (gridWidth_mm <= 0) {
            throw new ArgumentOutOfRangeException(nameof(gridWidth_mm), gridWidth_mm, "Grid width must be positive.");
        }
        _zProbes = zProbes.ToArray();
        _gridWidth_mm = gridWidth_mm;
    }

    public double GridWidth_mm => _gridWidth_mm;

    internal int CachedGridPointCount => _nearestZProbeByGridPoint.Count;

    public Vector2 Snap(Vector2 xy) {
        double x = Math.Round(xy.X / _gridWidth_mm, MidpointRounding.AwayFromZero) * _gridWidth_mm;
        double y = Math.Round(xy.Y / _gridWidth_mm, MidpointRounding.AwayFromZero) * _gridWidth_mm;
        return new Vector2(x == 0 ? 0 : x, y == 0 ? 0 : y);
    }

    public ZProbe NearestZProbe(Vector2 xy) {
        Vector2 gridPoint = Snap(xy);
        if (!_nearestZProbeByGridPoint.TryGetValue(gridPoint, out ZProbe? zProbe)) {
            if (_zProbes.Length == 0) {
                throw new InvalidOperationException("Cannot find a nearest ZProbe because the grid contains no ZProbes.");
            }
            zProbe = _zProbes.MinBy(z => (z.Position - gridPoint).Modulus())!.ZProbe;
            _nearestZProbeByGridPoint.Add(gridPoint, zProbe);
        }
        return zProbe;
    }
}
