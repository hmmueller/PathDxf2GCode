namespace de.hmmueller.PathDxf2GCode.Tests;

using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

[TestClass]
public class IntegrationTests {
    // Yes, I know - this type of tests is brittle. Still, they are quick to create and worth their money. 

    private const bool TEST_COMMENTS = true;

    private static string Truncate(string s, int lg)
        => lg >= s.Length ? s : s[..lg] + "...";

    private static string Max80From(string s, int i)
        => Truncate(s[i..], 80);

    private static int Count(string haystack, string needle) {
        return haystack.Split([needle], StringSplitOptions.None).Length - 1;
    }

    private static void AssertEqual(string expected, int firstLineNo, string actual) {
        int n = firstLineNo;
        int k = Math.Min(expected.Length, actual.Length);
        for (int i = 0; i < k; i++) {
            if (expected[i] != actual[i]) {
                Assert.Fail($"Expected != actual in Zeile {n}:\r\n...{Max80From(expected, i)}\r\nvs.\r\n...{Max80From(actual, i)}\r\n\r\nActual:\r\n{actual}");
            } else if (actual[i] == '\n') {
                n++;
            }
        }
        if (expected.Length > k) {
            Assert.Fail($"Expected ist länger ab Zeile {n}: {Max80From(expected, k)}");
        } else if (actual.Length > k) {
            Assert.Fail($"Actual ist länger ab Zeile {n}: {Max80From(actual, k)}\r\n\r\nActual:\r\n{actual}");
        }
    }

    private const string PAR_COMMENT_PATTERN = @"\([^)]*\)";

    private static void Compare(string filename, string? expected, Func<string, bool>? assert = null, [CallerLineNumber] int firstLineNo = 1) {
        using (StreamReader sr = new(filename)) {
            string actual = sr.ReadToEnd().Trim();
            if (expected != null) {
                string expectedWithParComments = Regex.Replace(expected, PAR_COMMENT_PATTERN, "");
                string actualWithParComments = Regex.Replace(actual, PAR_COMMENT_PATTERN, "");
                AssertEqual(expectedWithParComments.Trim(), firstLineNo, actualWithParComments.Trim());
            }
            if (TEST_COMMENTS && expected != null) {
                AssertEqual(expected.Trim(), firstLineNo, actual.Trim());
            }
            if (assert != null) {
                Assert.IsTrue(assert(actual), $"Guard not true.\r\n\r\nActual:\r\n{actual}");
            }
        }
    }

    [TestMethod]
    public void TestMethod00_Help() {
        Assert.AreNotEqual(0, Program.Main(["/?"]));
    }

    [TestMethod]
    public void TestMethod01_LineWithZigZag() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s5", "8999.01P.dxf"]));
        Compare("8999.01P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.01P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
  (Model 8999.1P[8999.01P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 5.000] [0.000 0.000] s=5.000)
    (DrillOrPullZFromTo 5.000 0.800)
G00 Z2.000
  (MillLine s=[0.000 0.000] e=[3.403 0.000] fr=2.000 to=1.400 | G00 X0.000 Y0.000 | G00 Z2.000)
G01 F150.000 X3.403 Y0.000 Z1.400
  (MillLine s=[3.403 0.000] e=[0.000 0.000] fr=1.400 to=0.800 | G00 X3.403 Y0.000 | G00 Z1.400)
G01 F150.000 X0.000 Y0.000 Z0.800
  (MillLine s=[0.000 0.000] e=[57.687 0.000] fr=0.800 to=0.800 | G00 X0.000 Y0.000 | G00 Z0.800)
G01 F150.000 X57.687 Y0.000 Z0.800
  (PullAndSweepHorizontallyFromTo [57.687 0.000 0.800] [0.000 0.000] s=5.000)
    (DrillOrPullZFromTo 0.800 5.000)
G00 Z5.000
G00 X0.000 Y0.000
    (DrillOrPullZFromTo 5.000 -0.300)
G00 Z2.000
  (MillLine s=[0.000 0.000] e=[3.403 0.000] fr=2.000 to=0.850 | G00 X0.000 Y0.000 | G00 Z2.000)
G01 F117.125 X3.403 Y0.000 Z0.850
  (MillLine s=[3.403 0.000] e=[0.000 0.000] fr=0.850 to=-0.300 | G00 X3.403 Y0.000 | G00 Z0.850)
G01 F117.125 X0.000 Y0.000 Z-0.300
  (MillLine s=[0.000 0.000] e=[57.687 0.000] fr=-0.300 to=-0.300 | G00 X0.000 Y0.000 | G00 Z-0.300)
G01 F150.000 X57.687 Y0.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [57.687 0.000 -0.300] [57.687 0.000] s=5.000)
    (DrillOrPullZFromTo -0.300 5.000)
G00 Z5.000
G00 Z5.000
  (Fräslänge:     129 mm   ca.  2 min)
  (Bohrungen:       0 mm   ca.  0 min)
  (Leerfahrten:    73 mm   ca.  1 min)
  (Summe:         202 mm   ca.  2 min)
  (Befehlszahl: 12)
M30
%");
    }

    [TestMethod]
    public void TestMethod01_LineWithDrill() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s5", "/j90", "8999.01P.dxf"]));
        Compare("8999.01P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.01P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
  (Model 8999.1P[8999.01P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 5.000] [0.000 0.000] s=5.000)
    (DrillOrPullZFromTo 5.000 0.800)
G00 Z2.000
G01 F37.500 Z0.800
  (MillLine s=[0.000 0.000] e=[57.687 0.000] fr=0.800 to=0.800 | G00 X0.000 Y0.000 | G00 Z0.800)
G01 F150.000 X57.687 Y0.000 Z0.800
  (PullAndSweepHorizontallyFromTo [57.687 0.000 0.800] [0.000 0.000] s=5.000)
    (DrillOrPullZFromTo 0.800 5.000)
G00 Z5.000
G00 X0.000 Y0.000
    (DrillOrPullZFromTo 5.000 -0.300)
G00 Z2.000
G01 F37.500 Z-0.300
  (MillLine s=[0.000 0.000] e=[57.687 0.000] fr=-0.300 to=-0.300 | G00 X0.000 Y0.000 | G00 Z-0.300)
G01 F150.000 X57.687 Y0.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [57.687 0.000 -0.300] [57.687 0.000] s=5.000)
    (DrillOrPullZFromTo -0.300 5.000)
G00 Z5.000
G00 Z5.000
  (Fräslänge:     115 mm   ca.  2 min)
  (Bohrungen:       4 mm   ca.  1 min)
  (Leerfahrten:    73 mm   ca.  1 min)
  (Summe:         192 mm   ca.  2 min)
  (Befehlszahl: 10)
M30
%");
    }

    [TestMethod]
    public void TestMethod02_LineAndSweeps() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s20", "8999.02P"]));
        Compare("8999.02P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.02P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 20.000])
G00 Z20.000
G00 X0.000 Y0.000
  (Model 8999.2P[8999.02P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 20.000] [5.948 5.963] s=20.000)
    (DrillOrPullZFromTo 20.000 20.000)
G00 Z20.000
G00 X5.948 Y5.963
  (PullAndSweepHorizontallyFromTo [5.948 5.963 20.000] [5.948 5.963] s=20.000)
    (DrillOrPullZFromTo 20.000 0.400)
G00 Z1.000
  (MillLine s=[5.948 5.963] e=[7.649 5.963] fr=1.000 to=0.700 | G00 X5.948 Y5.963 | G00 Z1.000)
G01 F150.000 X7.649 Y5.963 Z0.700
  (MillLine s=[7.649 5.963] e=[5.948 5.963] fr=0.700 to=0.400 | G00 X7.649 Y5.963 | G00 Z0.700)
G01 F150.000 X5.948 Y5.963 Z0.400
  (MillLine s=[5.948 5.963] e=[63.635 5.963] fr=0.400 to=0.400 | G00 X5.948 Y5.963 | G00 Z0.400)
G01 F150.000 X63.635 Y5.963 Z0.400
  (PullAndSweepHorizontallyFromTo [63.635 5.963 0.400] [5.948 5.963] s=20.000)
    (DrillOrPullZFromTo 0.400 20.000)
G00 Z20.000
G00 X5.948 Y5.963
    (DrillOrPullZFromTo 20.000 -0.100)
G00 Z1.000
  (MillLine s=[5.948 5.963] e=[7.649 5.963] fr=1.000 to=0.450 | G00 X5.948 Y5.963 | G00 Z1.000)
G01 F121.914 X7.649 Y5.963 Z0.450
  (MillLine s=[7.649 5.963] e=[5.948 5.963] fr=0.450 to=-0.100 | G00 X7.649 Y5.963 | G00 Z0.450)
G01 F121.914 X5.948 Y5.963 Z-0.100
  (MillLine s=[5.948 5.963] e=[63.635 5.963] fr=-0.100 to=-0.100 | G00 X5.948 Y5.963 | G00 Z-0.100)
G01 F150.000 X63.635 Y5.963 Z-0.100
  (PullAndSweepHorizontallyFromTo [63.635 5.963 -0.100] [63.635 5.963] s=20.000)
    (DrillOrPullZFromTo -0.100 20.000)
G00 Z20.000
  (PullAndSweepHorizontallyFromTo [63.635 5.963 20.000] [76.907 14.144] s=20.000)
G00 X76.907 Y14.144
G00 Z20.000
  (Fräslänge:     122 mm   ca.  2 min)
  (Bohrungen:       0 mm   ca.  0 min)
  (Leerfahrten:   159 mm   ca.  1 min)
  (Summe:         282 mm   ca.  2 min)
  (Befehlszahl: 15)
M30
%");
    }

    [TestMethod]
    public void TestMethod04_LineAndSweeps() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s20", "8999.04P"]));
        Compare("8999.04P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.04P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 20.000])
G00 Z20.000
G00 X0.000 Y0.000
  (Model 8999.4P[8999.04P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 20.000] [0.000 0.000] s=20.000)
    (DrillOrPullZFromTo 20.000 0.800)
G00 Z3.000
  (MillLine s=[0.000 0.000] e=[6.238 0.000] fr=3.000 to=1.900 | G00 X0.000 Y0.000 | G00 Z3.000)
G01 F150.000 X6.238 Y0.000 Z1.900
  (MillLine s=[6.238 0.000] e=[0.000 0.000] fr=1.900 to=0.800 | G00 X6.238 Y0.000 | G00 Z1.900)
G01 F150.000 X0.000 Y0.000 Z0.800
  (MillLine s=[0.000 0.000] e=[30.000 0.000] fr=0.800 to=0.800 | G00 X0.000 Y0.000 | G00 Z0.800)
G01 F150.000 X30.000 Y0.000 Z0.800
  (PullAndSweepHorizontallyFromTo [30.000 0.000 0.800] [30.000 0.000] s=20.000)
  (MillLine s=[30.000 0.000] e=[50.000 20.000] fr=0.800 to=0.800 | G00 X30.000 Y0.000 | G00 Z0.800)
G01 F150.000 X50.000 Y20.000 Z0.800
  (PullAndSweepHorizontallyFromTo [50.000 20.000 0.800] [50.000 20.000] s=20.000)
  (MillLine s=[50.000 20.000] e=[80.000 20.000] fr=0.800 to=0.800 | G00 X50.000 Y20.000 | G00 Z0.800)
G01 F150.000 X80.000 Y20.000 Z0.800
  (PullAndSweepHorizontallyFromTo [80.000 20.000 0.800] [80.000 20.000] s=20.000)
  (MillLine s=[80.000 20.000] e=[90.000 40.000] fr=0.800 to=0.800 | G00 X80.000 Y20.000 | G00 Z0.800)
G01 F150.000 X90.000 Y40.000 Z0.800
  (PullAndSweepHorizontallyFromTo [90.000 40.000 0.800] [0.000 0.000] s=20.000)
    (DrillOrPullZFromTo 0.800 20.000)
G00 Z20.000
G00 X0.000 Y0.000
    (DrillOrPullZFromTo 20.000 -0.300)
G00 Z3.000
  (MillLine s=[0.000 0.000] e=[6.238 0.000] fr=3.000 to=1.350 | G00 X0.000 Y0.000 | G00 Z3.000)
G01 F146.657 X6.238 Y0.000 Z1.350
  (MillLine s=[6.238 0.000] e=[0.000 0.000] fr=1.350 to=-0.300 | G00 X6.238 Y0.000 | G00 Z1.350)
G01 F146.657 X0.000 Y0.000 Z-0.300
  (MillLine s=[0.000 0.000] e=[30.000 0.000] fr=-0.300 to=-0.300 | G00 X0.000 Y0.000 | G00 Z-0.300)
G01 F150.000 X30.000 Y0.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [30.000 0.000 -0.300] [30.000 0.000] s=20.000)
  (MillLine s=[30.000 0.000] e=[50.000 20.000] fr=-0.300 to=-0.300 | G00 X30.000 Y0.000 | G00 Z-0.300)
G01 F150.000 X50.000 Y20.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [50.000 20.000 -0.300] [50.000 20.000] s=20.000)
  (MillLine s=[50.000 20.000] e=[80.000 20.000] fr=-0.300 to=-0.300 | G00 X50.000 Y20.000 | G00 Z-0.300)
G01 F150.000 X80.000 Y20.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [80.000 20.000 -0.300] [80.000 20.000] s=20.000)
  (MillLine s=[80.000 20.000] e=[90.000 40.000] fr=-0.300 to=-0.300 | G00 X80.000 Y20.000 | G00 Z-0.300)
G01 F150.000 X90.000 Y40.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [90.000 40.000 -0.300] [90.000 40.000] s=20.000)
    (DrillOrPullZFromTo -0.300 20.000)
G00 Z20.000
  (PullAndSweepHorizontallyFromTo [90.000 40.000 20.000] [60.000 30.000] s=20.000)
G00 X60.000 Y30.000
    (DrillOrPullZFromTo 20.000 5.000)
G00 Z5.000
  (MillHelix l=[60.000 30.000] r=2.000)
G00 X60.000 Y29.000
    (MillSemiCircle l=3.000)
G02 F150.000 I0 J1.000 X60.000 Y31.000 Z2.500
G02 F150.000 I0 J-1.000 X60.000 Y29.000 Z2.000
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J1.000 X60.000 Y31.000 Z1.500
G02 F150.000 I0 J-1.000 X60.000 Y29.000 Z1.000
    (MillSemiCircle l=1.000)
G02 F150.000 I0 J1.000 X60.000 Y31.000 Z0.500
G02 F150.000 I0 J-1.000 X60.000 Y29.000 Z0.000
    (MillSemiCircle l=0.000)
G02 F150.000 I0 J1.000 X60.000 Y31.000 Z-0.300
G02 F150.000 I0 J-1.000 X60.000 Y29.000 Z-0.300
    (MillSemiCircle l=-0.300)
G02 F150.000 I0 J1.000 X60.000 Y31.000 Z-0.300
G02 F150.000 I0 J-1.000 X60.000 Y29.000 Z-0.300
G00 X60.000 Y30.000
  (PullAndSweepHorizontallyFromTo [60.000 30.000 -0.300] [30.000 30.000] s=20.000)
    (DrillOrPullZFromTo -0.300 20.000)
G00 Z20.000
G00 X30.000 Y30.000
G00 Z20.000
  (Fräslänge:     278 mm   ca.  3 min)
  (Bohrungen:       0 mm   ca.  0 min)
  (Leerfahrten:   271 mm   ca.  1 min)
  (Summe:         549 mm   ca.  4 min)
  (Befehlszahl: 34)
M30
%");
    }


    [TestMethod]
    public void TestMethod05_TestScale1To3() {
        Assert.AreNotEqual(0, Program.Main(["/f150", "/v500", "/s15", "8999.05P.dxf"]));
    }

    [TestMethod]
    public void TestMethod08_ArcsBelow180DegWithZigZag() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s5", "8999.08P.dxf"]));
        Compare("8999.08P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.08P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
  (Model 8999.8P[8999.08P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 5.000] [11.090 27.077] s=5.000)
    (DrillOrPullZFromTo 5.000 5.000)
G00 Z5.000
G00 X11.090 Y27.077
  (PullAndSweepHorizontallyFromTo [11.090 27.077 5.000] [11.090 27.077] s=5.000)
    (DrillOrPullZFromTo 5.000 -0.100)
G00 Z1.000
  (MillArc l=[50.000 40.000] r=41.000 a0=198.373 a1=203.128 fr=1.000 to=0.450 p0=[11.090 27.077] p1=[12.295 23.896] | G00 X11.090 Y27.077 | G00 Z1.000)
G03 F150.000 I38.910 J12.923 X12.295 Y23.896 Z0.450
  (MillArc l=[50.000 40.000] r=41.000 a0=203.128 a1=198.373 fr=0.450 to=-0.100 p0=[12.295 23.896] p1=[11.090 27.077] | G00 X12.295 Y23.896 | G00 Z0.450)
G02 F150.000 I37.705 J16.104 X11.090 Y27.077 Z-0.100
  (MillArc l=[50.000 40.000] r=41.000 a0=198.373 a1=229.007 fr=-0.100 to=-0.100 p0=[11.090 27.077] p1=[23.105 9.054] | G00 X11.090 Y27.077 | G00 Z-0.100)
G03 F150.000 I38.910 J12.923 X23.105 Y9.054 Z-0.100
  (PullAndSweepHorizontallyFromTo [23.105 9.054 -0.100] [23.105 9.054] s=5.000)
  (MillArc l=[34.019 7.679] r=11.000 a0=172.824 a1=314.556 fr=-0.100 to=-0.100 p0=[23.105 9.054] p1=[41.737 -0.159] | G00 X23.105 Y9.054 | G00 Z-0.100)
G03 F150.000 I10.914 J-1.374 X41.737 Y-0.159 Z-0.100
  (PullAndSweepHorizontallyFromTo [41.737 -0.159 -0.100] [41.737 -0.159] s=5.000)
  (MillArc l=[50.000 40.000] r=41.000 a0=258.373 a1=289.007 fr=-0.100 to=-0.100 p0=[41.737 -0.159] p1=[63.353 1.235] | G00 X41.737 Y-0.159 | G00 Z-0.100)
G03 F150.000 I8.263 J40.159 X63.353 Y1.235 Z-0.100
  (PullAndSweepHorizontallyFromTo [63.353 1.235 -0.100] [63.353 1.235] s=5.000)
  (MillArc l=[70.000 10.000] r=11.000 a0=232.824 a1=14.556 fr=-0.100 to=-0.100 p0=[63.353 1.235] p1=[80.647 12.765] | G00 X63.353 Y1.235 | G00 Z-0.100)
G03 F150.000 I6.647 J8.765 X80.647 Y12.765 Z-0.100
  (PullAndSweepHorizontallyFromTo [80.647 12.765 -0.100] [80.647 12.765] s=5.000)
  (MillArc l=[50.000 40.000] r=41.000 a0=318.373 a1=349.007 fr=-0.100 to=-0.100 p0=[80.647 12.765] p1=[90.248 32.182] | G00 X80.647 Y12.765 | G00 Z-0.100)
G03 F150.000 I-30.647 J27.235 X90.248 Y32.182 Z-0.100
  (PullAndSweepHorizontallyFromTo [90.248 32.182 -0.100] [90.248 32.182] s=5.000)
  (MillArc l=[85.981 42.321] r=11.000 a0=292.824 a1=74.556 fr=-0.100 to=-0.100 p0=[90.248 32.182] p1=[88.910 52.923] | G00 X90.248 Y32.182 | G00 Z-0.100)
G03 F150.000 I-4.267 J10.139 X88.910 Y52.923 Z-0.100
  (PullAndSweepHorizontallyFromTo [88.910 52.923 -0.100] [88.910 52.923] s=5.000)
  (MillArc l=[50.000 40.000] r=41.000 a0=18.373 a1=49.007 fr=-0.100 to=-0.100 p0=[88.910 52.923] p1=[76.895 70.946] | G00 X88.910 Y52.923 | G00 Z-0.100)
G03 F150.000 I-38.910 J-12.923 X76.895 Y70.946 Z-0.100
  (PullAndSweepHorizontallyFromTo [76.895 70.946 -0.100] [76.895 70.946] s=5.000)
  (MillArc l=[65.981 72.321] r=11.000 a0=352.824 a1=134.556 fr=-0.100 to=-0.100 p0=[76.895 70.946] p1=[58.263 80.159] | G00 X76.895 Y70.946 | G00 Z-0.100)
G03 F150.000 I-10.914 J1.374 X58.263 Y80.159 Z-0.100
  (PullAndSweepHorizontallyFromTo [58.263 80.159 -0.100] [58.263 80.159] s=5.000)
  (MillArc l=[50.000 40.000] r=41.000 a0=78.373 a1=109.007 fr=-0.100 to=-0.100 p0=[58.263 80.159] p1=[36.647 78.765] | G00 X58.263 Y80.159 | G00 Z-0.100)
G03 F150.000 I-8.263 J-40.159 X36.647 Y78.765 Z-0.100
  (PullAndSweepHorizontallyFromTo [36.647 78.765 -0.100] [36.647 78.765] s=5.000)
  (MillArc l=[30.000 70.000] r=11.000 a0=52.824 a1=194.556 fr=-0.100 to=-0.100 p0=[36.647 78.765] p1=[19.353 67.235] | G00 X36.647 Y78.765 | G00 Z-0.100)
G03 F150.000 I-6.647 J-8.765 X19.353 Y67.235 Z-0.100
  (PullAndSweepHorizontallyFromTo [19.353 67.235 -0.100] [19.353 67.235] s=5.000)
  (MillArc l=[50.000 40.000] r=41.000 a0=138.373 a1=169.007 fr=-0.100 to=-0.100 p0=[19.353 67.235] p1=[9.752 47.818] | G00 X19.353 Y67.235 | G00 Z-0.100)
G03 F150.000 I30.647 J-27.235 X9.752 Y47.818 Z-0.100
  (PullAndSweepHorizontallyFromTo [9.752 47.818 -0.100] [9.752 47.818] s=5.000)
  (MillArc l=[14.019 37.679] r=11.000 a0=112.824 a1=254.556 fr=-0.100 to=-0.100 p0=[9.752 47.818] p1=[11.090 27.077] | G00 X9.752 Y47.818 | G00 Z-0.100)
G03 F150.000 I4.267 J-10.139 X11.090 Y27.077 Z-0.100
  (PullAndSweepHorizontallyFromTo [11.090 27.077 -0.100] [11.090 27.077] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
  (PullAndSweepHorizontallyFromTo [11.090 27.077 5.000] [0.000 10.000] s=5.000)
G00 X0.000 Y10.000
G00 Z5.000
  (Fräslänge:     302 mm   ca.  3 min)
  (Bohrungen:       0 mm   ca.  0 min)
  (Leerfahrten:    59 mm   ca.  1 min)
  (Summe:         360 mm   ca.  3 min)
  (Befehlszahl: 20)
M30
%");
    }

    [TestMethod]
    public void TestMethod08_ArcsBelow180DegWithDrill() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s5", "/j90", "8999.08P.dxf"]));
        Compare("8999.08P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.08P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
  (Model 8999.8P[8999.08P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 5.000] [11.090 27.077] s=5.000)
    (DrillOrPullZFromTo 5.000 5.000)
G00 Z5.000
G00 X11.090 Y27.077
  (PullAndSweepHorizontallyFromTo [11.090 27.077 5.000] [11.090 27.077] s=5.000)
    (DrillOrPullZFromTo 5.000 -0.100)
G00 Z1.000
G01 F37.500 Z-0.100
  (MillArc l=[50.000 40.000] r=41.000 a0=198.373 a1=229.007 fr=-0.100 to=-0.100 p0=[11.090 27.077] p1=[23.105 9.054] | G00 X11.090 Y27.077 | G00 Z-0.100)
G03 F150.000 I38.910 J12.923 X23.105 Y9.054 Z-0.100
  (PullAndSweepHorizontallyFromTo [23.105 9.054 -0.100] [23.105 9.054] s=5.000)
  (MillArc l=[34.019 7.679] r=11.000 a0=172.824 a1=314.556 fr=-0.100 to=-0.100 p0=[23.105 9.054] p1=[41.737 -0.159] | G00 X23.105 Y9.054 | G00 Z-0.100)
G03 F150.000 I10.914 J-1.374 X41.737 Y-0.159 Z-0.100
  (PullAndSweepHorizontallyFromTo [41.737 -0.159 -0.100] [41.737 -0.159] s=5.000)
  (MillArc l=[50.000 40.000] r=41.000 a0=258.373 a1=289.007 fr=-0.100 to=-0.100 p0=[41.737 -0.159] p1=[63.353 1.235] | G00 X41.737 Y-0.159 | G00 Z-0.100)
G03 F150.000 I8.263 J40.159 X63.353 Y1.235 Z-0.100
  (PullAndSweepHorizontallyFromTo [63.353 1.235 -0.100] [63.353 1.235] s=5.000)
  (MillArc l=[70.000 10.000] r=11.000 a0=232.824 a1=14.556 fr=-0.100 to=-0.100 p0=[63.353 1.235] p1=[80.647 12.765] | G00 X63.353 Y1.235 | G00 Z-0.100)
G03 F150.000 I6.647 J8.765 X80.647 Y12.765 Z-0.100
  (PullAndSweepHorizontallyFromTo [80.647 12.765 -0.100] [80.647 12.765] s=5.000)
  (MillArc l=[50.000 40.000] r=41.000 a0=318.373 a1=349.007 fr=-0.100 to=-0.100 p0=[80.647 12.765] p1=[90.248 32.182] | G00 X80.647 Y12.765 | G00 Z-0.100)
G03 F150.000 I-30.647 J27.235 X90.248 Y32.182 Z-0.100
  (PullAndSweepHorizontallyFromTo [90.248 32.182 -0.100] [90.248 32.182] s=5.000)
  (MillArc l=[85.981 42.321] r=11.000 a0=292.824 a1=74.556 fr=-0.100 to=-0.100 p0=[90.248 32.182] p1=[88.910 52.923] | G00 X90.248 Y32.182 | G00 Z-0.100)
G03 F150.000 I-4.267 J10.139 X88.910 Y52.923 Z-0.100
  (PullAndSweepHorizontallyFromTo [88.910 52.923 -0.100] [88.910 52.923] s=5.000)
  (MillArc l=[50.000 40.000] r=41.000 a0=18.373 a1=49.007 fr=-0.100 to=-0.100 p0=[88.910 52.923] p1=[76.895 70.946] | G00 X88.910 Y52.923 | G00 Z-0.100)
G03 F150.000 I-38.910 J-12.923 X76.895 Y70.946 Z-0.100
  (PullAndSweepHorizontallyFromTo [76.895 70.946 -0.100] [76.895 70.946] s=5.000)
  (MillArc l=[65.981 72.321] r=11.000 a0=352.824 a1=134.556 fr=-0.100 to=-0.100 p0=[76.895 70.946] p1=[58.263 80.159] | G00 X76.895 Y70.946 | G00 Z-0.100)
G03 F150.000 I-10.914 J1.374 X58.263 Y80.159 Z-0.100
  (PullAndSweepHorizontallyFromTo [58.263 80.159 -0.100] [58.263 80.159] s=5.000)
  (MillArc l=[50.000 40.000] r=41.000 a0=78.373 a1=109.007 fr=-0.100 to=-0.100 p0=[58.263 80.159] p1=[36.647 78.765] | G00 X58.263 Y80.159 | G00 Z-0.100)
G03 F150.000 I-8.263 J-40.159 X36.647 Y78.765 Z-0.100
  (PullAndSweepHorizontallyFromTo [36.647 78.765 -0.100] [36.647 78.765] s=5.000)
  (MillArc l=[30.000 70.000] r=11.000 a0=52.824 a1=194.556 fr=-0.100 to=-0.100 p0=[36.647 78.765] p1=[19.353 67.235] | G00 X36.647 Y78.765 | G00 Z-0.100)
G03 F150.000 I-6.647 J-8.765 X19.353 Y67.235 Z-0.100
  (PullAndSweepHorizontallyFromTo [19.353 67.235 -0.100] [19.353 67.235] s=5.000)
  (MillArc l=[50.000 40.000] r=41.000 a0=138.373 a1=169.007 fr=-0.100 to=-0.100 p0=[19.353 67.235] p1=[9.752 47.818] | G00 X19.353 Y67.235 | G00 Z-0.100)
G03 F150.000 I30.647 J-27.235 X9.752 Y47.818 Z-0.100
  (PullAndSweepHorizontallyFromTo [9.752 47.818 -0.100] [9.752 47.818] s=5.000)
  (MillArc l=[14.019 37.679] r=11.000 a0=112.824 a1=254.556 fr=-0.100 to=-0.100 p0=[9.752 47.818] p1=[11.090 27.077] | G00 X9.752 Y47.818 | G00 Z-0.100)
G03 F150.000 I4.267 J-10.139 X11.090 Y27.077 Z-0.100
  (PullAndSweepHorizontallyFromTo [11.090 27.077 -0.100] [11.090 27.077] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
  (PullAndSweepHorizontallyFromTo [11.090 27.077 5.000] [0.000 10.000] s=5.000)
G00 X0.000 Y10.000
G00 Z5.000
  (Fräslänge:     295 mm   ca.  3 min)
  (Bohrungen:       1 mm   ca.  1 min)
  (Leerfahrten:    59 mm   ca.  1 min)
  (Summe:         355 mm   ca.  3 min)
  (Befehlszahl: 19)
M30
%");
    }

    [TestMethod]
    public void TestMethod09_ArcsAbove180Deg() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s5", "/j90", "8999.09P.dxf"]));
        Compare("8999.09P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.09P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
  (Model 8999.9P[8999.09P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 5.000] [20.962 29.147] s=5.000)
    (DrillOrPullZFromTo 5.000 5.000)
G00 Z5.000
G00 X20.962 Y29.147
  (PullAndSweepHorizontallyFromTo [20.962 29.147 5.000] [20.962 29.147] s=5.000)
    (DrillOrPullZFromTo 5.000 0.800)
G00 Z2.000
G01 F37.500 Z0.800
  (MillArc l=[14.019 37.679] r=11.000 a0=309.135 a1=58.246 fr=0.800 to=0.800 p0=[20.962 29.147] p1=[19.808 47.033] | G00 X20.962 Y29.147 | G00 Z0.800)
G02 F150.000 I-6.943 J8.532 X19.808 Y47.033 Z0.800
  (PullAndSweepHorizontallyFromTo [19.808 47.033 0.800] [19.808 47.033] s=5.000)
  (MillArc l=[50.000 40.000] r=31.000 a0=166.887 a1=140.493 fr=0.800 to=0.800 p0=[19.808 47.033] p1=[26.082 59.721] | G00 X19.808 Y47.033 | G00 Z0.800)
G02 F150.000 I30.192 J-7.033 X26.082 Y59.721 Z0.800
  (PullAndSweepHorizontallyFromTo [26.082 59.721 0.800] [26.082 59.721] s=5.000)
  (MillArc l=[30.000 70.000] r=11.000 a0=249.135 a1=358.246 fr=0.800 to=0.800 p0=[26.082 59.721] p1=[40.995 69.663] | G00 X26.082 Y59.721 | G00 Z0.800)
G02 F150.000 I3.918 J10.279 X40.995 Y69.663 Z0.800
  (PullAndSweepHorizontallyFromTo [40.995 69.663 0.800] [40.995 69.663] s=5.000)
  (MillArc l=[50.000 40.000] r=31.000 a0=106.887 a1=80.493 fr=0.800 to=0.800 p0=[40.995 69.663] p1=[55.120 70.574] | G00 X40.995 Y69.663 | G00 Z0.800)
G02 F150.000 I9.005 J-29.663 X55.120 Y70.574 Z0.800
  (PullAndSweepHorizontallyFromTo [55.120 70.574 0.800] [55.120 70.574] s=5.000)
  (MillArc l=[65.981 72.321] r=11.000 a0=189.135 a1=298.246 fr=0.800 to=0.800 p0=[55.120 70.574] p1=[71.187 62.630] | G00 X55.120 Y70.574 | G00 Z0.800)
G02 F150.000 I10.861 J1.746 X71.187 Y62.630 Z0.800
  (PullAndSweepHorizontallyFromTo [71.187 62.630 0.800] [71.187 62.630] s=5.000)
  (MillArc l=[50.000 40.000] r=31.000 a0=46.887 a1=20.493 fr=0.800 to=0.800 p0=[71.187 62.630] p1=[79.038 50.853] | G00 X71.187 Y62.630 | G00 Z0.800)
G02 F150.000 I-21.187 J-22.630 X79.038 Y50.853 Z0.800
  (PullAndSweepHorizontallyFromTo [79.038 50.853 0.800] [79.038 50.853] s=5.000)
  (MillArc l=[85.981 42.321] r=11.000 a0=129.135 a1=238.246 fr=0.800 to=0.800 p0=[79.038 50.853] p1=[80.192 32.967] | G00 X79.038 Y50.853 | G00 Z0.800)
G02 F150.000 I6.943 J-8.532 X80.192 Y32.967 Z0.800
  (PullAndSweepHorizontallyFromTo [80.192 32.967 0.800] [80.192 32.967] s=5.000)
  (MillArc l=[50.000 40.000] r=31.000 a0=346.887 a1=320.493 fr=0.800 to=0.800 p0=[80.192 32.967] p1=[73.918 20.279] | G00 X80.192 Y32.967 | G00 Z0.800)
G02 F150.000 I-30.192 J7.033 X73.918 Y20.279 Z0.800
  (PullAndSweepHorizontallyFromTo [73.918 20.279 0.800] [73.918 20.279] s=5.000)
  (MillArc l=[70.000 10.000] r=11.000 a0=69.135 a1=178.246 fr=0.800 to=0.800 p0=[73.918 20.279] p1=[59.005 10.337] | G00 X73.918 Y20.279 | G00 Z0.800)
G02 F150.000 I-3.918 J-10.279 X59.005 Y10.337 Z0.800
  (PullAndSweepHorizontallyFromTo [59.005 10.337 0.800] [59.005 10.337] s=5.000)
  (MillArc l=[50.000 40.000] r=31.000 a0=286.887 a1=260.493 fr=0.800 to=0.800 p0=[59.005 10.337] p1=[44.880 9.426] | G00 X59.005 Y10.337 | G00 Z0.800)
G02 F150.000 I-9.005 J29.663 X44.880 Y9.426 Z0.800
  (PullAndSweepHorizontallyFromTo [44.880 9.426 0.800] [44.880 9.426] s=5.000)
  (MillArc l=[34.019 7.679] r=11.000 a0=9.135 a1=118.246 fr=0.800 to=0.800 p0=[44.880 9.426] p1=[28.813 17.370] | G00 X44.880 Y9.426 | G00 Z0.800)
G02 F150.000 I-10.861 J-1.746 X28.813 Y17.370 Z0.800
  (PullAndSweepHorizontallyFromTo [28.813 17.370 0.800] [28.813 17.370] s=5.000)
  (MillArc l=[50.000 40.000] r=31.000 a0=226.887 a1=200.493 fr=0.800 to=0.800 p0=[28.813 17.370] p1=[20.962 29.147] | G00 X28.813 Y17.370 | G00 Z0.800)
G02 F150.000 I21.187 J22.630 X20.962 Y29.147 Z0.800
  (PullAndSweepHorizontallyFromTo [20.962 29.147 0.800] [20.962 29.147] s=5.000)
    (DrillOrPullZFromTo 0.800 -0.100)
G01 F37.500 Z-0.100
  (MillArc l=[14.019 37.679] r=11.000 a0=309.135 a1=58.246 fr=-0.100 to=-0.100 p0=[20.962 29.147] p1=[19.808 47.033] | G00 X20.962 Y29.147 | G00 Z-0.100)
G02 F150.000 I-6.943 J8.532 X19.808 Y47.033 Z-0.100
  (PullAndSweepHorizontallyFromTo [19.808 47.033 -0.100] [19.808 47.033] s=5.000)
  (MillArc l=[50.000 40.000] r=31.000 a0=166.887 a1=140.493 fr=-0.100 to=-0.100 p0=[19.808 47.033] p1=[26.082 59.721] | G00 X19.808 Y47.033 | G00 Z-0.100)
G02 F150.000 I30.192 J-7.033 X26.082 Y59.721 Z-0.100
  (PullAndSweepHorizontallyFromTo [26.082 59.721 -0.100] [26.082 59.721] s=5.000)
  (MillArc l=[30.000 70.000] r=11.000 a0=249.135 a1=358.246 fr=-0.100 to=-0.100 p0=[26.082 59.721] p1=[40.995 69.663] | G00 X26.082 Y59.721 | G00 Z-0.100)
G02 F150.000 I3.918 J10.279 X40.995 Y69.663 Z-0.100
  (PullAndSweepHorizontallyFromTo [40.995 69.663 -0.100] [40.995 69.663] s=5.000)
  (MillArc l=[50.000 40.000] r=31.000 a0=106.887 a1=80.493 fr=-0.100 to=-0.100 p0=[40.995 69.663] p1=[55.120 70.574] | G00 X40.995 Y69.663 | G00 Z-0.100)
G02 F150.000 I9.005 J-29.663 X55.120 Y70.574 Z-0.100
  (PullAndSweepHorizontallyFromTo [55.120 70.574 -0.100] [55.120 70.574] s=5.000)
  (MillArc l=[65.981 72.321] r=11.000 a0=189.135 a1=298.246 fr=-0.100 to=-0.100 p0=[55.120 70.574] p1=[71.187 62.630] | G00 X55.120 Y70.574 | G00 Z-0.100)
G02 F150.000 I10.861 J1.746 X71.187 Y62.630 Z-0.100
  (PullAndSweepHorizontallyFromTo [71.187 62.630 -0.100] [71.187 62.630] s=5.000)
  (MillArc l=[50.000 40.000] r=31.000 a0=46.887 a1=20.493 fr=-0.100 to=-0.100 p0=[71.187 62.630] p1=[79.038 50.853] | G00 X71.187 Y62.630 | G00 Z-0.100)
G02 F150.000 I-21.187 J-22.630 X79.038 Y50.853 Z-0.100
  (PullAndSweepHorizontallyFromTo [79.038 50.853 -0.100] [79.038 50.853] s=5.000)
  (MillArc l=[85.981 42.321] r=11.000 a0=129.135 a1=238.246 fr=-0.100 to=-0.100 p0=[79.038 50.853] p1=[80.192 32.967] | G00 X79.038 Y50.853 | G00 Z-0.100)
G02 F150.000 I6.943 J-8.532 X80.192 Y32.967 Z-0.100
  (PullAndSweepHorizontallyFromTo [80.192 32.967 -0.100] [80.192 32.967] s=5.000)
  (MillArc l=[50.000 40.000] r=31.000 a0=346.887 a1=320.493 fr=-0.100 to=-0.100 p0=[80.192 32.967] p1=[73.918 20.279] | G00 X80.192 Y32.967 | G00 Z-0.100)
G02 F150.000 I-30.192 J7.033 X73.918 Y20.279 Z-0.100
  (PullAndSweepHorizontallyFromTo [73.918 20.279 -0.100] [73.918 20.279] s=5.000)
  (MillArc l=[70.000 10.000] r=11.000 a0=69.135 a1=178.246 fr=-0.100 to=-0.100 p0=[73.918 20.279] p1=[59.005 10.337] | G00 X73.918 Y20.279 | G00 Z-0.100)
G02 F150.000 I-3.918 J-10.279 X59.005 Y10.337 Z-0.100
  (PullAndSweepHorizontallyFromTo [59.005 10.337 -0.100] [59.005 10.337] s=5.000)
  (MillArc l=[50.000 40.000] r=31.000 a0=286.887 a1=260.493 fr=-0.100 to=-0.100 p0=[59.005 10.337] p1=[44.880 9.426] | G00 X59.005 Y10.337 | G00 Z-0.100)
G02 F150.000 I-9.005 J29.663 X44.880 Y9.426 Z-0.100
  (PullAndSweepHorizontallyFromTo [44.880 9.426 -0.100] [44.880 9.426] s=5.000)
  (MillArc l=[34.019 7.679] r=11.000 a0=9.135 a1=118.246 fr=-0.100 to=-0.100 p0=[44.880 9.426] p1=[28.813 17.370] | G00 X44.880 Y9.426 | G00 Z-0.100)
G02 F150.000 I-10.861 J-1.746 X28.813 Y17.370 Z-0.100
  (PullAndSweepHorizontallyFromTo [28.813 17.370 -0.100] [28.813 17.370] s=5.000)
  (MillArc l=[50.000 40.000] r=31.000 a0=226.887 a1=200.493 fr=-0.100 to=-0.100 p0=[28.813 17.370] p1=[20.962 29.147] | G00 X28.813 Y17.370 | G00 Z-0.100)
G02 F150.000 I21.187 J22.630 X20.962 Y29.147 Z-0.100
  (PullAndSweepHorizontallyFromTo [20.962 29.147 -0.100] [20.962 29.147] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
  (PullAndSweepHorizontallyFromTo [20.962 29.147 5.000] [0.000 10.000] s=5.000)
G00 X0.000 Y10.000
G00 Z5.000
  (Fräslänge:     749 mm   ca.  7 min)
  (Bohrungen:       2 mm   ca.  1 min)
  (Leerfahrten:    72 mm   ca.  1 min)
  (Summe:         824 mm   ca.  8 min)
  (Befehlszahl: 32)
M30
%");
    }

    [TestMethod]
    public void TestMethod10_ArcsWith45Deg() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s5", "/j90", "8999.10P.dxf"]));
        Compare("8999.10P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.10P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
  (Model 8999.10P[8999.10P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 5.000] [0.000 0.000] s=5.000)
    (DrillOrPullZFromTo 5.000 0.800)
G00 Z2.000
G01 F37.500 Z0.800
  (MillArc l=[-14.142 -14.142] r=20.000 a0=45.000 a1=90.000 fr=0.800 to=0.800 p0=[0.000 0.000] p1=[-14.142 5.858] | G00 X0.000 Y0.000 | G00 Z0.800)
G03 F150.000 I-14.142 J-14.142 X-14.142 Y5.858 Z0.800
  (PullAndSweepHorizontallyFromTo [-14.142 5.858 0.800] [0.000 0.000] s=5.000)
    (DrillOrPullZFromTo 0.800 5.000)
G00 Z5.000
G00 X0.000 Y0.000
    (DrillOrPullZFromTo 5.000 -0.100)
G00 Z2.000
G01 F37.500 Z-0.100
  (MillArc l=[-14.142 -14.142] r=20.000 a0=45.000 a1=90.000 fr=-0.100 to=-0.100 p0=[0.000 0.000] p1=[-14.142 5.858] | G00 X0.000 Y0.000 | G00 Z-0.100)
G03 F150.000 I-14.142 J-14.142 X-14.142 Y5.858 Z-0.100
  (PullAndSweepHorizontallyFromTo [-14.142 5.858 -0.100] [-14.142 5.858] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 Z5.000
  (Fräslänge:      31 mm   ca.  1 min)
  (Bohrungen:       3 mm   ca.  1 min)
  (Leerfahrten:    31 mm   ca.  1 min)
  (Summe:          65 mm   ca.  1 min)
  (Befehlszahl: 10)
M30
%");
    }

    [TestMethod]
    public void TestMethod11_Subpath() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s5", "/j90", "/x", "O2", "8999.11P.dxf"]));
        Compare("8999.11P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.11P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
  (Model 8999.11P[8999.11P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 5.000] [20.000 0.000] s=5.000)
    (DrillOrPullZFromTo 5.000 5.000)
G00 Z5.000
G00 X20.000 Y0.000
  (START Subpath 8998.2P[8998.dxf] t=[ [120.000 170.000]=>[20.000 0.000] / [120.000 100.000]=>[20.000 70.000] ])
  (PullAndSweepHorizontallyFromTo [20.000 0.000 5.000] [20.000 0.000] s=5.000)
    (DrillOrPullZFromTo 5.000 -0.300)
G00 Z1.000
G01 F37.500 Z-0.300
  (MillLine s=[20.000 0.000] e=[0.000 20.000] fr=-0.300 to=-0.300 | G00 X20.000 Y0.000 | G00 Z-0.300)
G01 F150.000 X0.000 Y20.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [0.000 20.000 -0.300] [0.000 20.000] s=5.000)
  (MillLine s=[0.000 20.000] e=[0.000 50.000] fr=-0.300 to=-0.300 | G00 X0.000 Y20.000 | G00 Z-0.300)
G01 F150.000 X0.000 Y50.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [0.000 50.000 -0.300] [0.000 50.000] s=5.000)
  (MillLine s=[0.000 50.000] e=[20.000 70.000] fr=-0.300 to=-0.300 | G00 X0.000 Y50.000 | G00 Z-0.300)
G01 F150.000 X20.000 Y70.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [20.000 70.000 -0.300] [20.000 70.000] s=5.000)
    (DrillOrPullZFromTo -0.300 5.000)
G00 Z5.000
  (END Subpath 8998.2P[8998.dxf] t=[ [120.000 170.000]=>[20.000 0.000] / [120.000 100.000]=>[20.000 70.000] ])
  (PullAndSweepHorizontallyFromTo [20.000 70.000 5.000] [0.000 70.000] s=5.000)
G00 X0.000 Y70.000
G00 Z5.000
  (Fräslänge:      87 mm   ca.  1 min)
  (Bohrungen:       1 mm   ca.  1 min)
  (Leerfahrten:    49 mm   ca.  1 min)
  (Summe:         137 mm   ca.  1 min)
  (Befehlszahl: 10)
M30
%");
    }

    [TestMethod]
    public void TestMethod12_Ordering() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s2", "/j90", "8999.12P.dxf"]));
        Compare("8999.12P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.12P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 2.000])
G00 Z2.000
G00 X0.000 Y0.000
  (Model 8999.12P[8999.12P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 2.000] [20.000 0.000] s=2.000)
    (DrillOrPullZFromTo 2.000 2.000)
G00 Z2.000
G00 X20.000 Y0.000
  (PullAndSweepHorizontallyFromTo [20.000 0.000 2.000] [20.000 -0.000] s=2.000)
    (DrillOrPullZFromTo 2.000 -0.100)
G00 Z0.100
G01 F37.500 Z-0.100
  (MillArc l=[40.000 -15.000] r=25.000 a0=143.130 a1=36.870 fr=-0.100 to=-0.100 p0=[20.000 -0.000] p1=[60.000 -0.000] | G00 X20.000 Y0.000 | G00 Z-0.100)
G02 F150.000 I20.000 J-15.000 X60.000 Y-0.000 Z-0.100
  (PullAndSweepHorizontallyFromTo [60.000 -0.000 -0.100] [60.000 0.000] s=2.000)
  (MillArc l=[40.000 0.000] r=20.000 a0=0.000 a1=180.000 fr=-0.100 to=-0.100 p0=[60.000 0.000] p1=[20.000 0.000] | G00 X60.000 Y-0.000 | G00 Z-0.100)
G02 F150.000 I-20.000 J0.000 X20.000 Y0.000 Z-0.100
  (PullAndSweepHorizontallyFromTo [20.000 0.000 -0.100] [20.000 0.000] s=2.000)
    (DrillOrPullZFromTo -0.100 2.000)
G00 Z2.000
  (PullAndSweepHorizontallyFromTo [20.000 0.000 2.000] [60.000 0.000] s=2.000)
; G00 X60.000 Y0.000
  (PullAndSweepHorizontallyFromTo [60.000 0.000 2.000] [80.000 0.000] s=2.000)
G00 X80.000 Y0.000
G00 Z2.000
  (Fräslänge:     109 mm   ca.  2 min)
  (Bohrungen:       0 mm   ca.  1 min)
  (Leerfahrten:    44 mm   ca.  1 min)
  (Summe:         153 mm   ca.  2 min)
  (Befehlszahl: 9)
M30
%");
    }

    [TestMethod]
    public void TestMethod13_HMM() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s25", "/j90", "8999.13P.dxf"]));
        Compare("8999.13P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.13P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 25.000])
G00 Z25.000
G00 X0.000 Y0.000
  (Model 8999.13P[8999.13P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 25.000] [10.681 -13.420] s=25.000)
    (DrillOrPullZFromTo 25.000 25.000)
G00 Z25.000
G00 X10.681 Y-13.420
  (PullAndSweepHorizontallyFromTo [10.681 -13.420 25.000] [10.681 -13.420] s=25.000)
    (DrillOrPullZFromTo 25.000 18.800)
G00 Z20.000
G01 F37.500 Z18.800
  (MillArc l=[10.681 -23.420] r=10.000 a0=90.000 a1=180.000 fr=18.800 to=18.800 p0=[10.681 -13.420] p1=[0.681 -23.420] | G00 X10.681 Y-13.420 | G00 Z18.800)
G03 F150.000 I0.000 J-10.000 X0.681 Y-23.420 Z18.800
  (PullAndSweepHorizontallyFromTo [0.681 -23.420 18.800] [0.681 -23.420] s=25.000)
  (MillLine s=[0.681 -23.420] e=[0.681 -47.756] fr=18.800 to=18.800 | G00 X0.681 Y-23.420 | G00 Z18.800)
G01 F150.000 X0.681 Y-47.756 Z18.800
  (PullAndSweepHorizontallyFromTo [0.681 -47.756 18.800] [0.681 -47.756] s=25.000)
  (MillArc l=[10.681 -47.756] r=10.000 a0=180.000 a1=270.000 fr=18.800 to=18.800 p0=[0.681 -47.756] p1=[10.681 -57.756] | G00 X0.681 Y-47.756 | G00 Z18.800)
G03 F150.000 I10.000 J0.000 X10.681 Y-57.756 Z18.800
  (PullAndSweepHorizontallyFromTo [10.681 -57.756 18.800] [10.681 -57.756] s=25.000)
  (MillLine s=[10.681 -57.756] e=[110.512 -57.756] fr=18.800 to=18.800 | G00 X10.681 Y-57.756 | G00 Z18.800)
G01 F150.000 X110.512 Y-57.756 Z18.800
  (PullAndSweepHorizontallyFromTo [110.512 -57.756 18.800] [110.512 -57.756] s=25.000)
  (MillArc l=[110.512 -47.756] r=10.000 a0=270.000 a1=0.000 fr=18.800 to=18.800 p0=[110.512 -57.756] p1=[120.512 -47.756] | G00 X110.512 Y-57.756 | G00 Z18.800)
G03 F150.000 I0.000 J10.000 X120.512 Y-47.756 Z18.800
  (PullAndSweepHorizontallyFromTo [120.512 -47.756 18.800] [120.512 -47.756] s=25.000)
  (MillLine s=[120.512 -47.756] e=[120.512 -23.420] fr=18.800 to=18.800 | G00 X120.512 Y-47.756 | G00 Z18.800)
G01 F150.000 X120.512 Y-23.420 Z18.800
  (PullAndSweepHorizontallyFromTo [120.512 -23.420 18.800] [120.512 -23.420] s=25.000)
  (MillArc l=[110.512 -23.420] r=10.000 a0=0.000 a1=90.000 fr=18.800 to=18.800 p0=[120.512 -23.420] p1=[110.512 -13.420] | G00 X120.512 Y-23.420 | G00 Z18.800)
G03 F150.000 I-10.000 J0.000 X110.512 Y-13.420 Z18.800
  (PullAndSweepHorizontallyFromTo [110.512 -13.420 18.800] [110.512 -13.420] s=25.000)
  (MillLine s=[110.512 -13.420] e=[10.681 -13.420] fr=18.800 to=18.800 | G00 X110.512 Y-13.420 | G00 Z18.800)
G01 F150.000 X10.681 Y-13.420 Z18.800
  (PullAndSweepHorizontallyFromTo [10.681 -13.420 18.800] [10.681 -13.420] s=25.000)
    (DrillOrPullZFromTo 18.800 18.500)
G01 F37.500 Z18.500
  (MillArc l=[10.681 -23.420] r=10.000 a0=90.000 a1=180.000 fr=18.500 to=18.500 p0=[10.681 -13.420] p1=[0.681 -23.420] | G00 X10.681 Y-13.420 | G00 Z18.500)
G03 F150.000 I0.000 J-10.000 X0.681 Y-23.420 Z18.500
  (PullAndSweepHorizontallyFromTo [0.681 -23.420 18.500] [0.681 -23.420] s=25.000)
  (MillLine s=[0.681 -23.420] e=[0.681 -47.756] fr=18.500 to=18.500 | G00 X0.681 Y-23.420 | G00 Z18.500)
G01 F150.000 X0.681 Y-47.756 Z18.500
  (PullAndSweepHorizontallyFromTo [0.681 -47.756 18.500] [0.681 -47.756] s=25.000)
  (MillArc l=[10.681 -47.756] r=10.000 a0=180.000 a1=270.000 fr=18.500 to=18.500 p0=[0.681 -47.756] p1=[10.681 -57.756] | G00 X0.681 Y-47.756 | G00 Z18.500)
G03 F150.000 I10.000 J0.000 X10.681 Y-57.756 Z18.500
  (PullAndSweepHorizontallyFromTo [10.681 -57.756 18.500] [10.681 -57.756] s=25.000)
  (MillLine s=[10.681 -57.756] e=[110.512 -57.756] fr=18.500 to=18.500 | G00 X10.681 Y-57.756 | G00 Z18.500)
G01 F150.000 X110.512 Y-57.756 Z18.500
  (PullAndSweepHorizontallyFromTo [110.512 -57.756 18.500] [110.512 -57.756] s=25.000)
  (MillArc l=[110.512 -47.756] r=10.000 a0=270.000 a1=0.000 fr=18.500 to=18.500 p0=[110.512 -57.756] p1=[120.512 -47.756] | G00 X110.512 Y-57.756 | G00 Z18.500)
G03 F150.000 I0.000 J10.000 X120.512 Y-47.756 Z18.500
  (PullAndSweepHorizontallyFromTo [120.512 -47.756 18.500] [120.512 -47.756] s=25.000)
  (MillLine s=[120.512 -47.756] e=[120.512 -23.420] fr=18.500 to=18.500 | G00 X120.512 Y-47.756 | G00 Z18.500)
G01 F150.000 X120.512 Y-23.420 Z18.500
  (PullAndSweepHorizontallyFromTo [120.512 -23.420 18.500] [120.512 -23.420] s=25.000)
  (MillArc l=[110.512 -23.420] r=10.000 a0=0.000 a1=90.000 fr=18.500 to=18.500 p0=[120.512 -23.420] p1=[110.512 -13.420] | G00 X120.512 Y-23.420 | G00 Z18.500)
G03 F150.000 I-10.000 J0.000 X110.512 Y-13.420 Z18.500
  (PullAndSweepHorizontallyFromTo [110.512 -13.420 18.500] [110.512 -13.420] s=25.000)
  (MillLine s=[110.512 -13.420] e=[10.681 -13.420] fr=18.500 to=18.500 | G00 X110.512 Y-13.420 | G00 Z18.500)
G01 F150.000 X10.681 Y-13.420 Z18.500
  (PullAndSweepHorizontallyFromTo [10.681 -13.420 18.500] [10.681 -13.420] s=25.000)
    (DrillOrPullZFromTo 18.500 25.000)
G00 Z25.000
  (PullAndSweepHorizontallyFromTo [10.681 -13.420 25.000] [11.383 -20.908] s=25.000)
G00 X11.383 Y-20.908
  (PullAndSweepHorizontallyFromTo [11.383 -20.908 25.000] [11.383 -20.908] s=25.000)
    (DrillOrPullZFromTo 25.000 18.800)
G00 Z20.000
G01 F37.500 Z18.800
  (MillLine s=[11.383 -20.908] e=[4.251 -50.404] fr=18.800 to=18.800 | G00 X11.383 Y-20.908 | G00 Z18.800)
G01 F150.000 X4.251 Y-50.404 Z18.800
  (PullAndSweepHorizontallyFromTo [4.251 -50.404 18.800] [4.251 -50.404] s=25.000)
  (MillLine s=[4.251 -50.404] e=[8.804 -50.404] fr=18.800 to=18.800 | G00 X4.251 Y-50.404 | G00 Z18.800)
G01 F150.000 X8.804 Y-50.404 Z18.800
  (PullAndSweepHorizontallyFromTo [8.804 -50.404 18.800] [8.804 -50.404] s=25.000)
  (MillLine s=[8.804 -50.404] e=[12.173 -36.501] fr=18.800 to=18.800 | G00 X8.804 Y-50.404 | G00 Z18.800)
G01 F150.000 X12.173 Y-36.501 Z18.800
  (PullAndSweepHorizontallyFromTo [12.173 -36.501 18.800] [12.173 -36.501] s=25.000)
  (MillLine s=[12.173 -36.501] e=[29.805 -36.501] fr=18.800 to=18.800 | G00 X12.173 Y-36.501 | G00 Z18.800)
G01 F150.000 X29.805 Y-36.501 Z18.800
  (PullAndSweepHorizontallyFromTo [29.805 -36.501 18.800] [29.805 -36.501] s=25.000)
  (MillLine s=[29.805 -36.501] e=[26.459 -50.404] fr=18.800 to=18.800 | G00 X29.805 Y-36.501 | G00 Z18.800)
G01 F150.000 X26.459 Y-50.404 Z18.800
  (PullAndSweepHorizontallyFromTo [26.459 -50.404 18.800] [26.459 -50.404] s=25.000)
  (MillLine s=[26.459 -50.404] e=[31.013 -50.404] fr=18.800 to=18.800 | G00 X26.459 Y-50.404 | G00 Z18.800)
G01 F150.000 X31.013 Y-50.404 Z18.800
  (PullAndSweepHorizontallyFromTo [31.013 -50.404 18.800] [31.013 -50.404] s=25.000)
  (MillLine s=[31.013 -50.404] e=[38.121 -20.908] fr=18.800 to=18.800 | G00 X31.013 Y-50.404 | G00 Z18.800)
G01 F150.000 X38.121 Y-20.908 Z18.800
  (PullAndSweepHorizontallyFromTo [38.121 -20.908 18.800] [38.121 -20.908] s=25.000)
  (MillLine s=[38.121 -20.908] e=[33.568 -20.908] fr=18.800 to=18.800 | G00 X38.121 Y-20.908 | G00 Z18.800)
G01 F150.000 X33.568 Y-20.908 Z18.800
  (PullAndSweepHorizontallyFromTo [33.568 -20.908 18.800] [33.568 -20.908] s=25.000)
  (MillLine s=[33.568 -20.908] e=[30.618 -33.161] fr=18.800 to=18.800 | G00 X33.568 Y-20.908 | G00 Z18.800)
G01 F150.000 X30.618 Y-33.161 Z18.800
  (PullAndSweepHorizontallyFromTo [30.618 -33.161 18.800] [30.618 -33.161] s=25.000)
  (MillLine s=[30.618 -33.161] e=[12.962 -33.161] fr=18.800 to=18.800 | G00 X30.618 Y-33.161 | G00 Z18.800)
G01 F150.000 X12.962 Y-33.161 Z18.800
  (PullAndSweepHorizontallyFromTo [12.962 -33.161 18.800] [12.962 -33.161] s=25.000)
  (MillLine s=[12.962 -33.161] e=[15.913 -20.908] fr=18.800 to=18.800 | G00 X12.962 Y-33.161 | G00 Z18.800)
G01 F150.000 X15.913 Y-20.908 Z18.800
  (PullAndSweepHorizontallyFromTo [15.913 -20.908 18.800] [15.913 -20.908] s=25.000)
  (MillLine s=[15.913 -20.908] e=[11.383 -20.908] fr=18.800 to=18.800 | G00 X15.913 Y-20.908 | G00 Z18.800)
G01 F150.000 X11.383 Y-20.908 Z18.800
  (PullAndSweepHorizontallyFromTo [11.383 -20.908 18.800] [11.383 -20.908] s=25.000)
    (DrillOrPullZFromTo 18.800 18.500)
G01 F37.500 Z18.500
  (MillLine s=[11.383 -20.908] e=[4.251 -50.404] fr=18.500 to=18.500 | G00 X11.383 Y-20.908 | G00 Z18.500)
G01 F150.000 X4.251 Y-50.404 Z18.500
  (PullAndSweepHorizontallyFromTo [4.251 -50.404 18.500] [4.251 -50.404] s=25.000)
  (MillLine s=[4.251 -50.404] e=[8.804 -50.404] fr=18.500 to=18.500 | G00 X4.251 Y-50.404 | G00 Z18.500)
G01 F150.000 X8.804 Y-50.404 Z18.500
  (PullAndSweepHorizontallyFromTo [8.804 -50.404 18.500] [8.804 -50.404] s=25.000)
  (MillLine s=[8.804 -50.404] e=[12.173 -36.501] fr=18.500 to=18.500 | G00 X8.804 Y-50.404 | G00 Z18.500)
G01 F150.000 X12.173 Y-36.501 Z18.500
  (PullAndSweepHorizontallyFromTo [12.173 -36.501 18.500] [12.173 -36.501] s=25.000)
  (MillLine s=[12.173 -36.501] e=[29.805 -36.501] fr=18.500 to=18.500 | G00 X12.173 Y-36.501 | G00 Z18.500)
G01 F150.000 X29.805 Y-36.501 Z18.500
  (PullAndSweepHorizontallyFromTo [29.805 -36.501 18.500] [29.805 -36.501] s=25.000)
  (MillLine s=[29.805 -36.501] e=[26.459 -50.404] fr=18.500 to=18.500 | G00 X29.805 Y-36.501 | G00 Z18.500)
G01 F150.000 X26.459 Y-50.404 Z18.500
  (PullAndSweepHorizontallyFromTo [26.459 -50.404 18.500] [26.459 -50.404] s=25.000)
  (MillLine s=[26.459 -50.404] e=[31.013 -50.404] fr=18.500 to=18.500 | G00 X26.459 Y-50.404 | G00 Z18.500)
G01 F150.000 X31.013 Y-50.404 Z18.500
  (PullAndSweepHorizontallyFromTo [31.013 -50.404 18.500] [31.013 -50.404] s=25.000)
  (MillLine s=[31.013 -50.404] e=[38.121 -20.908] fr=18.500 to=18.500 | G00 X31.013 Y-50.404 | G00 Z18.500)
G01 F150.000 X38.121 Y-20.908 Z18.500
  (PullAndSweepHorizontallyFromTo [38.121 -20.908 18.500] [38.121 -20.908] s=25.000)
  (MillLine s=[38.121 -20.908] e=[33.568 -20.908] fr=18.500 to=18.500 | G00 X38.121 Y-20.908 | G00 Z18.500)
G01 F150.000 X33.568 Y-20.908 Z18.500
  (PullAndSweepHorizontallyFromTo [33.568 -20.908 18.500] [33.568 -20.908] s=25.000)
  (MillLine s=[33.568 -20.908] e=[30.618 -33.161] fr=18.500 to=18.500 | G00 X33.568 Y-20.908 | G00 Z18.500)
G01 F150.000 X30.618 Y-33.161 Z18.500
  (PullAndSweepHorizontallyFromTo [30.618 -33.161 18.500] [30.618 -33.161] s=25.000)
  (MillLine s=[30.618 -33.161] e=[12.962 -33.161] fr=18.500 to=18.500 | G00 X30.618 Y-33.161 | G00 Z18.500)
G01 F150.000 X12.962 Y-33.161 Z18.500
  (PullAndSweepHorizontallyFromTo [12.962 -33.161 18.500] [12.962 -33.161] s=25.000)
  (MillLine s=[12.962 -33.161] e=[15.913 -20.908] fr=18.500 to=18.500 | G00 X12.962 Y-33.161 | G00 Z18.500)
G01 F150.000 X15.913 Y-20.908 Z18.500
  (PullAndSweepHorizontallyFromTo [15.913 -20.908 18.500] [15.913 -20.908] s=25.000)
  (MillLine s=[15.913 -20.908] e=[11.383 -20.908] fr=18.500 to=18.500 | G00 X15.913 Y-20.908 | G00 Z18.500)
G01 F150.000 X11.383 Y-20.908 Z18.500
  (PullAndSweepHorizontallyFromTo [11.383 -20.908 18.500] [11.383 -20.908] s=25.000)
    (DrillOrPullZFromTo 18.500 25.000)
G00 Z25.000
  (PullAndSweepHorizontallyFromTo [11.383 -20.908 25.000] [45.804 -20.908] s=25.000)
G00 X45.804 Y-20.908
  (PullAndSweepHorizontallyFromTo [45.804 -20.908 25.000] [45.804 -20.908] s=25.000)
    (DrillOrPullZFromTo 25.000 18.800)
G00 Z20.000
G01 F37.500 Z18.800
  (MillLine s=[45.804 -20.908] e=[38.696 -50.404] fr=18.800 to=18.800 | G00 X45.804 Y-20.908 | G00 Z18.800)
G01 F150.000 X38.696 Y-50.404 Z18.800
  (PullAndSweepHorizontallyFromTo [38.696 -50.404 18.800] [38.696 -50.404] s=25.000)
  (MillLine s=[38.696 -50.404] e=[43.133 -50.404] fr=18.800 to=18.800 | G00 X38.696 Y-50.404 | G00 Z18.800)
G01 F150.000 X43.133 Y-50.404 Z18.800
  (PullAndSweepHorizontallyFromTo [43.133 -50.404 18.800] [43.133 -50.404] s=25.000)
  (MillLine s=[43.133 -50.404] e=[48.709 -27.248] fr=18.800 to=18.800 | G00 X43.133 Y-50.404 | G00 Z18.800)
G01 F150.000 X48.709 Y-27.248 Z18.800
  (PullAndSweepHorizontallyFromTo [48.709 -27.248 18.800] [48.709 -27.248] s=25.000)
  (MillLine s=[48.709 -27.248] e=[52.890 -50.404] fr=18.800 to=18.800 | G00 X48.709 Y-27.248 | G00 Z18.800)
G01 F150.000 X52.890 Y-50.404 Z18.800
  (PullAndSweepHorizontallyFromTo [52.890 -50.404 18.800] [52.890 -50.404] s=25.000)
  (MillLine s=[52.890 -50.404] e=[57.280 -50.404] fr=18.800 to=18.800 | G00 X52.890 Y-50.404 | G00 Z18.800)
G01 F150.000 X57.280 Y-50.404 Z18.800
  (PullAndSweepHorizontallyFromTo [57.280 -50.404 18.800] [57.280 -50.404] s=25.000)
  (MillLine s=[57.280 -50.404] e=[72.081 -27.888] fr=18.800 to=18.800 | G00 X57.280 Y-50.404 | G00 Z18.800)
G01 F150.000 X72.081 Y-27.888 Z18.800
  (PullAndSweepHorizontallyFromTo [72.081 -27.888 18.800] [72.081 -27.888] s=25.000)
  (MillLine s=[72.081 -27.888] e=[66.503 -50.404] fr=18.800 to=18.800 | G00 X72.081 Y-27.888 | G00 Z18.800)
G01 F150.000 X66.503 Y-50.404 Z18.800
  (PullAndSweepHorizontallyFromTo [66.503 -50.404 18.800] [66.503 -50.404] s=25.000)
  (MillLine s=[66.503 -50.404] e=[70.986 -50.404] fr=18.800 to=18.800 | G00 X66.503 Y-50.404 | G00 Z18.800)
G01 F150.000 X70.986 Y-50.404 Z18.800
  (PullAndSweepHorizontallyFromTo [70.986 -50.404 18.800] [70.986 -50.404] s=25.000)
  (MillLine s=[70.986 -50.404] e=[78.095 -20.908] fr=18.800 to=18.800 | G00 X70.986 Y-50.404 | G00 Z18.800)
G01 F150.000 X78.095 Y-20.908 Z18.800
  (PullAndSweepHorizontallyFromTo [78.095 -20.908 18.800] [78.095 -20.908] s=25.000)
  (MillLine s=[78.095 -20.908] e=[72.403 -20.908] fr=18.800 to=18.800 | G00 X78.095 Y-20.908 | G00 Z18.800)
G01 F150.000 X72.403 Y-20.908 Z18.800
  (PullAndSweepHorizontallyFromTo [72.403 -20.908 18.800] [72.403 -20.908] s=25.000)
  (MillLine s=[72.403 -20.908] e=[55.935 -46.104] fr=18.800 to=18.800 | G00 X72.403 Y-20.908 | G00 Z18.800)
G01 F150.000 X55.935 Y-46.104 Z18.800
  (PullAndSweepHorizontallyFromTo [55.935 -46.104 18.800] [55.935 -46.104] s=25.000)
  (MillLine s=[55.935 -46.104] e=[51.403 -20.908] fr=18.800 to=18.800 | G00 X55.935 Y-46.104 | G00 Z18.800)
G01 F150.000 X51.403 Y-20.908 Z18.800
  (PullAndSweepHorizontallyFromTo [51.403 -20.908 18.800] [51.403 -20.908] s=25.000)
  (MillLine s=[51.403 -20.908] e=[45.804 -20.908] fr=18.800 to=18.800 | G00 X51.403 Y-20.908 | G00 Z18.800)
G01 F150.000 X45.804 Y-20.908 Z18.800
  (PullAndSweepHorizontallyFromTo [45.804 -20.908 18.800] [45.804 -20.908] s=25.000)
    (DrillOrPullZFromTo 18.800 18.500)
G01 F37.500 Z18.500
  (MillLine s=[45.804 -20.908] e=[38.696 -50.404] fr=18.500 to=18.500 | G00 X45.804 Y-20.908 | G00 Z18.500)
G01 F150.000 X38.696 Y-50.404 Z18.500
  (PullAndSweepHorizontallyFromTo [38.696 -50.404 18.500] [38.696 -50.404] s=25.000)
  (MillLine s=[38.696 -50.404] e=[43.133 -50.404] fr=18.500 to=18.500 | G00 X38.696 Y-50.404 | G00 Z18.500)
G01 F150.000 X43.133 Y-50.404 Z18.500
  (PullAndSweepHorizontallyFromTo [43.133 -50.404 18.500] [43.133 -50.404] s=25.000)
  (MillLine s=[43.133 -50.404] e=[48.709 -27.248] fr=18.500 to=18.500 | G00 X43.133 Y-50.404 | G00 Z18.500)
G01 F150.000 X48.709 Y-27.248 Z18.500
  (PullAndSweepHorizontallyFromTo [48.709 -27.248 18.500] [48.709 -27.248] s=25.000)
  (MillLine s=[48.709 -27.248] e=[52.890 -50.404] fr=18.500 to=18.500 | G00 X48.709 Y-27.248 | G00 Z18.500)
G01 F150.000 X52.890 Y-50.404 Z18.500
  (PullAndSweepHorizontallyFromTo [52.890 -50.404 18.500] [52.890 -50.404] s=25.000)
  (MillLine s=[52.890 -50.404] e=[57.280 -50.404] fr=18.500 to=18.500 | G00 X52.890 Y-50.404 | G00 Z18.500)
G01 F150.000 X57.280 Y-50.404 Z18.500
  (PullAndSweepHorizontallyFromTo [57.280 -50.404 18.500] [57.280 -50.404] s=25.000)
  (MillLine s=[57.280 -50.404] e=[72.081 -27.888] fr=18.500 to=18.500 | G00 X57.280 Y-50.404 | G00 Z18.500)
G01 F150.000 X72.081 Y-27.888 Z18.500
  (PullAndSweepHorizontallyFromTo [72.081 -27.888 18.500] [72.081 -27.888] s=25.000)
  (MillLine s=[72.081 -27.888] e=[66.503 -50.404] fr=18.500 to=18.500 | G00 X72.081 Y-27.888 | G00 Z18.500)
G01 F150.000 X66.503 Y-50.404 Z18.500
  (PullAndSweepHorizontallyFromTo [66.503 -50.404 18.500] [66.503 -50.404] s=25.000)
  (MillLine s=[66.503 -50.404] e=[70.986 -50.404] fr=18.500 to=18.500 | G00 X66.503 Y-50.404 | G00 Z18.500)
G01 F150.000 X70.986 Y-50.404 Z18.500
  (PullAndSweepHorizontallyFromTo [70.986 -50.404 18.500] [70.986 -50.404] s=25.000)
  (MillLine s=[70.986 -50.404] e=[78.095 -20.908] fr=18.500 to=18.500 | G00 X70.986 Y-50.404 | G00 Z18.500)
G01 F150.000 X78.095 Y-20.908 Z18.500
  (PullAndSweepHorizontallyFromTo [78.095 -20.908 18.500] [78.095 -20.908] s=25.000)
  (MillLine s=[78.095 -20.908] e=[72.403 -20.908] fr=18.500 to=18.500 | G00 X78.095 Y-20.908 | G00 Z18.500)
G01 F150.000 X72.403 Y-20.908 Z18.500
  (PullAndSweepHorizontallyFromTo [72.403 -20.908 18.500] [72.403 -20.908] s=25.000)
  (MillLine s=[72.403 -20.908] e=[55.935 -46.104] fr=18.500 to=18.500 | G00 X72.403 Y-20.908 | G00 Z18.500)
G01 F150.000 X55.935 Y-46.104 Z18.500
  (PullAndSweepHorizontallyFromTo [55.935 -46.104 18.500] [55.935 -46.104] s=25.000)
  (MillLine s=[55.935 -46.104] e=[51.403 -20.908] fr=18.500 to=18.500 | G00 X55.935 Y-46.104 | G00 Z18.500)
G01 F150.000 X51.403 Y-20.908 Z18.500
  (PullAndSweepHorizontallyFromTo [51.403 -20.908 18.500] [51.403 -20.908] s=25.000)
  (MillLine s=[51.403 -20.908] e=[45.804 -20.908] fr=18.500 to=18.500 | G00 X51.403 Y-20.908 | G00 Z18.500)
G01 F150.000 X45.804 Y-20.908 Z18.500
  (PullAndSweepHorizontallyFromTo [45.804 -20.908 18.500] [45.804 -20.908] s=25.000)
    (DrillOrPullZFromTo 18.500 25.000)
G00 Z25.000
  (PullAndSweepHorizontallyFromTo [45.804 -20.908 25.000] [85.426 -20.908] s=25.000)
G00 X85.426 Y-20.908
  (PullAndSweepHorizontallyFromTo [85.426 -20.908 25.000] [85.426 -20.908] s=25.000)
    (DrillOrPullZFromTo 25.000 18.800)
G00 Z20.000
G01 F37.500 Z18.800
  (MillLine s=[85.426 -20.908] e=[78.317 -50.404] fr=18.800 to=18.800 | G00 X85.426 Y-20.908 | G00 Z18.800)
G01 F150.000 X78.317 Y-50.404 Z18.800
  (PullAndSweepHorizontallyFromTo [78.317 -50.404 18.800] [78.317 -50.404] s=25.000)
  (MillLine s=[78.317 -50.404] e=[82.754 -50.404] fr=18.800 to=18.800 | G00 X78.317 Y-50.404 | G00 Z18.800)
G01 F150.000 X82.754 Y-50.404 Z18.800
  (PullAndSweepHorizontallyFromTo [82.754 -50.404 18.800] [82.754 -50.404] s=25.000)
  (MillLine s=[82.754 -50.404] e=[88.330 -27.248] fr=18.800 to=18.800 | G00 X82.754 Y-50.404 | G00 Z18.800)
G01 F150.000 X88.330 Y-27.248 Z18.800
  (PullAndSweepHorizontallyFromTo [88.330 -27.248 18.800] [88.330 -27.248] s=25.000)
  (MillLine s=[88.330 -27.248] e=[92.511 -50.404] fr=18.800 to=18.800 | G00 X88.330 Y-27.248 | G00 Z18.800)
G01 F150.000 X92.511 Y-50.404 Z18.800
  (PullAndSweepHorizontallyFromTo [92.511 -50.404 18.800] [92.511 -50.404] s=25.000)
  (MillLine s=[92.511 -50.404] e=[96.902 -50.404] fr=18.800 to=18.800 | G00 X92.511 Y-50.404 | G00 Z18.800)
G01 F150.000 X96.902 Y-50.404 Z18.800
  (PullAndSweepHorizontallyFromTo [96.902 -50.404 18.800] [96.902 -50.404] s=25.000)
  (MillLine s=[96.902 -50.404] e=[111.703 -27.888] fr=18.800 to=18.800 | G00 X96.902 Y-50.404 | G00 Z18.800)
G01 F150.000 X111.703 Y-27.888 Z18.800
  (PullAndSweepHorizontallyFromTo [111.703 -27.888 18.800] [111.703 -27.888] s=25.000)
  (MillLine s=[111.703 -27.888] e=[106.124 -50.404] fr=18.800 to=18.800 | G00 X111.703 Y-27.888 | G00 Z18.800)
G01 F150.000 X106.124 Y-50.404 Z18.800
  (PullAndSweepHorizontallyFromTo [106.124 -50.404 18.800] [106.124 -50.404] s=25.000)
  (MillLine s=[106.124 -50.404] e=[110.608 -50.404] fr=18.800 to=18.800 | G00 X106.124 Y-50.404 | G00 Z18.800)
G01 F150.000 X110.608 Y-50.404 Z18.800
  (PullAndSweepHorizontallyFromTo [110.608 -50.404 18.800] [110.608 -50.404] s=25.000)
  (MillLine s=[110.608 -50.404] e=[117.716 -20.908] fr=18.800 to=18.800 | G00 X110.608 Y-50.404 | G00 Z18.800)
G01 F150.000 X117.716 Y-20.908 Z18.800
  (PullAndSweepHorizontallyFromTo [117.716 -20.908 18.800] [117.716 -20.908] s=25.000)
  (MillLine s=[117.716 -20.908] e=[112.025 -20.908] fr=18.800 to=18.800 | G00 X117.716 Y-20.908 | G00 Z18.800)
G01 F150.000 X112.025 Y-20.908 Z18.800
  (PullAndSweepHorizontallyFromTo [112.025 -20.908 18.800] [112.025 -20.908] s=25.000)
  (MillLine s=[112.025 -20.908] e=[95.556 -46.104] fr=18.800 to=18.800 | G00 X112.025 Y-20.908 | G00 Z18.800)
G01 F150.000 X95.556 Y-46.104 Z18.800
  (PullAndSweepHorizontallyFromTo [95.556 -46.104 18.800] [95.556 -46.104] s=25.000)
  (MillLine s=[95.556 -46.104] e=[91.024 -20.908] fr=18.800 to=18.800 | G00 X95.556 Y-46.104 | G00 Z18.800)
G01 F150.000 X91.024 Y-20.908 Z18.800
  (PullAndSweepHorizontallyFromTo [91.024 -20.908 18.800] [91.024 -20.908] s=25.000)
  (MillLine s=[91.024 -20.908] e=[85.426 -20.908] fr=18.800 to=18.800 | G00 X91.024 Y-20.908 | G00 Z18.800)
G01 F150.000 X85.426 Y-20.908 Z18.800
  (PullAndSweepHorizontallyFromTo [85.426 -20.908 18.800] [85.426 -20.908] s=25.000)
    (DrillOrPullZFromTo 18.800 18.500)
G01 F37.500 Z18.500
  (MillLine s=[85.426 -20.908] e=[78.317 -50.404] fr=18.500 to=18.500 | G00 X85.426 Y-20.908 | G00 Z18.500)
G01 F150.000 X78.317 Y-50.404 Z18.500
  (PullAndSweepHorizontallyFromTo [78.317 -50.404 18.500] [78.317 -50.404] s=25.000)
  (MillLine s=[78.317 -50.404] e=[82.754 -50.404] fr=18.500 to=18.500 | G00 X78.317 Y-50.404 | G00 Z18.500)
G01 F150.000 X82.754 Y-50.404 Z18.500
  (PullAndSweepHorizontallyFromTo [82.754 -50.404 18.500] [82.754 -50.404] s=25.000)
  (MillLine s=[82.754 -50.404] e=[88.330 -27.248] fr=18.500 to=18.500 | G00 X82.754 Y-50.404 | G00 Z18.500)
G01 F150.000 X88.330 Y-27.248 Z18.500
  (PullAndSweepHorizontallyFromTo [88.330 -27.248 18.500] [88.330 -27.248] s=25.000)
  (MillLine s=[88.330 -27.248] e=[92.511 -50.404] fr=18.500 to=18.500 | G00 X88.330 Y-27.248 | G00 Z18.500)
G01 F150.000 X92.511 Y-50.404 Z18.500
  (PullAndSweepHorizontallyFromTo [92.511 -50.404 18.500] [92.511 -50.404] s=25.000)
  (MillLine s=[92.511 -50.404] e=[96.902 -50.404] fr=18.500 to=18.500 | G00 X92.511 Y-50.404 | G00 Z18.500)
G01 F150.000 X96.902 Y-50.404 Z18.500
  (PullAndSweepHorizontallyFromTo [96.902 -50.404 18.500] [96.902 -50.404] s=25.000)
  (MillLine s=[96.902 -50.404] e=[111.703 -27.888] fr=18.500 to=18.500 | G00 X96.902 Y-50.404 | G00 Z18.500)
G01 F150.000 X111.703 Y-27.888 Z18.500
  (PullAndSweepHorizontallyFromTo [111.703 -27.888 18.500] [111.703 -27.888] s=25.000)
  (MillLine s=[111.703 -27.888] e=[106.124 -50.404] fr=18.500 to=18.500 | G00 X111.703 Y-27.888 | G00 Z18.500)
G01 F150.000 X106.124 Y-50.404 Z18.500
  (PullAndSweepHorizontallyFromTo [106.124 -50.404 18.500] [106.124 -50.404] s=25.000)
  (MillLine s=[106.124 -50.404] e=[110.608 -50.404] fr=18.500 to=18.500 | G00 X106.124 Y-50.404 | G00 Z18.500)
G01 F150.000 X110.608 Y-50.404 Z18.500
  (PullAndSweepHorizontallyFromTo [110.608 -50.404 18.500] [110.608 -50.404] s=25.000)
  (MillLine s=[110.608 -50.404] e=[117.716 -20.908] fr=18.500 to=18.500 | G00 X110.608 Y-50.404 | G00 Z18.500)
G01 F150.000 X117.716 Y-20.908 Z18.500
  (PullAndSweepHorizontallyFromTo [117.716 -20.908 18.500] [117.716 -20.908] s=25.000)
  (MillLine s=[117.716 -20.908] e=[112.025 -20.908] fr=18.500 to=18.500 | G00 X117.716 Y-20.908 | G00 Z18.500)
G01 F150.000 X112.025 Y-20.908 Z18.500
  (PullAndSweepHorizontallyFromTo [112.025 -20.908 18.500] [112.025 -20.908] s=25.000)
  (MillLine s=[112.025 -20.908] e=[95.556 -46.104] fr=18.500 to=18.500 | G00 X112.025 Y-20.908 | G00 Z18.500)
G01 F150.000 X95.556 Y-46.104 Z18.500
  (PullAndSweepHorizontallyFromTo [95.556 -46.104 18.500] [95.556 -46.104] s=25.000)
  (MillLine s=[95.556 -46.104] e=[91.024 -20.908] fr=18.500 to=18.500 | G00 X95.556 Y-46.104 | G00 Z18.500)
G01 F150.000 X91.024 Y-20.908 Z18.500
  (PullAndSweepHorizontallyFromTo [91.024 -20.908 18.500] [91.024 -20.908] s=25.000)
  (MillLine s=[91.024 -20.908] e=[85.426 -20.908] fr=18.500 to=18.500 | G00 X91.024 Y-20.908 | G00 Z18.500)
G01 F150.000 X85.426 Y-20.908 Z18.500
  (PullAndSweepHorizontallyFromTo [85.426 -20.908 18.500] [85.426 -20.908] s=25.000)
    (DrillOrPullZFromTo 18.500 25.000)
G00 Z25.000
  (PullAndSweepHorizontallyFromTo [85.426 -20.908 25.000] [57.687 0.000] s=25.000)
G00 X57.687 Y0.000
G00 Z25.000
  (Fräslänge:    1912 mm   ca. 18 min)
  (Bohrungen:       6 mm   ca.  1 min)
  (Leerfahrten:   179 mm   ca.  1 min)
  (Summe:        2098 mm   ca. 19 min)
  (Befehlszahl: 115)
M30
%");
    }

    [TestMethod]
    public void TestMethod14_HelixesWithDrill() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s5", "/g99", "/j90", "8999.14P.dxf"]));
        Compare("8999.14P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.14P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
  (Model 8999.14P[8999.14P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 5.000] [1.950 -3.302] s=5.000)
    (DrillOrPullZFromTo 5.000 5.000)
G00 Z5.000
G00 X1.950 Y-3.302
  (PullAndSweepHorizontallyFromTo [1.950 -3.302 5.000] [1.950 -3.302] s=5.000)
    (DrillOrPullZFromTo 5.000 1.600)
G00 Z2.000
G01 F99.000 Z1.600
  (MillLine s=[1.950 -3.302] e=[1.950 -10.524] fr=1.600 to=1.600 | G00 X1.950 Y-3.302 | G00 Z1.600)
G01 F150.000 X1.950 Y-10.524 Z1.600
  (PullAndSweepHorizontallyFromTo [1.950 -10.524 1.600] [1.950 -10.524] s=5.000)
  (MillLine s=[1.950 -10.524] e=[6.159 -10.524] fr=1.600 to=1.600 | G00 X1.950 Y-10.524 | G00 Z1.600)
G01 F150.000 X6.159 Y-10.524 Z1.600
  (PullAndSweepHorizontallyFromTo [6.159 -10.524 1.600] [6.159 -10.524] s=5.000)
  (MillLine s=[6.159 -10.524] e=[6.159 -3.302] fr=1.600 to=1.600 | G00 X6.159 Y-10.524 | G00 Z1.600)
G01 F150.000 X6.159 Y-3.302 Z1.600
  (PullAndSweepHorizontallyFromTo [6.159 -3.302 1.600] [6.159 -3.302] s=5.000)
  (MillLine s=[6.159 -3.302] e=[1.950 -3.302] fr=1.600 to=1.600 | G00 X6.159 Y-3.302 | G00 Z1.600)
G01 F150.000 X1.950 Y-3.302 Z1.600
  (PullAndSweepHorizontallyFromTo [1.950 -3.302 1.600] [1.950 -3.302] s=5.000)
    (DrillOrPullZFromTo 1.600 5.000)
G00 Z5.000
  (PullAndSweepHorizontallyFromTo [1.950 -3.302 5.000] [0.000 -13.877] s=5.000)
G00 X0.000 Y-13.877
  (Drill l=[0.000 -13.877])
    (DrillOrPullZFromTo 5.000 -0.100)
G00 Z2.000
G01 F99.000 Z-0.100
  (PullAndSweepHorizontallyFromTo [0.000 -13.877 -0.100] [10.000 -13.877] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X10.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[10.000 -13.877] r=1.050)
G00 X10.000 Y-13.927
    (MillSemiCircle l=2.000)
G02 F102.336 I0 J0.050 X10.000 Y-13.827 Z1.400
G02 F102.336 I0 J-0.050 X10.000 Y-13.927 Z0.800
    (MillSemiCircle l=0.800)
G02 F102.336 I0 J0.050 X10.000 Y-13.827 Z0.200
G02 F102.336 I0 J-0.050 X10.000 Y-13.927 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F102.336 I0 J0.050 X10.000 Y-13.827 Z-0.100
G02 F102.336 I0 J-0.050 X10.000 Y-13.927 Z-0.100
G00 X10.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [10.000 -13.877 -0.100] [20.000 -13.877] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X20.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[20.000 -13.877] r=1.100)
G00 X20.000 Y-13.977
    (MillSemiCircle l=2.000)
G02 F111.750 I0 J0.100 X20.000 Y-13.777 Z1.400
G02 F111.750 I0 J-0.100 X20.000 Y-13.977 Z0.800
    (MillSemiCircle l=0.800)
G02 F111.750 I0 J0.100 X20.000 Y-13.777 Z0.200
G02 F111.750 I0 J-0.100 X20.000 Y-13.977 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F111.750 I0 J0.100 X20.000 Y-13.777 Z-0.100
G02 F111.750 I0 J-0.100 X20.000 Y-13.977 Z-0.100
G00 X20.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [20.000 -13.877 -0.100] [28.452 -3.302] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X28.452 Y-3.302
  (PullAndSweepHorizontallyFromTo [28.452 -3.302 5.000] [28.452 -3.302] s=5.000)
    (DrillOrPullZFromTo 5.000 1.600)
G00 Z2.000
G01 F99.000 Z1.600
  (MillLine s=[28.452 -3.302] e=[31.497 -3.302] fr=1.600 to=1.600 | G00 X28.452 Y-3.302 | G00 Z1.600)
G01 F150.000 X31.497 Y-3.302 Z1.600
  (PullAndSweepHorizontallyFromTo [31.497 -3.302 1.600] [31.497 -3.302] s=5.000)
  (MillLine s=[31.497 -3.302] e=[28.612 -6.666] fr=1.600 to=1.600 | G00 X31.497 Y-3.302 | G00 Z1.600)
G01 F150.000 X28.612 Y-6.666 Z1.600
  (PullAndSweepHorizontallyFromTo [28.612 -6.666 1.600] [28.612 -6.666] s=5.000)
  (MillLine s=[28.612 -6.666] e=[31.817 -8.749] fr=1.600 to=1.600 | G00 X28.612 Y-6.666 | G00 Z1.600)
G01 F150.000 X31.817 Y-8.749 Z1.600
  (PullAndSweepHorizontallyFromTo [31.817 -8.749 1.600] [31.817 -8.749] s=5.000)
  (MillLine s=[31.817 -8.749] e=[28.452 -10.192] fr=1.600 to=1.600 | G00 X31.817 Y-8.749 | G00 Z1.600)
G01 F150.000 X28.452 Y-10.192 Z1.600
  (PullAndSweepHorizontallyFromTo [28.452 -10.192 1.600] [28.452 -10.192] s=5.000)
    (DrillOrPullZFromTo 1.600 5.000)
G00 Z5.000
  (PullAndSweepHorizontallyFromTo [28.452 -10.192 5.000] [26.516 -10.341] s=5.000)
G00 X26.516 Y-10.341
  (Drill l=[26.516 -10.341])
    (DrillOrPullZFromTo 5.000 1.600)
G00 Z2.000
G01 F99.000 Z1.600
  (PullAndSweepHorizontallyFromTo [26.516 -10.341 1.600] [30.000 -13.877] s=5.000)
    (DrillOrPullZFromTo 1.600 5.000)
G00 Z5.000
G00 X30.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[30.000 -13.877] r=1.150)
G00 X30.000 Y-14.027
    (MillSemiCircle l=2.000)
G02 F125.884 I0 J0.150 X30.000 Y-13.727 Z1.400
G02 F125.884 I0 J-0.150 X30.000 Y-14.027 Z0.800
    (MillSemiCircle l=0.800)
G02 F125.884 I0 J0.150 X30.000 Y-13.727 Z0.200
G02 F125.884 I0 J-0.150 X30.000 Y-14.027 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F125.884 I0 J0.150 X30.000 Y-13.727 Z-0.100
G02 F125.884 I0 J-0.150 X30.000 Y-14.027 Z-0.100
G00 X30.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [30.000 -13.877 -0.100] [40.000 -13.877] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X40.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[40.000 -13.877] r=1.200)
G00 X40.000 Y-14.077
    (MillSemiCircle l=2.000)
G02 F143.349 I0 J0.200 X40.000 Y-13.677 Z1.400
G02 F143.349 I0 J-0.200 X40.000 Y-14.077 Z0.800
    (MillSemiCircle l=0.800)
G02 F143.349 I0 J0.200 X40.000 Y-13.677 Z0.200
G02 F143.349 I0 J-0.200 X40.000 Y-14.077 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F143.349 I0 J0.200 X40.000 Y-13.677 Z-0.100
G02 F143.349 I0 J-0.200 X40.000 Y-14.077 Z-0.100
G00 X40.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [40.000 -13.877 -0.100] [51.497 -3.302] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X51.497 Y-3.302
  (PullAndSweepHorizontallyFromTo [51.497 -3.302 5.000] [51.497 -3.302] s=5.000)
    (DrillOrPullZFromTo 5.000 1.600)
G00 Z2.000
G01 F99.000 Z1.600
  (MillLine s=[51.497 -3.302] e=[48.452 -3.302] fr=1.600 to=1.600 | G00 X51.497 Y-3.302 | G00 Z1.600)
G01 F150.000 X48.452 Y-3.302 Z1.600
  (PullAndSweepHorizontallyFromTo [48.452 -3.302 1.600] [48.452 -3.302] s=5.000)
  (MillLine s=[48.452 -3.302] e=[48.612 -6.666] fr=1.600 to=1.600 | G00 X48.452 Y-3.302 | G00 Z1.600)
G01 F150.000 X48.612 Y-6.666 Z1.600
  (PullAndSweepHorizontallyFromTo [48.612 -6.666 1.600] [48.612 -6.666] s=5.000)
  (MillLine s=[48.612 -6.666] e=[51.817 -8.749] fr=1.600 to=1.600 | G00 X48.612 Y-6.666 | G00 Z1.600)
G01 F150.000 X51.817 Y-8.749 Z1.600
  (PullAndSweepHorizontallyFromTo [51.817 -8.749 1.600] [51.817 -8.749] s=5.000)
  (MillLine s=[51.817 -8.749] e=[48.452 -10.192] fr=1.600 to=1.600 | G00 X51.817 Y-8.749 | G00 Z1.600)
G01 F150.000 X48.452 Y-10.192 Z1.600
  (PullAndSweepHorizontallyFromTo [48.452 -10.192 1.600] [48.452 -10.192] s=5.000)
    (DrillOrPullZFromTo 1.600 5.000)
G00 Z5.000
  (PullAndSweepHorizontallyFromTo [48.452 -10.192 5.000] [46.516 -10.341] s=5.000)
G00 X46.516 Y-10.341
  (Drill l=[46.516 -10.341])
    (DrillOrPullZFromTo 5.000 1.600)
G00 Z2.000
G01 F99.000 Z1.600
  (PullAndSweepHorizontallyFromTo [46.516 -10.341 1.600] [50.000 -13.877] s=5.000)
    (DrillOrPullZFromTo 1.600 5.000)
G00 Z5.000
G00 X50.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[50.000 -13.877] r=1.250)
G00 X50.000 Y-14.127
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J0.250 X50.000 Y-13.627 Z1.400
G02 F150.000 I0 J-0.250 X50.000 Y-14.127 Z0.800
    (MillSemiCircle l=0.800)
G02 F150.000 I0 J0.250 X50.000 Y-13.627 Z0.200
G02 F150.000 I0 J-0.250 X50.000 Y-14.127 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F150.000 I0 J0.250 X50.000 Y-13.627 Z-0.100
G02 F150.000 I0 J-0.250 X50.000 Y-14.127 Z-0.100
G00 X50.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [50.000 -13.877 -0.100] [60.000 -13.877] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X60.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[60.000 -13.877] r=1.300)
G00 X60.000 Y-14.177
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J0.300 X60.000 Y-13.577 Z1.400
G02 F150.000 I0 J-0.300 X60.000 Y-14.177 Z0.800
    (MillSemiCircle l=0.800)
G02 F150.000 I0 J0.300 X60.000 Y-13.577 Z0.200
G02 F150.000 I0 J-0.300 X60.000 Y-14.177 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F150.000 I0 J0.300 X60.000 Y-13.577 Z-0.100
G02 F150.000 I0 J-0.300 X60.000 Y-14.177 Z-0.100
G00 X60.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [60.000 -13.877 -0.100] [70.000 -13.877] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X70.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[70.000 -13.877] r=1.350)
G00 X70.000 Y-14.227
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J0.350 X70.000 Y-13.527 Z1.400
G02 F150.000 I0 J-0.350 X70.000 Y-14.227 Z0.800
    (MillSemiCircle l=0.800)
G02 F150.000 I0 J0.350 X70.000 Y-13.527 Z0.200
G02 F150.000 I0 J-0.350 X70.000 Y-14.227 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F150.000 I0 J0.350 X70.000 Y-13.527 Z-0.100
G02 F150.000 I0 J-0.350 X70.000 Y-14.227 Z-0.100
G00 X70.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [70.000 -13.877 -0.100] [80.000 -13.877] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X80.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[80.000 -13.877] r=1.400)
G00 X80.000 Y-14.277
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J0.400 X80.000 Y-13.477 Z1.400
G02 F150.000 I0 J-0.400 X80.000 Y-14.277 Z0.800
    (MillSemiCircle l=0.800)
G02 F150.000 I0 J0.400 X80.000 Y-13.477 Z0.200
G02 F150.000 I0 J-0.400 X80.000 Y-14.277 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F150.000 I0 J0.400 X80.000 Y-13.477 Z-0.100
G02 F150.000 I0 J-0.400 X80.000 Y-14.277 Z-0.100
G00 X80.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [80.000 -13.877 -0.100] [90.000 -13.877] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X90.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[90.000 -13.877] r=1.450)
G00 X90.000 Y-14.327
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J0.450 X90.000 Y-13.427 Z1.400
G02 F150.000 I0 J-0.450 X90.000 Y-14.327 Z0.800
    (MillSemiCircle l=0.800)
G02 F150.000 I0 J0.450 X90.000 Y-13.427 Z0.200
G02 F150.000 I0 J-0.450 X90.000 Y-14.327 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F150.000 I0 J0.450 X90.000 Y-13.427 Z-0.100
G02 F150.000 I0 J-0.450 X90.000 Y-14.327 Z-0.100
G00 X90.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [90.000 -13.877 -0.100] [94.057 -4.728] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X94.057 Y-4.728
  (PullAndSweepHorizontallyFromTo [94.057 -4.728 5.000] [94.057 -4.728] s=5.000)
    (DrillOrPullZFromTo 5.000 1.600)
G00 Z2.000
G01 F99.000 Z1.600
  (MillLine s=[94.057 -4.728] e=[97.102 -4.728] fr=1.600 to=1.600 | G00 X94.057 Y-4.728 | G00 Z1.600)
G01 F150.000 X97.102 Y-4.728 Z1.600
  (PullAndSweepHorizontallyFromTo [97.102 -4.728 1.600] [97.102 -4.728] s=5.000)
  (MillLine s=[97.102 -4.728] e=[94.217 -8.093] fr=1.600 to=1.600 | G00 X97.102 Y-4.728 | G00 Z1.600)
G01 F150.000 X94.217 Y-8.093 Z1.600
  (PullAndSweepHorizontallyFromTo [94.217 -8.093 1.600] [94.217 -8.093] s=5.000)
  (MillLine s=[94.217 -8.093] e=[97.422 -10.176] fr=1.600 to=1.600 | G00 X94.217 Y-8.093 | G00 Z1.600)
G01 F150.000 X97.422 Y-10.176 Z1.600
  (PullAndSweepHorizontallyFromTo [97.422 -10.176 1.600] [97.422 -10.176] s=5.000)
  (MillLine s=[97.422 -10.176] e=[94.057 -11.618] fr=1.600 to=1.600 | G00 X97.422 Y-10.176 | G00 Z1.600)
G01 F150.000 X94.057 Y-11.618 Z1.600
  (PullAndSweepHorizontallyFromTo [94.057 -11.618 1.600] [94.057 -11.618] s=5.000)
    (DrillOrPullZFromTo 1.600 5.000)
G00 Z5.000
  (PullAndSweepHorizontallyFromTo [94.057 -11.618 5.000] [100.000 -13.877] s=5.000)
G00 X100.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[100.000 -13.877] r=1.500)
G00 X100.000 Y-14.377
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J0.500 X100.000 Y-13.377 Z1.400
G02 F150.000 I0 J-0.500 X100.000 Y-14.377 Z0.800
    (MillSemiCircle l=0.800)
G02 F150.000 I0 J0.500 X100.000 Y-13.377 Z0.200
G02 F150.000 I0 J-0.500 X100.000 Y-14.377 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F150.000 I0 J0.500 X100.000 Y-13.377 Z-0.100
G02 F150.000 I0 J-0.500 X100.000 Y-14.377 Z-0.100
G00 X100.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [100.000 -13.877 -0.100] [110.000 -13.877] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X110.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[110.000 -13.877] r=2.000)
G00 X110.000 Y-14.877
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J1.000 X110.000 Y-12.877 Z1.400
G02 F150.000 I0 J-1.000 X110.000 Y-14.877 Z0.800
    (MillSemiCircle l=0.800)
G02 F150.000 I0 J1.000 X110.000 Y-12.877 Z0.200
G02 F150.000 I0 J-1.000 X110.000 Y-14.877 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F150.000 I0 J1.000 X110.000 Y-12.877 Z-0.100
G02 F150.000 I0 J-1.000 X110.000 Y-14.877 Z-0.100
G00 X110.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [110.000 -13.877 -0.100] [120.000 -13.877] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X120.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[120.000 -13.877] r=2.500)
G00 X120.000 Y-15.377
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J1.500 X120.000 Y-12.377 Z1.400
G02 F150.000 I0 J-1.500 X120.000 Y-15.377 Z0.800
    (MillSemiCircle l=0.800)
G02 F150.000 I0 J1.500 X120.000 Y-12.377 Z0.200
G02 F150.000 I0 J-1.500 X120.000 Y-15.377 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F150.000 I0 J1.500 X120.000 Y-12.377 Z-0.100
G02 F150.000 I0 J-1.500 X120.000 Y-15.377 Z-0.100
G00 Z5.000
; G00 X120.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [120.000 -13.877 5.000] [130.000 -13.877] s=5.000)
G00 X130.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[130.000 -13.877] r=3.000)
G00 X130.000 Y-15.877
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J2.000 X130.000 Y-11.877 Z1.400
G02 F150.000 I0 J-2.000 X130.000 Y-15.877 Z0.800
    (MillSemiCircle l=0.800)
G02 F150.000 I0 J2.000 X130.000 Y-11.877 Z0.200
G02 F150.000 I0 J-2.000 X130.000 Y-15.877 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F150.000 I0 J2.000 X130.000 Y-11.877 Z-0.100
G02 F150.000 I0 J-2.000 X130.000 Y-15.877 Z-0.100
G00 Z5.000
; G00 X130.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [130.000 -13.877 5.000] [135.501 -9.000] s=5.000)
G00 X135.501 Y-9.000
  (PullAndSweepHorizontallyFromTo [135.501 -9.000 5.000] [135.501 -9.000] s=5.000)
    (DrillOrPullZFromTo 5.000 1.600)
G00 Z2.000
G01 F99.000 Z1.600
  (MillLine s=[135.501 -9.000] e=[138.705 -11.083] fr=1.600 to=1.600 | G00 X135.501 Y-9.000 | G00 Z1.600)
G01 F150.000 X138.705 Y-11.083 Z1.600
  (PullAndSweepHorizontallyFromTo [138.705 -11.083 1.600] [138.705 -11.083] s=5.000)
  (MillLine s=[138.705 -11.083] e=[135.341 -12.525] fr=1.600 to=1.600 | G00 X138.705 Y-11.083 | G00 Z1.600)
G01 F150.000 X135.341 Y-12.525 Z1.600
  (PullAndSweepHorizontallyFromTo [135.341 -12.525 1.600] [135.341 -12.525] s=5.000)
  (MillLine s=[135.341 -12.525] e=[135.341 -5.635] fr=1.600 to=1.600 | G00 X135.341 Y-12.525 | G00 Z1.600)
G01 F150.000 X135.341 Y-5.635 Z1.600
  (PullAndSweepHorizontallyFromTo [135.341 -5.635 1.600] [135.341 -5.635] s=5.000)
  (MillLine s=[135.341 -5.635] e=[138.385 -5.635] fr=1.600 to=1.600 | G00 X135.341 Y-5.635 | G00 Z1.600)
G01 F150.000 X138.385 Y-5.635 Z1.600
  (PullAndSweepHorizontallyFromTo [138.385 -5.635 1.600] [138.385 -5.635] s=5.000)
    (DrillOrPullZFromTo 1.600 5.000)
G00 Z5.000
  (PullAndSweepHorizontallyFromTo [138.385 -5.635 5.000] [130.000 -4.877] s=5.000)
G00 X130.000 Y-4.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[130.000 -4.877] r=1.500)
G00 X130.000 Y-5.377
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J0.500 X130.000 Y-4.377 Z1.600
G02 F150.000 I0 J-0.500 X130.000 Y-5.377 Z1.600
    (MillSemiCircle l=1.600)
G02 F150.000 I0 J0.500 X130.000 Y-4.377 Z1.600
G02 F150.000 I0 J-0.500 X130.000 Y-5.377 Z1.600
G00 X130.000 Y-4.877
    (DrillOrPullZFromTo 1.600 4.000)
G00 Z4.000
  (MillHelix l=[130.000 -4.877] r=3.000)
G00 X130.000 Y-6.877
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J2.000 X130.000 Y-2.877 Z1.600
G02 F150.000 I0 J-2.000 X130.000 Y-6.877 Z1.600
    (MillSemiCircle l=1.600)
G02 F150.000 I0 J2.000 X130.000 Y-2.877 Z1.600
G02 F150.000 I0 J-2.000 X130.000 Y-6.877 Z1.600
G00 Z5.000
; G00 X130.000 Y-4.877
  (PullAndSweepHorizontallyFromTo [130.000 -4.877 5.000] [120.000 -4.877] s=5.000)
G00 X120.000 Y-4.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[120.000 -4.877] r=2.500)
G00 X120.000 Y-6.377
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J1.500 X120.000 Y-3.377 Z1.500
G02 F150.000 I0 J-1.500 X120.000 Y-6.377 Z1.500
    (MillSemiCircle l=1.500)
G02 F150.000 I0 J1.500 X120.000 Y-3.377 Z1.500
G02 F150.000 I0 J-1.500 X120.000 Y-6.377 Z1.500
G00 Z5.000
; G00 X120.000 Y-4.877
  (PullAndSweepHorizontallyFromTo [120.000 -4.877 5.000] [110.000 -4.877] s=5.000)
G00 X110.000 Y-4.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[110.000 -4.877] r=2.000)
G00 X110.000 Y-5.877
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J1.000 X110.000 Y-3.877 Z1.750
G02 F150.000 I0 J-1.000 X110.000 Y-5.877 Z1.500
    (MillSemiCircle l=1.500)
G02 F150.000 I0 J1.000 X110.000 Y-3.877 Z1.250
G02 F150.000 I0 J-1.000 X110.000 Y-5.877 Z1.000
    (MillSemiCircle l=1.000)
G02 F150.000 I0 J1.000 X110.000 Y-3.877 Z0.800
G02 F150.000 I0 J-1.000 X110.000 Y-5.877 Z0.800
    (MillSemiCircle l=0.800)
G02 F150.000 I0 J1.000 X110.000 Y-3.877 Z0.800
G02 F150.000 I0 J-1.000 X110.000 Y-5.877 Z0.800
G00 X110.000 Y-4.877
  (PullAndSweepHorizontallyFromTo [110.000 -4.877 0.800] [100.000 -4.877] s=5.000)
    (DrillOrPullZFromTo 0.800 5.000)
G00 Z5.000
G00 X100.000 Y-4.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[100.000 -4.877] r=1.500)
G00 X100.000 Y-5.377
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J0.500 X100.000 Y-4.377 Z1.600
G02 F150.000 I0 J-0.500 X100.000 Y-5.377 Z1.600
    (MillSemiCircle l=1.600)
G02 F150.000 I0 J0.500 X100.000 Y-4.377 Z1.600
G02 F150.000 I0 J-0.500 X100.000 Y-5.377 Z1.600
G00 X100.000 Y-4.877
  (PullAndSweepHorizontallyFromTo [100.000 -4.877 1.600] [100.000 0.000] s=5.000)
    (DrillOrPullZFromTo 1.600 5.000)
G00 Z5.000
G00 X100.000 Y0.000
G00 Z5.000
  (Fräslänge:     302 mm   ca.  3 min)
  (Bohrungen:       5 mm   ca.  1 min)
  (Leerfahrten:   396 mm   ca.  2 min)
  (Summe:         704 mm   ca.  5 min)
  (Befehlszahl: 241)
M30
%");
    }

    [TestMethod]
    public void TestMethod14_HelixesWithZigZag() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s5", "/g99", "8999.14P.dxf"]));
        Compare("8999.14P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.14P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
  (Model 8999.14P[8999.14P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 5.000] [1.950 -3.302] s=5.000)
    (DrillOrPullZFromTo 5.000 5.000)
G00 Z5.000
G00 X1.950 Y-3.302
  (PullAndSweepHorizontallyFromTo [1.950 -3.302 5.000] [1.950 -3.302] s=5.000)
    (DrillOrPullZFromTo 5.000 1.600)
G00 Z2.000
  (MillLine s=[1.950 -3.302] e=[1.950 -6.704] fr=2.000 to=1.800 | G00 X1.950 Y-3.302 | G00 Z2.000)
G01 F150.000 X1.950 Y-6.704 Z1.800
  (MillLine s=[1.950 -6.704] e=[1.950 -3.302] fr=1.800 to=1.600 | G00 X1.950 Y-6.704 | G00 Z1.800)
G01 F150.000 X1.950 Y-3.302 Z1.600
  (MillLine s=[1.950 -3.302] e=[1.950 -10.524] fr=1.600 to=1.600 | G00 X1.950 Y-3.302 | G00 Z1.600)
G01 F150.000 X1.950 Y-10.524 Z1.600
  (PullAndSweepHorizontallyFromTo [1.950 -10.524 1.600] [1.950 -10.524] s=5.000)
  (MillLine s=[1.950 -10.524] e=[6.159 -10.524] fr=1.600 to=1.600 | G00 X1.950 Y-10.524 | G00 Z1.600)
G01 F150.000 X6.159 Y-10.524 Z1.600
  (PullAndSweepHorizontallyFromTo [6.159 -10.524 1.600] [6.159 -10.524] s=5.000)
  (MillLine s=[6.159 -10.524] e=[6.159 -3.302] fr=1.600 to=1.600 | G00 X6.159 Y-10.524 | G00 Z1.600)
G01 F150.000 X6.159 Y-3.302 Z1.600
  (PullAndSweepHorizontallyFromTo [6.159 -3.302 1.600] [6.159 -3.302] s=5.000)
  (MillLine s=[6.159 -3.302] e=[1.950 -3.302] fr=1.600 to=1.600 | G00 X6.159 Y-3.302 | G00 Z1.600)
G01 F150.000 X1.950 Y-3.302 Z1.600
  (PullAndSweepHorizontallyFromTo [1.950 -3.302 1.600] [1.950 -3.302] s=5.000)
    (DrillOrPullZFromTo 1.600 5.000)
G00 Z5.000
  (PullAndSweepHorizontallyFromTo [1.950 -3.302 5.000] [0.000 -13.877] s=5.000)
G00 X0.000 Y-13.877
  (Drill l=[0.000 -13.877])
    (DrillOrPullZFromTo 5.000 -0.100)
G00 Z2.000
G01 F99.000 Z-0.100
  (PullAndSweepHorizontallyFromTo [0.000 -13.877 -0.100] [10.000 -13.877] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X10.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[10.000 -13.877] r=1.050)
G00 X10.000 Y-13.927
    (MillSemiCircle l=2.000)
G02 F102.336 I0 J0.050 X10.000 Y-13.827 Z1.400
G02 F102.336 I0 J-0.050 X10.000 Y-13.927 Z0.800
    (MillSemiCircle l=0.800)
G02 F102.336 I0 J0.050 X10.000 Y-13.827 Z0.200
G02 F102.336 I0 J-0.050 X10.000 Y-13.927 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F102.336 I0 J0.050 X10.000 Y-13.827 Z-0.100
G02 F102.336 I0 J-0.050 X10.000 Y-13.927 Z-0.100
G00 X10.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [10.000 -13.877 -0.100] [20.000 -13.877] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X20.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[20.000 -13.877] r=1.100)
G00 X20.000 Y-13.977
    (MillSemiCircle l=2.000)
G02 F111.750 I0 J0.100 X20.000 Y-13.777 Z1.400
G02 F111.750 I0 J-0.100 X20.000 Y-13.977 Z0.800
    (MillSemiCircle l=0.800)
G02 F111.750 I0 J0.100 X20.000 Y-13.777 Z0.200
G02 F111.750 I0 J-0.100 X20.000 Y-13.977 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F111.750 I0 J0.100 X20.000 Y-13.777 Z-0.100
G02 F111.750 I0 J-0.100 X20.000 Y-13.977 Z-0.100
G00 X20.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [20.000 -13.877 -0.100] [28.452 -3.302] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X28.452 Y-3.302
  (PullAndSweepHorizontallyFromTo [28.452 -3.302 5.000] [28.452 -3.302] s=5.000)
    (DrillOrPullZFromTo 5.000 1.600)
G00 Z2.000
  (MillLine s=[28.452 -3.302] e=[31.497 -3.302] fr=2.000 to=1.800 | G00 X28.452 Y-3.302 | G00 Z2.000)
G01 F150.000 X31.497 Y-3.302 Z1.800
  (MillLine s=[31.497 -3.302] e=[28.452 -3.302] fr=1.800 to=1.600 | G00 X31.497 Y-3.302 | G00 Z1.800)
G01 F150.000 X28.452 Y-3.302 Z1.600
  (MillLine s=[28.452 -3.302] e=[31.497 -3.302] fr=1.600 to=1.600 | G00 X28.452 Y-3.302 | G00 Z1.600)
G01 F150.000 X31.497 Y-3.302 Z1.600
  (PullAndSweepHorizontallyFromTo [31.497 -3.302 1.600] [31.497 -3.302] s=5.000)
  (MillLine s=[31.497 -3.302] e=[28.612 -6.666] fr=1.600 to=1.600 | G00 X31.497 Y-3.302 | G00 Z1.600)
G01 F150.000 X28.612 Y-6.666 Z1.600
  (PullAndSweepHorizontallyFromTo [28.612 -6.666 1.600] [28.612 -6.666] s=5.000)
  (MillLine s=[28.612 -6.666] e=[31.817 -8.749] fr=1.600 to=1.600 | G00 X28.612 Y-6.666 | G00 Z1.600)
G01 F150.000 X31.817 Y-8.749 Z1.600
  (PullAndSweepHorizontallyFromTo [31.817 -8.749 1.600] [31.817 -8.749] s=5.000)
  (MillLine s=[31.817 -8.749] e=[28.452 -10.192] fr=1.600 to=1.600 | G00 X31.817 Y-8.749 | G00 Z1.600)
G01 F150.000 X28.452 Y-10.192 Z1.600
  (PullAndSweepHorizontallyFromTo [28.452 -10.192 1.600] [28.452 -10.192] s=5.000)
    (DrillOrPullZFromTo 1.600 5.000)
G00 Z5.000
  (PullAndSweepHorizontallyFromTo [28.452 -10.192 5.000] [26.516 -10.341] s=5.000)
G00 X26.516 Y-10.341
  (Drill l=[26.516 -10.341])
    (DrillOrPullZFromTo 5.000 1.600)
G00 Z2.000
G01 F99.000 Z1.600
  (PullAndSweepHorizontallyFromTo [26.516 -10.341 1.600] [30.000 -13.877] s=5.000)
    (DrillOrPullZFromTo 1.600 5.000)
G00 Z5.000
G00 X30.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[30.000 -13.877] r=1.150)
G00 X30.000 Y-14.027
    (MillSemiCircle l=2.000)
G02 F125.884 I0 J0.150 X30.000 Y-13.727 Z1.400
G02 F125.884 I0 J-0.150 X30.000 Y-14.027 Z0.800
    (MillSemiCircle l=0.800)
G02 F125.884 I0 J0.150 X30.000 Y-13.727 Z0.200
G02 F125.884 I0 J-0.150 X30.000 Y-14.027 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F125.884 I0 J0.150 X30.000 Y-13.727 Z-0.100
G02 F125.884 I0 J-0.150 X30.000 Y-14.027 Z-0.100
G00 X30.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [30.000 -13.877 -0.100] [40.000 -13.877] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X40.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[40.000 -13.877] r=1.200)
G00 X40.000 Y-14.077
    (MillSemiCircle l=2.000)
G02 F143.349 I0 J0.200 X40.000 Y-13.677 Z1.400
G02 F143.349 I0 J-0.200 X40.000 Y-14.077 Z0.800
    (MillSemiCircle l=0.800)
G02 F143.349 I0 J0.200 X40.000 Y-13.677 Z0.200
G02 F143.349 I0 J-0.200 X40.000 Y-14.077 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F143.349 I0 J0.200 X40.000 Y-13.677 Z-0.100
G02 F143.349 I0 J-0.200 X40.000 Y-14.077 Z-0.100
G00 X40.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [40.000 -13.877 -0.100] [51.497 -3.302] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X51.497 Y-3.302
  (PullAndSweepHorizontallyFromTo [51.497 -3.302 5.000] [51.497 -3.302] s=5.000)
    (DrillOrPullZFromTo 5.000 1.600)
G00 Z2.000
  (MillLine s=[51.497 -3.302] e=[48.452 -3.302] fr=2.000 to=1.800 | G00 X51.497 Y-3.302 | G00 Z2.000)
G01 F150.000 X48.452 Y-3.302 Z1.800
  (MillLine s=[48.452 -3.302] e=[51.497 -3.302] fr=1.800 to=1.600 | G00 X48.452 Y-3.302 | G00 Z1.800)
G01 F150.000 X51.497 Y-3.302 Z1.600
  (MillLine s=[51.497 -3.302] e=[48.452 -3.302] fr=1.600 to=1.600 | G00 X51.497 Y-3.302 | G00 Z1.600)
G01 F150.000 X48.452 Y-3.302 Z1.600
  (PullAndSweepHorizontallyFromTo [48.452 -3.302 1.600] [48.452 -3.302] s=5.000)
  (MillLine s=[48.452 -3.302] e=[48.612 -6.666] fr=1.600 to=1.600 | G00 X48.452 Y-3.302 | G00 Z1.600)
G01 F150.000 X48.612 Y-6.666 Z1.600
  (PullAndSweepHorizontallyFromTo [48.612 -6.666 1.600] [48.612 -6.666] s=5.000)
  (MillLine s=[48.612 -6.666] e=[51.817 -8.749] fr=1.600 to=1.600 | G00 X48.612 Y-6.666 | G00 Z1.600)
G01 F150.000 X51.817 Y-8.749 Z1.600
  (PullAndSweepHorizontallyFromTo [51.817 -8.749 1.600] [51.817 -8.749] s=5.000)
  (MillLine s=[51.817 -8.749] e=[48.452 -10.192] fr=1.600 to=1.600 | G00 X51.817 Y-8.749 | G00 Z1.600)
G01 F150.000 X48.452 Y-10.192 Z1.600
  (PullAndSweepHorizontallyFromTo [48.452 -10.192 1.600] [48.452 -10.192] s=5.000)
    (DrillOrPullZFromTo 1.600 5.000)
G00 Z5.000
  (PullAndSweepHorizontallyFromTo [48.452 -10.192 5.000] [46.516 -10.341] s=5.000)
G00 X46.516 Y-10.341
  (Drill l=[46.516 -10.341])
    (DrillOrPullZFromTo 5.000 1.600)
G00 Z2.000
G01 F99.000 Z1.600
  (PullAndSweepHorizontallyFromTo [46.516 -10.341 1.600] [50.000 -13.877] s=5.000)
    (DrillOrPullZFromTo 1.600 5.000)
G00 Z5.000
G00 X50.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[50.000 -13.877] r=1.250)
G00 X50.000 Y-14.127
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J0.250 X50.000 Y-13.627 Z1.400
G02 F150.000 I0 J-0.250 X50.000 Y-14.127 Z0.800
    (MillSemiCircle l=0.800)
G02 F150.000 I0 J0.250 X50.000 Y-13.627 Z0.200
G02 F150.000 I0 J-0.250 X50.000 Y-14.127 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F150.000 I0 J0.250 X50.000 Y-13.627 Z-0.100
G02 F150.000 I0 J-0.250 X50.000 Y-14.127 Z-0.100
G00 X50.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [50.000 -13.877 -0.100] [60.000 -13.877] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X60.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[60.000 -13.877] r=1.300)
G00 X60.000 Y-14.177
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J0.300 X60.000 Y-13.577 Z1.400
G02 F150.000 I0 J-0.300 X60.000 Y-14.177 Z0.800
    (MillSemiCircle l=0.800)
G02 F150.000 I0 J0.300 X60.000 Y-13.577 Z0.200
G02 F150.000 I0 J-0.300 X60.000 Y-14.177 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F150.000 I0 J0.300 X60.000 Y-13.577 Z-0.100
G02 F150.000 I0 J-0.300 X60.000 Y-14.177 Z-0.100
G00 X60.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [60.000 -13.877 -0.100] [70.000 -13.877] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X70.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[70.000 -13.877] r=1.350)
G00 X70.000 Y-14.227
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J0.350 X70.000 Y-13.527 Z1.400
G02 F150.000 I0 J-0.350 X70.000 Y-14.227 Z0.800
    (MillSemiCircle l=0.800)
G02 F150.000 I0 J0.350 X70.000 Y-13.527 Z0.200
G02 F150.000 I0 J-0.350 X70.000 Y-14.227 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F150.000 I0 J0.350 X70.000 Y-13.527 Z-0.100
G02 F150.000 I0 J-0.350 X70.000 Y-14.227 Z-0.100
G00 X70.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [70.000 -13.877 -0.100] [80.000 -13.877] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X80.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[80.000 -13.877] r=1.400)
G00 X80.000 Y-14.277
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J0.400 X80.000 Y-13.477 Z1.400
G02 F150.000 I0 J-0.400 X80.000 Y-14.277 Z0.800
    (MillSemiCircle l=0.800)
G02 F150.000 I0 J0.400 X80.000 Y-13.477 Z0.200
G02 F150.000 I0 J-0.400 X80.000 Y-14.277 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F150.000 I0 J0.400 X80.000 Y-13.477 Z-0.100
G02 F150.000 I0 J-0.400 X80.000 Y-14.277 Z-0.100
G00 X80.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [80.000 -13.877 -0.100] [90.000 -13.877] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X90.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[90.000 -13.877] r=1.450)
G00 X90.000 Y-14.327
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J0.450 X90.000 Y-13.427 Z1.400
G02 F150.000 I0 J-0.450 X90.000 Y-14.327 Z0.800
    (MillSemiCircle l=0.800)
G02 F150.000 I0 J0.450 X90.000 Y-13.427 Z0.200
G02 F150.000 I0 J-0.450 X90.000 Y-14.327 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F150.000 I0 J0.450 X90.000 Y-13.427 Z-0.100
G02 F150.000 I0 J-0.450 X90.000 Y-14.327 Z-0.100
G00 X90.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [90.000 -13.877 -0.100] [94.057 -4.728] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X94.057 Y-4.728
  (PullAndSweepHorizontallyFromTo [94.057 -4.728 5.000] [94.057 -4.728] s=5.000)
    (DrillOrPullZFromTo 5.000 1.600)
G00 Z2.000
  (MillLine s=[94.057 -4.728] e=[97.102 -4.728] fr=2.000 to=1.800 | G00 X94.057 Y-4.728 | G00 Z2.000)
G01 F150.000 X97.102 Y-4.728 Z1.800
  (MillLine s=[97.102 -4.728] e=[94.057 -4.728] fr=1.800 to=1.600 | G00 X97.102 Y-4.728 | G00 Z1.800)
G01 F150.000 X94.057 Y-4.728 Z1.600
  (MillLine s=[94.057 -4.728] e=[97.102 -4.728] fr=1.600 to=1.600 | G00 X94.057 Y-4.728 | G00 Z1.600)
G01 F150.000 X97.102 Y-4.728 Z1.600
  (PullAndSweepHorizontallyFromTo [97.102 -4.728 1.600] [97.102 -4.728] s=5.000)
  (MillLine s=[97.102 -4.728] e=[94.217 -8.093] fr=1.600 to=1.600 | G00 X97.102 Y-4.728 | G00 Z1.600)
G01 F150.000 X94.217 Y-8.093 Z1.600
  (PullAndSweepHorizontallyFromTo [94.217 -8.093 1.600] [94.217 -8.093] s=5.000)
  (MillLine s=[94.217 -8.093] e=[97.422 -10.176] fr=1.600 to=1.600 | G00 X94.217 Y-8.093 | G00 Z1.600)
G01 F150.000 X97.422 Y-10.176 Z1.600
  (PullAndSweepHorizontallyFromTo [97.422 -10.176 1.600] [97.422 -10.176] s=5.000)
  (MillLine s=[97.422 -10.176] e=[94.057 -11.618] fr=1.600 to=1.600 | G00 X97.422 Y-10.176 | G00 Z1.600)
G01 F150.000 X94.057 Y-11.618 Z1.600
  (PullAndSweepHorizontallyFromTo [94.057 -11.618 1.600] [94.057 -11.618] s=5.000)
    (DrillOrPullZFromTo 1.600 5.000)
G00 Z5.000
  (PullAndSweepHorizontallyFromTo [94.057 -11.618 5.000] [100.000 -13.877] s=5.000)
G00 X100.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[100.000 -13.877] r=1.500)
G00 X100.000 Y-14.377
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J0.500 X100.000 Y-13.377 Z1.400
G02 F150.000 I0 J-0.500 X100.000 Y-14.377 Z0.800
    (MillSemiCircle l=0.800)
G02 F150.000 I0 J0.500 X100.000 Y-13.377 Z0.200
G02 F150.000 I0 J-0.500 X100.000 Y-14.377 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F150.000 I0 J0.500 X100.000 Y-13.377 Z-0.100
G02 F150.000 I0 J-0.500 X100.000 Y-14.377 Z-0.100
G00 X100.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [100.000 -13.877 -0.100] [110.000 -13.877] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X110.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[110.000 -13.877] r=2.000)
G00 X110.000 Y-14.877
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J1.000 X110.000 Y-12.877 Z1.400
G02 F150.000 I0 J-1.000 X110.000 Y-14.877 Z0.800
    (MillSemiCircle l=0.800)
G02 F150.000 I0 J1.000 X110.000 Y-12.877 Z0.200
G02 F150.000 I0 J-1.000 X110.000 Y-14.877 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F150.000 I0 J1.000 X110.000 Y-12.877 Z-0.100
G02 F150.000 I0 J-1.000 X110.000 Y-14.877 Z-0.100
G00 X110.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [110.000 -13.877 -0.100] [120.000 -13.877] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X120.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[120.000 -13.877] r=2.500)
G00 X120.000 Y-15.377
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J1.500 X120.000 Y-12.377 Z1.400
G02 F150.000 I0 J-1.500 X120.000 Y-15.377 Z0.800
    (MillSemiCircle l=0.800)
G02 F150.000 I0 J1.500 X120.000 Y-12.377 Z0.200
G02 F150.000 I0 J-1.500 X120.000 Y-15.377 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F150.000 I0 J1.500 X120.000 Y-12.377 Z-0.100
G02 F150.000 I0 J-1.500 X120.000 Y-15.377 Z-0.100
G00 Z5.000
; G00 X120.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [120.000 -13.877 5.000] [130.000 -13.877] s=5.000)
G00 X130.000 Y-13.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[130.000 -13.877] r=3.000)
G00 X130.000 Y-15.877
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J2.000 X130.000 Y-11.877 Z1.400
G02 F150.000 I0 J-2.000 X130.000 Y-15.877 Z0.800
    (MillSemiCircle l=0.800)
G02 F150.000 I0 J2.000 X130.000 Y-11.877 Z0.200
G02 F150.000 I0 J-2.000 X130.000 Y-15.877 Z-0.100
    (MillSemiCircle l=-0.100)
G02 F150.000 I0 J2.000 X130.000 Y-11.877 Z-0.100
G02 F150.000 I0 J-2.000 X130.000 Y-15.877 Z-0.100
G00 Z5.000
; G00 X130.000 Y-13.877
  (PullAndSweepHorizontallyFromTo [130.000 -13.877 5.000] [135.501 -9.000] s=5.000)
G00 X135.501 Y-9.000
  (PullAndSweepHorizontallyFromTo [135.501 -9.000 5.000] [135.501 -9.000] s=5.000)
    (DrillOrPullZFromTo 5.000 1.600)
G00 Z2.000
  (MillLine s=[135.501 -9.000] e=[138.354 -10.855] fr=2.000 to=1.800 | G00 X135.501 Y-9.000 | G00 Z2.000)
G01 F150.000 X138.354 Y-10.855 Z1.800
  (MillLine s=[138.354 -10.855] e=[135.501 -9.000] fr=1.800 to=1.600 | G00 X138.354 Y-10.855 | G00 Z1.800)
G01 F150.000 X135.501 Y-9.000 Z1.600
  (MillLine s=[135.501 -9.000] e=[138.705 -11.083] fr=1.600 to=1.600 | G00 X135.501 Y-9.000 | G00 Z1.600)
G01 F150.000 X138.705 Y-11.083 Z1.600
  (PullAndSweepHorizontallyFromTo [138.705 -11.083 1.600] [138.705 -11.083] s=5.000)
  (MillLine s=[138.705 -11.083] e=[135.341 -12.525] fr=1.600 to=1.600 | G00 X138.705 Y-11.083 | G00 Z1.600)
G01 F150.000 X135.341 Y-12.525 Z1.600
  (PullAndSweepHorizontallyFromTo [135.341 -12.525 1.600] [135.341 -12.525] s=5.000)
  (MillLine s=[135.341 -12.525] e=[135.341 -5.635] fr=1.600 to=1.600 | G00 X135.341 Y-12.525 | G00 Z1.600)
G01 F150.000 X135.341 Y-5.635 Z1.600
  (PullAndSweepHorizontallyFromTo [135.341 -5.635 1.600] [135.341 -5.635] s=5.000)
  (MillLine s=[135.341 -5.635] e=[138.385 -5.635] fr=1.600 to=1.600 | G00 X135.341 Y-5.635 | G00 Z1.600)
G01 F150.000 X138.385 Y-5.635 Z1.600
  (PullAndSweepHorizontallyFromTo [138.385 -5.635 1.600] [138.385 -5.635] s=5.000)
    (DrillOrPullZFromTo 1.600 5.000)
G00 Z5.000
  (PullAndSweepHorizontallyFromTo [138.385 -5.635 5.000] [130.000 -4.877] s=5.000)
G00 X130.000 Y-4.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[130.000 -4.877] r=1.500)
G00 X130.000 Y-5.377
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J0.500 X130.000 Y-4.377 Z1.600
G02 F150.000 I0 J-0.500 X130.000 Y-5.377 Z1.600
    (MillSemiCircle l=1.600)
G02 F150.000 I0 J0.500 X130.000 Y-4.377 Z1.600
G02 F150.000 I0 J-0.500 X130.000 Y-5.377 Z1.600
G00 X130.000 Y-4.877
    (DrillOrPullZFromTo 1.600 4.000)
G00 Z4.000
  (MillHelix l=[130.000 -4.877] r=3.000)
G00 X130.000 Y-6.877
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J2.000 X130.000 Y-2.877 Z1.600
G02 F150.000 I0 J-2.000 X130.000 Y-6.877 Z1.600
    (MillSemiCircle l=1.600)
G02 F150.000 I0 J2.000 X130.000 Y-2.877 Z1.600
G02 F150.000 I0 J-2.000 X130.000 Y-6.877 Z1.600
G00 Z5.000
; G00 X130.000 Y-4.877
  (PullAndSweepHorizontallyFromTo [130.000 -4.877 5.000] [120.000 -4.877] s=5.000)
G00 X120.000 Y-4.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[120.000 -4.877] r=2.500)
G00 X120.000 Y-6.377
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J1.500 X120.000 Y-3.377 Z1.500
G02 F150.000 I0 J-1.500 X120.000 Y-6.377 Z1.500
    (MillSemiCircle l=1.500)
G02 F150.000 I0 J1.500 X120.000 Y-3.377 Z1.500
G02 F150.000 I0 J-1.500 X120.000 Y-6.377 Z1.500
G00 Z5.000
; G00 X120.000 Y-4.877
  (PullAndSweepHorizontallyFromTo [120.000 -4.877 5.000] [110.000 -4.877] s=5.000)
G00 X110.000 Y-4.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[110.000 -4.877] r=2.000)
G00 X110.000 Y-5.877
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J1.000 X110.000 Y-3.877 Z1.750
G02 F150.000 I0 J-1.000 X110.000 Y-5.877 Z1.500
    (MillSemiCircle l=1.500)
G02 F150.000 I0 J1.000 X110.000 Y-3.877 Z1.250
G02 F150.000 I0 J-1.000 X110.000 Y-5.877 Z1.000
    (MillSemiCircle l=1.000)
G02 F150.000 I0 J1.000 X110.000 Y-3.877 Z0.800
G02 F150.000 I0 J-1.000 X110.000 Y-5.877 Z0.800
    (MillSemiCircle l=0.800)
G02 F150.000 I0 J1.000 X110.000 Y-3.877 Z0.800
G02 F150.000 I0 J-1.000 X110.000 Y-5.877 Z0.800
G00 X110.000 Y-4.877
  (PullAndSweepHorizontallyFromTo [110.000 -4.877 0.800] [100.000 -4.877] s=5.000)
    (DrillOrPullZFromTo 0.800 5.000)
G00 Z5.000
G00 X100.000 Y-4.877
    (DrillOrPullZFromTo 5.000 4.000)
G00 Z4.000
  (MillHelix l=[100.000 -4.877] r=1.500)
G00 X100.000 Y-5.377
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J0.500 X100.000 Y-4.377 Z1.600
G02 F150.000 I0 J-0.500 X100.000 Y-5.377 Z1.600
    (MillSemiCircle l=1.600)
G02 F150.000 I0 J0.500 X100.000 Y-4.377 Z1.600
G02 F150.000 I0 J-0.500 X100.000 Y-5.377 Z1.600
G00 X100.000 Y-4.877
  (PullAndSweepHorizontallyFromTo [100.000 -4.877 1.600] [100.000 0.000] s=5.000)
    (DrillOrPullZFromTo 1.600 5.000)
G00 Z5.000
G00 X100.000 Y0.000
G00 Z5.000
  (Fräslänge:     334 mm   ca.  4 min)
  (Bohrungen:       3 mm   ca.  1 min)
  (Leerfahrten:   396 mm   ca.  2 min)
  (Summe:         733 mm   ca.  5 min)
  (Befehlszahl: 246)
M30
%");
    }

    [TestMethod]
    public void TestMethod15_MillsAndMarks() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s5", "/j90", "8999.15P.dxf"]));
        Compare("8999.15P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.15P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
  (Model 8999.15P[8999.15P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 5.000] [0.000 0.000] s=5.000)
    (DrillOrPullZFromTo 5.000 0.800)
G00 Z2.000
G01 F37.500 Z0.800
  (MillLine s=[0.000 0.000] e=[100.000 0.000] fr=0.800 to=0.800 | G00 X0.000 Y0.000 | G00 Z0.800)
G01 F150.000 X100.000 Y0.000 Z0.800
  (PullAndSweepHorizontallyFromTo [100.000 0.000 0.800] [100.000 0.000] s=5.000)
    (DrillOrPullZFromTo 0.800 1.000)
G00 Z1.000
  (MillLine s=[100.000 0.000] e=[100.000 -50.000] fr=1.000 to=1.000 | G00 X100.000 Y0.000 | G00 Z1.000)
G01 F150.000 X100.000 Y-50.000 Z1.000
  (PullAndSweepHorizontallyFromTo [100.000 -50.000 1.000] [100.000 -50.000] s=5.000)
    (DrillOrPullZFromTo 1.000 1.500)
G00 Z1.500
  (MillArc l=[130.000 -29.793] r=36.170 a0=213.962 a1=326.038 fr=1.500 to=1.500 p0=[100.000 -50.000] p1=[160.000 -50.000] | G00 X100.000 Y-50.000 | G00 Z1.500)
G03 F150.000 I30.000 J20.207 X160.000 Y-50.000 Z1.500
  (PullAndSweepHorizontallyFromTo [160.000 -50.000 1.500] [160.000 -50.000] s=5.000)
    (DrillOrPullZFromTo 1.500 0.800)
G01 F37.500 Z0.800
  (MillLine s=[160.000 -50.000] e=[160.000 25.000] fr=0.800 to=0.800 | G00 X160.000 Y-50.000 | G00 Z0.800)
G01 F150.000 X160.000 Y25.000 Z0.800
  (PullAndSweepHorizontallyFromTo [160.000 25.000 0.800] [0.000 0.000] s=5.000)
    (DrillOrPullZFromTo 0.800 5.000)
G00 Z5.000
G00 X0.000 Y0.000
    (DrillOrPullZFromTo 5.000 -0.100)
G00 Z2.000
G01 F37.500 Z-0.100
  (MillLine s=[0.000 0.000] e=[100.000 0.000] fr=-0.100 to=-0.100 | G00 X0.000 Y0.000 | G00 Z-0.100)
G01 F150.000 X100.000 Y0.000 Z-0.100
  (PullAndSweepHorizontallyFromTo [100.000 0.000 -0.100] [160.000 -50.000] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X160.000 Y-50.000
    (DrillOrPullZFromTo 5.000 -0.100)
G00 Z2.000
G01 F37.500 Z-0.100
  (MillLine s=[160.000 -50.000] e=[160.000 25.000] fr=-0.100 to=-0.100 | G00 X160.000 Y-50.000 | G00 Z-0.100)
G01 F150.000 X160.000 Y25.000 Z-0.100
  (PullAndSweepHorizontallyFromTo [160.000 25.000 -0.100] [160.000 25.000] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
  (PullAndSweepHorizontallyFromTo [160.000 25.000 5.000] [200.000 0.000] s=5.000)
G00 X200.000 Y0.000
  (PullAndSweepHorizontallyFromTo [200.000 0.000 5.000] [200.000 0.000] s=5.000)
    (DrillOrPullZFromTo 5.000 0.800)
G00 Z2.000
G01 F37.500 Z0.800
  (MillLine s=[200.000 0.000] e=[300.000 0.000] fr=0.800 to=0.800 | G00 X200.000 Y0.000 | G00 Z0.800)
G01 F150.000 X300.000 Y0.000 Z0.800
  (PullAndSweepHorizontallyFromTo [300.000 0.000 0.800] [300.000 0.000] s=5.000)
  (MillLine s=[300.000 0.000] e=[300.000 -50.000] fr=0.800 to=0.800 | G00 X300.000 Y0.000 | G00 Z0.800)
G01 F150.000 X300.000 Y-50.000 Z0.800
  (PullAndSweepHorizontallyFromTo [300.000 -50.000 0.800] [300.000 -50.000] s=5.000)
    (DrillOrPullZFromTo 0.800 1.800)
G00 Z1.800
  (MillArc l=[330.000 -29.793] r=36.170 a0=213.962 a1=326.038 fr=1.800 to=1.800 p0=[300.000 -50.000] p1=[360.000 -50.000] | G00 X300.000 Y-50.000 | G00 Z1.800)
G03 F150.000 I30.000 J20.207 X360.000 Y-50.000 Z1.800
  (PullAndSweepHorizontallyFromTo [360.000 -50.000 1.800] [360.000 -50.000] s=5.000)
    (DrillOrPullZFromTo 1.800 0.800)
G01 F37.500 Z0.800
  (MillLine s=[360.000 -50.000] e=[360.000 25.000] fr=0.800 to=0.800 | G00 X360.000 Y-50.000 | G00 Z0.800)
G01 F150.000 X360.000 Y25.000 Z0.800
  (PullAndSweepHorizontallyFromTo [360.000 25.000 0.800] [200.000 0.000] s=5.000)
    (DrillOrPullZFromTo 0.800 5.000)
G00 Z5.000
G00 X200.000 Y0.000
    (DrillOrPullZFromTo 5.000 -0.100)
G00 Z2.000
G01 F37.500 Z-0.100
  (MillLine s=[200.000 0.000] e=[300.000 0.000] fr=-0.100 to=-0.100 | G00 X200.000 Y0.000 | G00 Z-0.100)
G01 F150.000 X300.000 Y0.000 Z-0.100
  (PullAndSweepHorizontallyFromTo [300.000 0.000 -0.100] [300.000 0.000] s=5.000)
  (MillLine s=[300.000 0.000] e=[300.000 -50.000] fr=-0.100 to=-0.100 | G00 X300.000 Y0.000 | G00 Z-0.100)
G01 F150.000 X300.000 Y-50.000 Z-0.100
  (PullAndSweepHorizontallyFromTo [300.000 -50.000 -0.100] [360.000 -50.000] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X360.000 Y-50.000
    (DrillOrPullZFromTo 5.000 -0.100)
G00 Z2.000
G01 F37.500 Z-0.100
  (MillLine s=[360.000 -50.000] e=[360.000 25.000] fr=-0.100 to=-0.100 | G00 X360.000 Y-50.000 | G00 Z-0.100)
G01 F150.000 X360.000 Y25.000 Z-0.100
  (PullAndSweepHorizontallyFromTo [360.000 25.000 -0.100] [360.000 25.000] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 Z5.000
  (Fräslänge:     992 mm   ca. 10 min)
  (Bohrungen:      12 mm   ca.  1 min)
  (Leerfahrten:   558 mm   ca.  2 min)
  (Summe:        1562 mm   ca. 12 min)
  (Befehlszahl: 42)
M30
%");
    }

    [TestMethod]
    public void TestMethod16_Reversing() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s5", "/j90", "8999.16P.dxf"]));
        Compare("8999.16P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.16P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
  (Model 8999.16P[8999.16P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 5.000] [20.000 0.000] s=5.000)
    (DrillOrPullZFromTo 5.000 5.000)
G00 Z5.000
G00 X20.000 Y0.000
  (PullAndSweepHorizontallyFromTo [20.000 0.000 5.000] [20.000 0.000] s=5.000)
    (DrillOrPullZFromTo 5.000 1.600)
G00 Z2.000
G01 F37.500 Z1.600
  (MillLine s=[20.000 0.000] e=[30.000 -20.000] fr=1.600 to=1.600 | G00 X20.000 Y0.000 | G00 Z1.600)
G01 F150.000 X30.000 Y-20.000 Z1.600
  (PullAndSweepHorizontallyFromTo [30.000 -20.000 1.600] [30.000 -20.000] s=5.000)
  (MillLine s=[30.000 -20.000] e=[30.000 -35.000] fr=1.600 to=1.600 | G00 X30.000 Y-20.000 | G00 Z1.600)
G01 F150.000 X30.000 Y-35.000 Z1.600
  (PullAndSweepHorizontallyFromTo [30.000 -35.000 1.600] [30.000 -35.000] s=5.000)
    (DrillOrPullZFromTo 1.600 1.000)
G01 F37.500 Z1.000
  (MillLine s=[30.000 -35.000] e=[30.000 -20.000] fr=1.000 to=1.000 | G00 X30.000 Y-35.000 | G00 Z1.000)
G01 F150.000 X30.000 Y-20.000 Z1.000
  (PullAndSweepHorizontallyFromTo [30.000 -20.000 1.000] [30.000 -20.000] s=5.000)
  (MillLine s=[30.000 -20.000] e=[35.000 -30.000] fr=1.000 to=1.000 | G00 X30.000 Y-20.000 | G00 Z1.000)
G01 F150.000 X35.000 Y-30.000 Z1.000
  (PullAndSweepHorizontallyFromTo [35.000 -30.000 1.000] [35.000 -30.000] s=5.000)
  (MillLine s=[35.000 -30.000] e=[35.000 -45.000] fr=1.000 to=1.000 | G00 X35.000 Y-30.000 | G00 Z1.000)
G01 F150.000 X35.000 Y-45.000 Z1.000
  (PullAndSweepHorizontallyFromTo [35.000 -45.000 1.000] [35.000 -45.000] s=5.000)
    (DrillOrPullZFromTo 1.000 1.600)
G00 Z1.600
  (MillLine s=[35.000 -45.000] e=[35.000 -30.000] fr=1.600 to=1.600 | G00 X35.000 Y-45.000 | G00 Z1.600)
G01 F150.000 X35.000 Y-30.000 Z1.600
  (PullAndSweepHorizontallyFromTo [35.000 -30.000 1.600] [35.000 -30.000] s=5.000)
  (MillLine s=[35.000 -30.000] e=[30.000 -20.000] fr=1.600 to=1.600 | G00 X35.000 Y-30.000 | G00 Z1.600)
G01 F150.000 X30.000 Y-20.000 Z1.600
  (PullAndSweepHorizontallyFromTo [30.000 -20.000 1.600] [30.000 -20.000] s=5.000)
  (MillLine s=[30.000 -20.000] e=[20.000 0.000] fr=1.600 to=1.600 | G00 X30.000 Y-20.000 | G00 Z1.600)
G01 F150.000 X20.000 Y0.000 Z1.600
  (PullAndSweepHorizontallyFromTo [20.000 0.000 1.600] [30.000 -20.000] s=5.000)
    (DrillOrPullZFromTo 1.600 5.000)
G00 Z5.000
G00 X30.000 Y-20.000
    (DrillOrPullZFromTo 5.000 -0.100)
G00 Z2.000
G01 F37.500 Z-0.100
  (MillLine s=[30.000 -20.000] e=[30.000 -35.000] fr=-0.100 to=-0.100 | G00 X30.000 Y-20.000 | G00 Z-0.100)
G01 F150.000 X30.000 Y-35.000 Z-0.100
  (PullAndSweepHorizontallyFromTo [30.000 -35.000 -0.100] [30.000 -20.000] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
G00 X30.000 Y-20.000
    (DrillOrPullZFromTo 5.000 -0.100)
G00 Z2.000
G01 F37.500 Z-0.100
  (MillLine s=[30.000 -20.000] e=[35.000 -30.000] fr=-0.100 to=-0.100 | G00 X30.000 Y-20.000 | G00 Z-0.100)
G01 F150.000 X35.000 Y-30.000 Z-0.100
  (PullAndSweepHorizontallyFromTo [35.000 -30.000 -0.100] [35.000 -30.000] s=5.000)
  (MillLine s=[35.000 -30.000] e=[35.000 -45.000] fr=-0.100 to=-0.100 | G00 X35.000 Y-30.000 | G00 Z-0.100)
G01 F150.000 X35.000 Y-45.000 Z-0.100
  (PullAndSweepHorizontallyFromTo [35.000 -45.000 -0.100] [20.000 0.000] s=5.000)
    (DrillOrPullZFromTo -0.100 5.000)
G00 Z5.000
; G00 X20.000 Y0.000
  (PullAndSweepHorizontallyFromTo [20.000 0.000 5.000] [20.000 110.000] s=5.000)
G00 X20.000 Y110.000
G00 Z5.000
  (Fräslänge:     168 mm   ca.  2 min)
  (Bohrungen:       5 mm   ca.  1 min)
  (Leerfahrten:   191 mm   ca.  1 min)
  (Summe:         364 mm   ca.  3 min)
  (Befehlszahl: 28)
M30
%");
    }

    [TestMethod]
    public void TestMethod18_WrongTexts() {
        Assert.AreEqual(1, Program.Main(["/f150", "/v500", "/s15", "8999.18P.dxf"]));
    }

    [TestMethod]
    public void TestMethod19_ZProbesOnLine() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s5", "/z50", "/j90", "8999.19P.dxf"]));
        Compare("8999.19P_Clean.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.19P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
  (Model 8999.19P[8999.19P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 5.000] [0.000 0.000] s=5.000)
    (DrillOrPullZFromTo 5.000 0.800)
G00 Z2.000(=2.000+0.787*[#51-2.000]+0.213*[#52-2.000])
G01 F37.500 Z0.800(=0.800+0.787*[#51-2.000]+0.213*[#52-2.000])
  (MillLine s=[0.000 0.000] e=[57.687 0.000] fr=0.800 to=0.800 | G00 X0.000 Y0.000 | G00 Z0.800)
G01 F150.000 X57.687 Y0.000 Z0.800(=0.800+0.787*[#51-2.000]+0.213*[#52-2.000])
  (PullAndSweepHorizontallyFromTo [57.687 0.000 0.800] [0.000 0.000] s=5.000)
    (DrillOrPullZFromTo 0.800 5.000)
G00 Z5.000(=5.000+0.788*[#52-2.000]+0.212*[#51-2.000])
G00 X0.000 Y0.000
    (DrillOrPullZFromTo 5.000 -0.300)
G00 Z2.000(=2.000+0.787*[#51-2.000]+0.213*[#52-2.000])
G01 F37.500 Z-0.300(=-0.300+0.787*[#51-2.000]+0.213*[#52-2.000])
  (MillLine s=[0.000 0.000] e=[57.687 0.000] fr=-0.300 to=-0.300 | G00 X0.000 Y0.000 | G00 Z-0.300)
G01 F150.000 X57.687 Y0.000 Z-0.300(=-0.300+0.787*[#51-2.000]+0.213*[#52-2.000])
  (PullAndSweepHorizontallyFromTo [57.687 0.000 -0.300] [57.687 0.000] s=5.000)
    (DrillOrPullZFromTo -0.300 5.000)
G00 Z5.000(=5.000+0.788*[#52-2.000]+0.212*[#51-2.000])
G00 Z5.000
  (Fräslänge:     115 mm   ca.  2 min)
  (Bohrungen:       4 mm   ca.  1 min)
  (Leerfahrten:    73 mm   ca.  1 min)
  (Summe:         192 mm   ca.  2 min)
  (Befehlszahl: 10)
M30
%");
        Compare("8999.19P_Z.txt", $@"([57.606 242.590]/TH=2.000) #51=
([97.060 242.020]/TH=2.000) #52=
");
        Compare("8999.19P_Probing.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.19P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
G00 X8.677 Y10.098
G00 Z4.000
G38.3 Z0 F50.000
G04 P4
G00 Z5.000
G00 X48.131 Y9.528
G00 Z4.000
G38.3 Z0 F50.000
G04 P4
G00 Z5.000
G00 X0.000 Y0.000
G00 Z5.000
M30
%");
    }

    [TestMethod]
    public void TestMethod42_ZProbesOnLine() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s5", "/z50", "/j90", "8999.42P.dxf"]));
        Compare("8999.42P_Clean.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.42P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
  (Model 8999.42P[8999.42P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 5.000] [0.000 0.000] s=5.000)
    (DrillOrPullZFromTo 5.000 0.800)
G00 Z2.000(=2.000+0.625*[#51-2.000]+0.375*[#52-2.000])
G01 F37.500 Z0.800(=0.800+0.625*[#51-2.000]+0.375*[#52-2.000])
  (MillLine s=[0.000 0.000] e=[40.000 0.000] fr=0.800 to=0.800 | G00 X0.000 Y0.000 | G00 Z0.800)
G01 F150.000 X40.000 Y0.000 Z0.800(=0.800+0.625*[#51-2.000]+0.375*[#52-2.000])
  (PullAndSweepHorizontallyFromTo [40.000 0.000 0.800] [0.000 0.000] s=5.000)
    (DrillOrPullZFromTo 0.800 5.000)
G00 Z5.000(=5.000+0.625*[#52-2.000]+0.375*[#51-2.000])
G00 X0.000 Y0.000
    (DrillOrPullZFromTo 5.000 -0.300)
G00 Z2.000(=2.000+0.625*[#51-2.000]+0.375*[#52-2.000])
G01 F37.500 Z-0.300(=-0.300+0.625*[#51-2.000]+0.375*[#52-2.000])
  (MillLine s=[0.000 0.000] e=[40.000 0.000] fr=-0.300 to=-0.300 | G00 X0.000 Y0.000 | G00 Z-0.300)
G01 F150.000 X40.000 Y0.000 Z-0.300(=-0.300+0.625*[#51-2.000]+0.375*[#52-2.000])
  (PullAndSweepHorizontallyFromTo [40.000 0.000 -0.300] [40.000 0.000] s=5.000)
    (DrillOrPullZFromTo -0.300 5.000)
G00 Z5.000(=5.000+0.625*[#52-2.000]+0.375*[#51-2.000])
  (PullAndSweepHorizontallyFromTo [40.000 0.000 5.000] [40.000 60.000] s=5.000)
G00 X40.000 Y60.000
  (PullAndSweepHorizontallyFromTo [40.000 60.000 5.000] [40.000 60.000] s=5.000)
    (DrillOrPullZFromTo 5.000 0.800)
G00 Z2.000(=2.000+0.625*[#52-2.000]+0.375*[#51-2.000])
G01 F37.500 Z0.800(=0.800+0.625*[#52-2.000]+0.375*[#51-2.000])
  (MillLine s=[40.000 60.000] e=[0.000 60.000] fr=0.800 to=0.800 | G00 X40.000 Y60.000 | G00 Z0.800)
G01 F150.000 X0.000 Y60.000 Z0.800(=0.800+0.625*[#52-2.000]+0.375*[#51-2.000])
  (PullAndSweepHorizontallyFromTo [0.000 60.000 0.800] [40.000 60.000] s=5.000)
    (DrillOrPullZFromTo 0.800 5.000)
G00 Z5.000(=5.000+0.625*[#51-2.000]+0.375*[#52-2.000])
G00 X40.000 Y60.000
    (DrillOrPullZFromTo 5.000 -0.300)
G00 Z2.000(=2.000+0.625*[#52-2.000]+0.375*[#51-2.000])
G01 F37.500 Z-0.300(=-0.300+0.625*[#52-2.000]+0.375*[#51-2.000])
  (MillLine s=[40.000 60.000] e=[0.000 60.000] fr=-0.300 to=-0.300 | G00 X40.000 Y60.000 | G00 Z-0.300)
G01 F150.000 X0.000 Y60.000 Z-0.300(=-0.300+0.625*[#52-2.000]+0.375*[#51-2.000])
  (PullAndSweepHorizontallyFromTo [0.000 60.000 -0.300] [0.000 60.000] s=5.000)
    (DrillOrPullZFromTo -0.300 5.000)
G00 Z5.000(=5.000+0.625*[#51-2.000]+0.375*[#52-2.000])
G00 Z5.000
  (Fräslänge:     160 mm   ca.  2 min)
  (Bohrungen:       7 mm   ca.  1 min)
  (Leerfahrten:   171 mm   ca.  1 min)
  (Summe:         338 mm   ca.  3 min)
  (Befehlszahl: 20)
M30
%");
    }

    [TestMethod]
    public void TestMethod21_SubpathInSameModel() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s15", "/c", "8999.21P.dxf"]));
    }

    [TestMethod]
    public void TestMethod22_EndlessSubathRecursion() {
        Assert.AreEqual(1, Program.Main(["/f150", "/v500", "/s15", "/c", "8999.22P.dxf"]));
    }

    [TestMethod]
    public void TestMethod23_HelixWith3Supports() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s8", "8999.23 Pv.dxf"]));
        Compare("8999.23 Pv_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.23 Pv.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 8.000])
G00 Z8.000
G00 X0.000 Y0.000
  (Model 8999.23P[8999.23 Pv.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 8.000] [30.000 -10.000] s=8.000)
    (DrillOrPullZFromTo 8.000 8.000)
G00 Z8.000
G00 X30.000 Y-10.000
    (DrillOrPullZFromTo 8.000 7.000)
G00 Z7.000
  (MillHelix l=[30.000 -10.000] r=15.000)
G00 X30.000 Y-24.000
    (MillSemiCircle l=5.000)
G02 F150.000 I0 J14.000 X30.000 Y4.000 Z4.000
G02 F150.000 I0 J-14.000 X30.000 Y-24.000 Z3.000
    (MillSemiCircle l=3.000)
G02 F150.000 I0 J14.000 X30.000 Y4.000 Z2.000
G02 F150.000 I0 J-14.000 X30.000 Y-24.000 Z1.000
    (MillSemiCircle l=1.000)
G02 F150.000 I0 J14.000 X30.000 Y4.000 Z1.000
G02 F150.000 I0 J-14.000 X30.000 Y-24.000 Z1.000
  (Support.Bar)
  (MillArc l=[30.000 -10.000] r=14.000 a0=270.000 a1=241.352 fr=1.000 to=1.000 p0=[30.000 -24.000] p1=[23.288 -22.286] | G00 X30.000 Y-24.000 | G00 Z1.000)
G02 F150.000 I0.000 J14.000 X23.288 Y-22.286 Z1.000
  (Support.Down)
  (MillArc l=[30.000 -10.000] r=14.000 a0=241.352 a1=235.213 fr=1.000 to=-0.500 p0=[23.288 -22.286] p1=[22.013 -21.498] | G00 X23.288 Y-22.286 | G00 Z1.000)
G02 F53.033 I6.712 J12.286 X22.013 Y-21.498 Z-0.500
  (Support.Between)
  (MillArc l=[30.000 -10.000] r=14.000 a0=235.213 a1=124.787 fr=-0.500 to=-0.500 p0=[22.013 -21.498] p1=[22.013 1.498] | G00 X22.013 Y-21.498 | G00 Z-0.500)
G02 F150.000 I7.987 J11.498 X22.013 Y1.498 Z-0.500
  (Support.Up)
  (MillArc l=[30.000 -10.000] r=14.000 a0=124.787 a1=118.648 fr=-0.500 to=1.000 p0=[22.013 1.498] p1=[23.288 2.286] | G00 X22.013 Y1.498 | G00 Z-0.500)
G02 F150.000 I7.987 J-11.498 X23.288 Y2.286 Z1.000
  (Support.Bar)
  (MillArc l=[30.000 -10.000] r=14.000 a0=118.648 a1=61.352 fr=1.000 to=1.000 p0=[23.288 2.286] p1=[36.712 2.286] | G00 X23.288 Y2.286 | G00 Z1.000)
G02 F150.000 I6.712 J-12.286 X36.712 Y2.286 Z1.000
  (Support.Down)
  (MillArc l=[30.000 -10.000] r=14.000 a0=61.352 a1=55.213 fr=1.000 to=-0.500 p0=[36.712 2.286] p1=[37.987 1.498] | G00 X36.712 Y2.286 | G00 Z1.000)
G02 F53.033 I-6.712 J-12.286 X37.987 Y1.498 Z-0.500
  (Support.Between)
  (MillArc l=[30.000 -10.000] r=14.000 a0=55.213 a1=304.787 fr=-0.500 to=-0.500 p0=[37.987 1.498] p1=[37.987 -21.498] | G00 X37.987 Y1.498 | G00 Z-0.500)
G02 F150.000 I-7.987 J-11.498 X37.987 Y-21.498 Z-0.500
  (Support.Up)
  (MillArc l=[30.000 -10.000] r=14.000 a0=304.787 a1=298.648 fr=-0.500 to=1.000 p0=[37.987 -21.498] p1=[36.712 -22.286] | G00 X37.987 Y-21.498 | G00 Z-0.500)
G02 F150.000 I-7.987 J11.498 X36.712 Y-22.286 Z1.000
  (Support.Bar)
  (MillArc l=[30.000 -10.000] r=14.000 a0=298.648 a1=270.000 fr=1.000 to=1.000 p0=[36.712 -22.286] p1=[30.000 -24.000] | G00 X36.712 Y-22.286 | G00 Z1.000)
G02 F150.000 I-6.712 J12.286 X30.000 Y-24.000 Z1.000
G00 Z8.000
; G00 X30.000 Y-10.000
  (PullAndSweepHorizontallyFromTo [30.000 -10.000 8.000] [5.000 -20.000] s=8.000)
G00 X5.000 Y-20.000
G00 Z8.000
  (Fräslänge:     352 mm   ca.  4 min)
  (Bohrungen:       0 mm   ca.  0 min)
  (Leerfahrten:    82 mm   ca.  1 min)
  (Summe:         434 mm   ca.  4 min)
  (Befehlszahl: 22)
M30
%",
// lg=(30-2)*3.14=87.96 > 6+30+12+30+6=84 => 5 geometries, 3 bars
s => Count(s, "Support.Bar") == 3);
    }

    [TestMethod]
    public void TestMethod24_HelixWith2Supports() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s8", "8999.24 Pv.dxf"]));
        Compare("8999.24 Pv_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.24 Pv.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 8.000])
G00 Z8.000
G00 X0.000 Y0.000
  (Model 8999.24P[8999.24 Pv.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 8.000] [30.000 -10.000] s=8.000)
    (DrillOrPullZFromTo 8.000 8.000)
G00 Z8.000
G00 X30.000 Y-10.000
    (DrillOrPullZFromTo 8.000 7.000)
G00 Z7.000
  (MillHelix l=[30.000 -10.000] r=8.000)
G00 X30.000 Y-17.000
    (MillSemiCircle l=5.000)
G02 F150.000 I0 J7.000 X30.000 Y-3.000 Z4.000
G02 F150.000 I0 J-7.000 X30.000 Y-17.000 Z3.000
    (MillSemiCircle l=3.000)
G02 F150.000 I0 J7.000 X30.000 Y-3.000 Z2.000
G02 F150.000 I0 J-7.000 X30.000 Y-17.000 Z1.000
    (MillSemiCircle l=1.000)
G02 F150.000 I0 J7.000 X30.000 Y-3.000 Z1.000
G02 F150.000 I0 J-7.000 X30.000 Y-17.000 Z1.000
  (Support.Bar)
  (MillArc l=[30.000 -10.000] r=7.000 a0=270.000 a1=212.704 fr=1.000 to=1.000 p0=[30.000 -17.000] p1=[24.110 -13.782] | G00 X30.000 Y-17.000 | G00 Z1.000)
G02 F150.000 I0.000 J7.000 X24.110 Y-13.782 Z1.000
  (Support.Down)
  (MillArc l=[30.000 -10.000] r=7.000 a0=212.704 a1=200.427 fr=1.000 to=-0.500 p0=[24.110 -13.782] p1=[23.440 -12.443] | G00 X24.110 Y-13.782 | G00 Z1.000)
G02 F53.033 I5.890 J3.782 X23.440 Y-12.443 Z-0.500
  (Support.Between)
  (MillArc l=[30.000 -10.000] r=7.000 a0=200.427 a1=339.574 fr=-0.500 to=-0.500 p0=[23.440 -12.443] p1=[36.560 -12.443] | G00 X23.440 Y-12.443 | G00 Z-0.500)
G02 F150.000 I6.560 J2.443 X36.560 Y-12.443 Z-0.500
  (Support.Up)
  (MillArc l=[30.000 -10.000] r=7.000 a0=339.574 a1=327.296 fr=-0.500 to=1.000 p0=[36.560 -12.443] p1=[35.890 -13.782] | G00 X36.560 Y-12.443 | G00 Z-0.500)
G02 F150.000 I-6.560 J2.443 X35.890 Y-13.782 Z1.000
  (Support.Bar)
  (MillArc l=[30.000 -10.000] r=7.000 a0=327.296 a1=270.000 fr=1.000 to=1.000 p0=[35.890 -13.782] p1=[30.000 -17.000] | G00 X35.890 Y-13.782 | G00 Z1.000)
G02 F150.000 I-5.890 J3.782 X30.000 Y-17.000 Z1.000
G00 Z8.000
; G00 X30.000 Y-10.000
  (PullAndSweepHorizontallyFromTo [30.000 -10.000 8.000] [5.000 -20.000] s=8.000)
G00 X5.000 Y-20.000
G00 Z8.000
  (Fräslänge:     176 mm   ca.  2 min)
  (Bohrungen:       0 mm   ca.  0 min)
  (Leerfahrten:    75 mm   ca.  1 min)
  (Summe:         251 mm   ca.  2 min)
  (Befehlszahl: 18)
M30
%",
// lg=(16-2)*3.14=43.98 > 6+30+6=42 => 3 geometries, 2 (half) bars
s => Count(s, "Support.Bar") == 2);
    }

    [TestMethod]
    public void TestMethod25_HelixWithNoSupports() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s8", "8999.25 Pv.dxf"]));
        Compare("8999.25 Pv_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.25 Pv.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 8.000])
G00 Z8.000
G00 X0.000 Y0.000
  (Model 8999.25P[8999.25 Pv.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 8.000] [30.000 -10.000] s=8.000)
    (DrillOrPullZFromTo 8.000 8.000)
G00 Z8.000
G00 X30.000 Y-10.000
    (DrillOrPullZFromTo 8.000 7.000)
G00 Z7.000
  (MillHelix l=[30.000 -10.000] r=5.000)
G00 X30.000 Y-14.000
    (MillSemiCircle l=5.000)
G02 F150.000 I0 J4.000 X30.000 Y-6.000 Z4.000
G02 F150.000 I0 J-4.000 X30.000 Y-14.000 Z3.000
    (MillSemiCircle l=3.000)
G02 F150.000 I0 J4.000 X30.000 Y-6.000 Z2.000
G02 F150.000 I0 J-4.000 X30.000 Y-14.000 Z1.000
    (MillSemiCircle l=1.000)
G02 F150.000 I0 J4.000 X30.000 Y-6.000 Z1.000
G02 F150.000 I0 J-4.000 X30.000 Y-14.000 Z1.000
G00 Z8.000
; G00 X30.000 Y-10.000
  (PullAndSweepHorizontallyFromTo [30.000 -10.000 8.000] [5.000 -20.000] s=8.000)
G00 X5.000 Y-20.000
G00 Z8.000
  (Fräslänge:      75 mm   ca.  1 min)
  (Bohrungen:       0 mm   ca.  0 min)
  (Leerfahrten:    71 mm   ca.  1 min)
  (Summe:         146 mm   ca.  1 min)
  (Befehlszahl: 13)
M30
%",
// R=5 < P/2=6
s => Count(s, "Support.Bar") == 0);
    }

    [TestMethod]
    public void TestMethod26_LinesWith2And3SupportsWithDrill() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s8", "/j90", "8999.26 Pv.dxf"]));
        Compare("8999.26 Pv_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.26 Pv.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 8.000])
G00 Z8.000
G00 X0.000 Y0.000
  (Model 8999.26P[8999.26 Pv.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 8.000] [0.000 0.000] s=8.000)
    (DrillOrPullZFromTo 8.000 3.000)
G00 Z5.000
G01 F37.500 Z3.000
  (MillLine s=[0.000 0.000] e=[100.000 0.000] fr=3.000 to=3.000 | G00 X0.000 Y0.000 | G00 Z3.000)
G01 F150.000 X100.000 Y0.000 Z3.000
  (PullAndSweepHorizontallyFromTo [100.000 0.000 3.000] [100.000 0.000] s=8.000)
  (MillLine s=[100.000 0.000] e=[17.680 -56.775] fr=3.000 to=3.000 | G00 X100.000 Y0.000 | G00 Z3.000)
G01 F150.000 X17.680 Y-56.775 Z3.000
  (PullAndSweepHorizontallyFromTo [17.680 -56.775 3.000] [17.680 -56.775] s=8.000)
    (DrillOrPullZFromTo 3.000 1.000)
G01 F37.500 Z1.000
  (MillLine s=[17.680 -56.775] e=[100.000 0.000] fr=1.000 to=1.000 | G00 X17.680 Y-56.775 | G00 Z1.000)
G01 F150.000 X100.000 Y0.000 Z1.000
  (PullAndSweepHorizontallyFromTo [100.000 0.000 1.000] [100.000 0.000] s=8.000)
  (MillLine s=[100.000 0.000] e=[0.000 0.000] fr=1.000 to=1.000 | G00 X100.000 Y0.000 | G00 Z1.000)
G01 F150.000 X0.000 Y0.000 Z1.000
  (PullAndSweepHorizontallyFromTo [0.000 0.000 1.000] [0.000 0.000] s=8.000)
  (Support.Bar)
  (MillLine s=[0.000 0.000] e=[7.000 0.000] fr=1.000 to=1.000 | G00 X0.000 Y0.000 | G00 Z1.000)
G01 F150.000 X7.000 Y0.000 Z1.000
  (Support.Down)
  (MillLine s=[7.000 0.000] e=[8.500 0.000] fr=1.000 to=-0.500 | G00 X7.000 Y0.000 | G00 Z1.000)
G01 F53.033 X8.500 Y0.000 Z-0.500
  (Support.Between)
  (MillLine s=[8.500 0.000] e=[91.500 0.000] fr=-0.500 to=-0.500 | G00 X8.500 Y0.000 | G00 Z-0.500)
G01 F150.000 X91.500 Y0.000 Z-0.500
  (Support.Up)
  (MillLine s=[91.500 0.000] e=[93.000 0.000] fr=-0.500 to=1.000 | G00 X91.500 Y0.000 | G00 Z-0.500)
G01 F150.000 X93.000 Y0.000 Z1.000
  (Support.Bar)
  (MillLine s=[93.000 0.000] e=[100.000 0.000] fr=1.000 to=1.000 | G00 X93.000 Y0.000 | G00 Z1.000)
G01 F150.000 X100.000 Y0.000 Z1.000
  (PullAndSweepHorizontallyFromTo [100.000 0.000 1.000] [100.000 0.000] s=8.000)
  (Support.Bar)
  (MillLine s=[100.000 0.000] e=[94.238 -3.974] fr=1.000 to=1.000 | G00 X100.000 Y0.000 | G00 Z1.000)
G01 F150.000 X94.238 Y-3.974 Z1.000
  (Support.Down)
  (MillLine s=[94.238 -3.974] e=[93.003 -4.826] fr=1.000 to=-0.500 | G00 X94.238 Y-3.974 | G00 Z1.000)
G01 F53.033 X93.003 Y-4.826 Z-0.500
  (Support.Between)
  (MillLine s=[93.003 -4.826] e=[65.837 -23.562] fr=-0.500 to=-0.500 | G00 X93.003 Y-4.826 | G00 Z-0.500)
G01 F150.000 X65.837 Y-23.562 Z-0.500
  (Support.Up)
  (MillLine s=[65.837 -23.562] e=[64.602 -24.413] fr=-0.500 to=1.000 | G00 X65.837 Y-23.562 | G00 Z-0.500)
G01 F150.000 X64.602 Y-24.413 Z1.000
  (Support.Bar)
  (MillLine s=[64.602 -24.413] e=[53.078 -32.362] fr=1.000 to=1.000 | G00 X64.602 Y-24.413 | G00 Z1.000)
G01 F150.000 X53.078 Y-32.362 Z1.000
  (Support.Down)
  (MillLine s=[53.078 -32.362] e=[51.843 -33.213] fr=1.000 to=-0.500 | G00 X53.078 Y-32.362 | G00 Z1.000)
G01 F53.033 X51.843 Y-33.213 Z-0.500
  (Support.Between)
  (MillLine s=[51.843 -33.213] e=[24.677 -51.949] fr=-0.500 to=-0.500 | G00 X51.843 Y-33.213 | G00 Z-0.500)
G01 F150.000 X24.677 Y-51.949 Z-0.500
  (Support.Up)
  (MillLine s=[24.677 -51.949] e=[23.442 -52.801] fr=-0.500 to=1.000 | G00 X24.677 Y-51.949 | G00 Z-0.500)
G01 F150.000 X23.442 Y-52.801 Z1.000
  (Support.Bar)
  (MillLine s=[23.442 -52.801] e=[17.680 -56.775] fr=1.000 to=1.000 | G00 X23.442 Y-52.801 | G00 Z1.000)
G01 F150.000 X17.680 Y-56.775 Z1.000
  (PullAndSweepHorizontallyFromTo [17.680 -56.775 1.000] [17.680 -56.775] s=8.000)
    (DrillOrPullZFromTo 1.000 8.000)
G00 Z8.000
G00 Z8.000
  (Fräslänge:     600 mm   ca.  6 min)
  (Bohrungen:       4 mm   ca.  1 min)
  (Leerfahrten:    10 mm   ca.  1 min)
  (Summe:         614 mm   ca.  6 min)
  (Befehlszahl: 23)
M30
%",
s => Count(s, "Support.Bar") == 2 + 3);
    }

    [TestMethod]
    public void TestMethod26_LinesWith2And3SupportsWithZigZag() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s8", "8999.26 Pv.dxf"]));
        Compare("8999.26 Pv_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.26 Pv.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 8.000])
G00 Z8.000
G00 X0.000 Y0.000
  (Model 8999.26P[8999.26 Pv.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 8.000] [0.000 0.000] s=8.000)
    (DrillOrPullZFromTo 8.000 3.000)
G00 Z5.000
  (MillLine s=[0.000 0.000] e=[5.671 0.000] fr=5.000 to=4.000 | G00 X0.000 Y0.000 | G00 Z5.000)
G01 F150.000 X5.671 Y0.000 Z4.000
  (MillLine s=[5.671 0.000] e=[0.000 0.000] fr=4.000 to=3.000 | G00 X5.671 Y0.000 | G00 Z4.000)
G01 F150.000 X0.000 Y0.000 Z3.000
  (MillLine s=[0.000 0.000] e=[100.000 0.000] fr=3.000 to=3.000 | G00 X0.000 Y0.000 | G00 Z3.000)
G01 F150.000 X100.000 Y0.000 Z3.000
  (PullAndSweepHorizontallyFromTo [100.000 0.000 3.000] [100.000 0.000] s=8.000)
  (MillLine s=[100.000 0.000] e=[17.680 -56.775] fr=3.000 to=3.000 | G00 X100.000 Y0.000 | G00 Z3.000)
G01 F150.000 X17.680 Y-56.775 Z3.000
  (PullAndSweepHorizontallyFromTo [17.680 -56.775 3.000] [17.680 -56.775] s=8.000)
    (DrillOrPullZFromTo 3.000 1.000)
  (MillLine s=[17.680 -56.775] e=[22.349 -53.555] fr=3.000 to=2.000 | G00 X17.680 Y-56.775 | G00 Z3.000)
G01 F150.000 X22.349 Y-53.555 Z2.000
  (MillLine s=[22.349 -53.555] e=[17.680 -56.775] fr=2.000 to=1.000 | G00 X22.349 Y-53.555 | G00 Z2.000)
G01 F150.000 X17.680 Y-56.775 Z1.000
  (MillLine s=[17.680 -56.775] e=[100.000 0.000] fr=1.000 to=1.000 | G00 X17.680 Y-56.775 | G00 Z1.000)
G01 F150.000 X100.000 Y0.000 Z1.000
  (PullAndSweepHorizontallyFromTo [100.000 0.000 1.000] [100.000 0.000] s=8.000)
  (MillLine s=[100.000 0.000] e=[0.000 0.000] fr=1.000 to=1.000 | G00 X100.000 Y0.000 | G00 Z1.000)
G01 F150.000 X0.000 Y0.000 Z1.000
  (PullAndSweepHorizontallyFromTo [0.000 0.000 1.000] [0.000 0.000] s=8.000)
  (Support.Bar)
  (MillLine s=[0.000 0.000] e=[7.000 0.000] fr=1.000 to=1.000 | G00 X0.000 Y0.000 | G00 Z1.000)
G01 F150.000 X7.000 Y0.000 Z1.000
  (Support.Down)
  (MillLine s=[7.000 0.000] e=[8.500 0.000] fr=1.000 to=-0.500 | G00 X7.000 Y0.000 | G00 Z1.000)
G01 F53.033 X8.500 Y0.000 Z-0.500
  (Support.Between)
  (MillLine s=[8.500 0.000] e=[91.500 0.000] fr=-0.500 to=-0.500 | G00 X8.500 Y0.000 | G00 Z-0.500)
G01 F150.000 X91.500 Y0.000 Z-0.500
  (Support.Up)
  (MillLine s=[91.500 0.000] e=[93.000 0.000] fr=-0.500 to=1.000 | G00 X91.500 Y0.000 | G00 Z-0.500)
G01 F150.000 X93.000 Y0.000 Z1.000
  (Support.Bar)
  (MillLine s=[93.000 0.000] e=[100.000 0.000] fr=1.000 to=1.000 | G00 X93.000 Y0.000 | G00 Z1.000)
G01 F150.000 X100.000 Y0.000 Z1.000
  (PullAndSweepHorizontallyFromTo [100.000 0.000 1.000] [100.000 0.000] s=8.000)
  (Support.Bar)
  (MillLine s=[100.000 0.000] e=[94.238 -3.974] fr=1.000 to=1.000 | G00 X100.000 Y0.000 | G00 Z1.000)
G01 F150.000 X94.238 Y-3.974 Z1.000
  (Support.Down)
  (MillLine s=[94.238 -3.974] e=[93.003 -4.826] fr=1.000 to=-0.500 | G00 X94.238 Y-3.974 | G00 Z1.000)
G01 F53.033 X93.003 Y-4.826 Z-0.500
  (Support.Between)
  (MillLine s=[93.003 -4.826] e=[65.837 -23.562] fr=-0.500 to=-0.500 | G00 X93.003 Y-4.826 | G00 Z-0.500)
G01 F150.000 X65.837 Y-23.562 Z-0.500
  (Support.Up)
  (MillLine s=[65.837 -23.562] e=[64.602 -24.413] fr=-0.500 to=1.000 | G00 X65.837 Y-23.562 | G00 Z-0.500)
G01 F150.000 X64.602 Y-24.413 Z1.000
  (Support.Bar)
  (MillLine s=[64.602 -24.413] e=[53.078 -32.362] fr=1.000 to=1.000 | G00 X64.602 Y-24.413 | G00 Z1.000)
G01 F150.000 X53.078 Y-32.362 Z1.000
  (Support.Down)
  (MillLine s=[53.078 -32.362] e=[51.843 -33.213] fr=1.000 to=-0.500 | G00 X53.078 Y-32.362 | G00 Z1.000)
G01 F53.033 X51.843 Y-33.213 Z-0.500
  (Support.Between)
  (MillLine s=[51.843 -33.213] e=[24.677 -51.949] fr=-0.500 to=-0.500 | G00 X51.843 Y-33.213 | G00 Z-0.500)
G01 F150.000 X24.677 Y-51.949 Z-0.500
  (Support.Up)
  (MillLine s=[24.677 -51.949] e=[23.442 -52.801] fr=-0.500 to=1.000 | G00 X24.677 Y-51.949 | G00 Z-0.500)
G01 F150.000 X23.442 Y-52.801 Z1.000
  (Support.Bar)
  (MillLine s=[23.442 -52.801] e=[17.680 -56.775] fr=1.000 to=1.000 | G00 X23.442 Y-52.801 | G00 Z1.000)
G01 F150.000 X17.680 Y-56.775 Z1.000
  (PullAndSweepHorizontallyFromTo [17.680 -56.775 1.000] [17.680 -56.775] s=8.000)
    (DrillOrPullZFromTo 1.000 8.000)
G00 Z8.000
G00 Z8.000
  (Fräslänge:     623 mm   ca.  6 min)
  (Bohrungen:       0 mm   ca.  0 min)
  (Leerfahrten:    10 mm   ca.  1 min)
  (Summe:         633 mm   ca.  6 min)
  (Befehlszahl: 25)
M30
%",
s => Count(s, "Support.Bar") == 2 + 3);
    }

    [TestMethod]
    public void TestMethod27_SlowMillingSEqEOneRun() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s22", "8999.27 Pv.dxf"]));
        Compare("8999.27 Pv_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.27 Pv.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 22.000])
G00 Z22.000
G00 X0.000 Y0.000
  (Model 8999.27P[8999.27 Pv.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 22.000] [40.000 0.000] s=22.000)
    (DrillOrPullZFromTo 22.000 22.000)
G00 Z22.000
G00 X40.000 Y0.000
    (DrillOrPullZFromTo 22.000 11.000)
G00 Z11.000
  (MillHelix l=[40.000 0.000] r=5.000)
G00 X40.000 Y-2.000
    (MillSemiCircle l=5.000)
G02 F150.000 I0 J2.000 X40.000 Y2.000 Z4.250
G02 F150.000 I0 J-2.000 X40.000 Y-2.000 Z4.000
    (MillSemiCircle l=4.000)
G02 F150.000 I0 J2.000 X40.000 Y2.000 Z4.000
G02 F150.000 I0 J-2.000 X40.000 Y-2.000 Z4.000
G00 X40.000 Y0.000
  (MillLine s=[40.000 0.000] e=[60.000 -15.000] fr=4.000 to=4.000 | G00 X40.000 Y0.000 | G00 Z4.000)
G01 F150.000 X60.000 Y-15.000 Z4.000
  (MillLine s=[60.000 -15.000] e=[40.000 -25.000] fr=4.000 to=4.000 | G00 X60.000 Y-15.000 | G00 Z4.000)
G01 F150.000 X40.000 Y-25.000 Z4.000
  (MillLine s=[40.000 -25.000] e=[40.000 0.000] fr=4.000 to=4.000 | G00 X40.000 Y-25.000 | G00 Z4.000)
G01 F150.000 X40.000 Y0.000 Z4.000
  (PullAndSweepHorizontallyFromTo [40.000 0.000 4.000] [0.000 -20.000] s=22.000)
    (DrillOrPullZFromTo 4.000 22.000)
G00 Z22.000
G00 X0.000 Y-20.000
G00 Z22.000
  (Fräslänge:      97 mm   ca.  1 min)
  (Bohrungen:       0 mm   ca.  0 min)
  (Leerfahrten:   118 mm   ca.  1 min)
  (Summe:         215 mm   ca.  2 min)
  (Befehlszahl: 15)
M30
%");
    }

    [TestMethod]
    public void TestMethod28_SlowMillingSNeqEOneRun() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s22", "8999.28 Pv.dxf"]));
        Compare("8999.28 Pv_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.28 Pv.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 22.000])
G00 Z22.000
G00 X0.000 Y0.000
  (Model 8999.28P[8999.28 Pv.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 22.000] [40.000 0.000] s=22.000)
    (DrillOrPullZFromTo 22.000 22.000)
G00 Z22.000
G00 X40.000 Y0.000
    (DrillOrPullZFromTo 22.000 11.000)
G00 Z11.000
  (MillHelix l=[40.000 0.000] r=5.000)
G00 X40.000 Y-2.000
    (MillSemiCircle l=5.000)
G02 F150.000 I0 J2.000 X40.000 Y2.000 Z4.250
G02 F150.000 I0 J-2.000 X40.000 Y-2.000 Z4.000
    (MillSemiCircle l=4.000)
G02 F150.000 I0 J2.000 X40.000 Y2.000 Z4.000
G02 F150.000 I0 J-2.000 X40.000 Y-2.000 Z4.000
G00 X40.000 Y0.000
  (MillLine s=[40.000 0.000] e=[60.000 -15.000] fr=4.000 to=4.000 | G00 X40.000 Y0.000 | G00 Z4.000)
G01 F150.000 X60.000 Y-15.000 Z4.000
  (MillLine s=[60.000 -15.000] e=[40.000 -25.000] fr=4.000 to=4.000 | G00 X60.000 Y-15.000 | G00 Z4.000)
G01 F150.000 X40.000 Y-25.000 Z4.000
  (MillLine s=[40.000 -25.000] e=[40.000 0.000] fr=4.000 to=4.000 | G00 X40.000 Y-25.000 | G00 Z4.000)
G01 F150.000 X40.000 Y0.000 Z4.000
  (MillLine s=[40.000 0.000] e=[0.000 -20.000] fr=4.000 to=4.000 | G00 X40.000 Y0.000 | G00 Z4.000)
G01 F150.000 X0.000 Y-20.000 Z4.000
G00 Z22.000
  (Fräslänge:     142 mm   ca.  2 min)
  (Bohrungen:       0 mm   ca.  0 min)
  (Leerfahrten:    73 mm   ca.  1 min)
  (Summe:         215 mm   ca.  2 min)
  (Befehlszahl: 14)
M30
%");
    }

    [TestMethod]
    public void TestMethod29_SlowMillingSEqEManyRuns() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s22", "8999.29 Pv.dxf"]));
        Compare("8999.29 Pv_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.29 Pv.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 22.000])
G00 Z22.000
G00 X0.000 Y0.000
  (Model 8999.29P[8999.29 Pv.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 22.000] [40.000 0.000] s=22.000)
    (DrillOrPullZFromTo 22.000 22.000)
G00 Z22.000
G00 X40.000 Y0.000
    (DrillOrPullZFromTo 22.000 11.000)
G00 Z11.000
  (MillHelix l=[40.000 0.000] r=5.000)
G00 X40.000 Y-2.000
    (MillSemiCircle l=5.000)
G02 F150.000 I0 J2.000 X40.000 Y2.000 Z4.250
G02 F150.000 I0 J-2.000 X40.000 Y-2.000 Z3.500
    (MillSemiCircle l=3.500)
G02 F150.000 I0 J2.000 X40.000 Y2.000 Z2.750
G02 F150.000 I0 J-2.000 X40.000 Y-2.000 Z2.000
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J2.000 X40.000 Y2.000 Z2.000
G02 F150.000 I0 J-2.000 X40.000 Y-2.000 Z2.000
G00 X40.000 Y0.000
    (DrillOrPullZFromTo 2.000 4.000)
G00 Z4.000
  (MillLine s=[40.000 0.000] e=[60.000 -15.000] fr=4.000 to=4.000 | G00 X40.000 Y0.000 | G00 Z4.000)
G01 F150.000 X60.000 Y-15.000 Z4.000
  (MillLine s=[60.000 -15.000] e=[40.000 -25.000] fr=4.000 to=4.000 | G00 X60.000 Y-15.000 | G00 Z4.000)
G01 F150.000 X40.000 Y-25.000 Z4.000
  (MillLine s=[40.000 -25.000] e=[40.000 0.000] fr=4.000 to=4.000 | G00 X40.000 Y-25.000 | G00 Z4.000)
G01 F150.000 X40.000 Y0.000 Z4.000
    (DrillOrPullZFromTo 4.000 2.500)
G01 F37.500 Z2.500
  (MillLine s=[40.000 0.000] e=[60.000 -15.000] fr=2.500 to=2.500 | G00 X40.000 Y0.000 | G00 Z2.500)
G01 F150.000 X60.000 Y-15.000 Z2.500
    (DrillOrPullZFromTo 2.500 4.000)
G00 Z4.000
  (MillLine s=[60.000 -15.000] e=[40.000 -25.000] fr=4.000 to=4.000 | G00 X60.000 Y-15.000 | G00 Z4.000)
G01 F150.000 X40.000 Y-25.000 Z4.000
    (DrillOrPullZFromTo 4.000 2.500)
G01 F37.500 Z2.500
  (MillLine s=[40.000 -25.000] e=[40.000 0.000] fr=2.500 to=2.500 | G00 X40.000 Y-25.000 | G00 Z2.500)
G01 F150.000 X40.000 Y0.000 Z2.500
    (DrillOrPullZFromTo 2.500 2.000)
G01 F37.500 Z2.000
  (MillLine s=[40.000 0.000] e=[60.000 -15.000] fr=2.000 to=2.000 | G00 X40.000 Y0.000 | G00 Z2.000)
G01 F150.000 X60.000 Y-15.000 Z2.000
    (DrillOrPullZFromTo 2.000 4.000)
G00 Z4.000
  (MillLine s=[60.000 -15.000] e=[40.000 -25.000] fr=4.000 to=4.000 | G00 X60.000 Y-15.000 | G00 Z4.000)
G01 F150.000 X40.000 Y-25.000 Z4.000
    (DrillOrPullZFromTo 4.000 2.000)
G01 F37.500 Z2.000
  (MillLine s=[40.000 -25.000] e=[40.000 0.000] fr=2.000 to=2.000 | G00 X40.000 Y-25.000 | G00 Z2.000)
G01 F150.000 X40.000 Y0.000 Z2.000
  (PullAndSweepHorizontallyFromTo [40.000 0.000 2.000] [0.000 -20.000] s=22.000)
    (DrillOrPullZFromTo 2.000 22.000)
G00 Z22.000
G00 X0.000 Y-20.000
G00 Z22.000
  (Fräslänge:     255 mm   ca.  3 min)
  (Bohrungen:       6 mm   ca.  1 min)
  (Leerfahrten:   125 mm   ca.  1 min)
  (Summe:         386 mm   ca.  3 min)
  (Befehlszahl: 30)
M30
%");
    }

    [TestMethod]
    public void TestMethod30_SlowMillingSNeqEManyRuns() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s22", "8999.30 Pv.dxf"]));
        Compare("8999.30 Pv_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.30 Pv.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 22.000])
G00 Z22.000
G00 X0.000 Y0.000
  (Model 8999.30P[8999.30 Pv.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 22.000] [40.000 0.000] s=22.000)
    (DrillOrPullZFromTo 22.000 22.000)
G00 Z22.000
G00 X40.000 Y0.000
    (DrillOrPullZFromTo 22.000 11.000)
G00 Z11.000
  (MillHelix l=[40.000 0.000] r=5.000)
G00 X40.000 Y-2.000
    (MillSemiCircle l=5.000)
G02 F150.000 I0 J2.000 X40.000 Y2.000 Z4.250
G02 F150.000 I0 J-2.000 X40.000 Y-2.000 Z3.500
    (MillSemiCircle l=3.500)
G02 F150.000 I0 J2.000 X40.000 Y2.000 Z2.750
G02 F150.000 I0 J-2.000 X40.000 Y-2.000 Z2.000
    (MillSemiCircle l=2.000)
G02 F150.000 I0 J2.000 X40.000 Y2.000 Z2.000
G02 F150.000 I0 J-2.000 X40.000 Y-2.000 Z2.000
G00 X40.000 Y0.000
    (DrillOrPullZFromTo 2.000 4.000)
G00 Z4.000
  (MillLine s=[40.000 0.000] e=[60.000 -15.000] fr=4.000 to=4.000 | G00 X40.000 Y0.000 | G00 Z4.000)
G01 F150.000 X60.000 Y-15.000 Z4.000
  (MillLine s=[60.000 -15.000] e=[40.000 -25.000] fr=4.000 to=4.000 | G00 X60.000 Y-15.000 | G00 Z4.000)
G01 F150.000 X40.000 Y-25.000 Z4.000
  (MillLine s=[40.000 -25.000] e=[40.000 0.000] fr=4.000 to=4.000 | G00 X40.000 Y-25.000 | G00 Z4.000)
G01 F150.000 X40.000 Y0.000 Z4.000
  (MillLine s=[40.000 0.000] e=[0.000 -20.000] fr=4.000 to=4.000 | G00 X40.000 Y0.000 | G00 Z4.000)
G01 F150.000 X0.000 Y-20.000 Z4.000
  (MillLine s=[0.000 -20.000] e=[40.000 0.000] fr=4.000 to=4.000 | G00 X0.000 Y-20.000 | G00 Z4.000)
G01 F150.000 X40.000 Y0.000 Z4.000
  (MillLine s=[40.000 0.000] e=[40.000 -25.000] fr=4.000 to=4.000 | G00 X40.000 Y0.000 | G00 Z4.000)
G01 F150.000 X40.000 Y-25.000 Z4.000
  (MillLine s=[40.000 -25.000] e=[60.000 -15.000] fr=4.000 to=4.000 | G00 X40.000 Y-25.000 | G00 Z4.000)
G01 F150.000 X60.000 Y-15.000 Z4.000
  (MillLine s=[60.000 -15.000] e=[40.000 0.000] fr=4.000 to=4.000 | G00 X60.000 Y-15.000 | G00 Z4.000)
G01 F150.000 X40.000 Y0.000 Z4.000
    (DrillOrPullZFromTo 4.000 2.500)
G01 F37.500 Z2.500
  (MillLine s=[40.000 0.000] e=[60.000 -15.000] fr=2.500 to=2.500 | G00 X40.000 Y0.000 | G00 Z2.500)
G01 F150.000 X60.000 Y-15.000 Z2.500
    (DrillOrPullZFromTo 2.500 4.000)
G00 Z4.000
  (MillLine s=[60.000 -15.000] e=[40.000 -25.000] fr=4.000 to=4.000 | G00 X60.000 Y-15.000 | G00 Z4.000)
G01 F150.000 X40.000 Y-25.000 Z4.000
    (DrillOrPullZFromTo 4.000 2.500)
G01 F37.500 Z2.500
  (MillLine s=[40.000 -25.000] e=[40.000 0.000] fr=2.500 to=2.500 | G00 X40.000 Y-25.000 | G00 Z2.500)
G01 F150.000 X40.000 Y0.000 Z2.500
  (MillLine s=[40.000 0.000] e=[0.000 -20.000] fr=2.500 to=2.500 | G00 X40.000 Y0.000 | G00 Z2.500)
G01 F150.000 X0.000 Y-20.000 Z2.500
  (MillLine s=[0.000 -20.000] e=[40.000 0.000] fr=2.500 to=2.500 | G00 X0.000 Y-20.000 | G00 Z2.500)
G01 F150.000 X40.000 Y0.000 Z2.500
  (MillLine s=[40.000 0.000] e=[40.000 -25.000] fr=2.500 to=2.500 | G00 X40.000 Y0.000 | G00 Z2.500)
G01 F150.000 X40.000 Y-25.000 Z2.500
    (DrillOrPullZFromTo 2.500 4.000)
G00 Z4.000
  (MillLine s=[40.000 -25.000] e=[60.000 -15.000] fr=4.000 to=4.000 | G00 X40.000 Y-25.000 | G00 Z4.000)
G01 F150.000 X60.000 Y-15.000 Z4.000
    (DrillOrPullZFromTo 4.000 2.500)
G01 F37.500 Z2.500
  (MillLine s=[60.000 -15.000] e=[40.000 0.000] fr=2.500 to=2.500 | G00 X60.000 Y-15.000 | G00 Z2.500)
G01 F150.000 X40.000 Y0.000 Z2.500
    (DrillOrPullZFromTo 2.500 2.000)
G01 F37.500 Z2.000
  (MillLine s=[40.000 0.000] e=[60.000 -15.000] fr=2.000 to=2.000 | G00 X40.000 Y0.000 | G00 Z2.000)
G01 F150.000 X60.000 Y-15.000 Z2.000
    (DrillOrPullZFromTo 2.000 4.000)
G00 Z4.000
  (MillLine s=[60.000 -15.000] e=[40.000 -25.000] fr=4.000 to=4.000 | G00 X60.000 Y-15.000 | G00 Z4.000)
G01 F150.000 X40.000 Y-25.000 Z4.000
    (DrillOrPullZFromTo 4.000 2.000)
G01 F37.500 Z2.000
  (MillLine s=[40.000 -25.000] e=[40.000 0.000] fr=2.000 to=2.000 | G00 X40.000 Y-25.000 | G00 Z2.000)
G01 F150.000 X40.000 Y0.000 Z2.000
  (MillLine s=[40.000 0.000] e=[0.000 -20.000] fr=2.000 to=2.000 | G00 X40.000 Y0.000 | G00 Z2.000)
G01 F150.000 X0.000 Y-20.000 Z2.000
G00 Z22.000
  (Fräslänge:     623 mm   ca.  6 min)
  (Bohrungen:       7 mm   ca.  1 min)
  (Leerfahrten:    82 mm   ca.  1 min)
  (Summe:         712 mm   ca.  7 min)
  (Befehlszahl: 41)
M30
%");
    }

    [TestMethod]
    public void TestMethod31_SimpleVariables() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s22", "/j90", "/i0.6", "8999.31P.dxf"]));
        Compare("8999.31P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.31P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 22.000])
G00 Z22.000
G00 X0.000 Y0.000
  (Model 8999.31P[8999.31P.dxf])
  (START Subpath 8998.31T[8998.31-8998.34P.dxf] t=[ [50.000 260.000]=>[-0.000 -0.000] / [90.000 260.000]=>[40.000 -0.000] ])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 22.000] [-0.000 -0.000] s=15.000)
    (DrillOrPullZFromTo 22.000 1.000)
G00 Z10.000
G01 F37.500 Z1.000
  (MillLine s=[-0.000 -0.000] e=[40.000 -0.000] fr=1.000 to=1.000 | G00 X0.000 Y0.000 | G00 Z1.000)
G01 F150.000 X40.000 Y-0.000 Z1.000
  (PullAndSweepHorizontallyFromTo [40.000 -0.000 1.000] [40.000 -0.000] s=15.000)
    (DrillOrPullZFromTo 1.000 15.000)
G00 Z15.000
  (END Subpath 8998.31T[8998.31-8998.34P.dxf] t=[ [50.000 260.000]=>[-0.000 -0.000] / [90.000 260.000]=>[40.000 -0.000] ])
G00 Z22.000
  (Fräslänge:      40 mm   ca.  1 min)
  (Bohrungen:       9 mm   ca.  1 min)
  (Leerfahrten:    33 mm   ca.  1 min)
  (Summe:          82 mm   ca.  1 min)
  (Befehlszahl: 5)
M30
%");
    }

    [TestMethod]
    public void TestMethod32_VariablesWithDiamonds() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s22", "/j90", "8999.32P.dxf"]));
        Compare("8999.32P_VAR_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.32P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 22.000])
G00 Z22.000
G00 X0.000 Y0.000
  (Model 8999.32P[8999.32P.dxf])
  (START Subpath 8998.31T[8998.31-8998.34P.dxf] t=[ [50.000 260.000]=>[-0.000 -0.000] / [90.000 260.000]=>[40.000 -0.000] ])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 22.000] [-0.000 -0.000] s=15.000)
    (DrillOrPullZFromTo 22.000 1.000)
G00 Z10.000
G01 F37.500 Z1.000
  (MillLine s=[-0.000 -0.000] e=[40.000 -0.000] fr=1.000 to=1.000 | G00 X0.000 Y0.000 | G00 Z1.000)
G01 F150.000 X40.000 Y-0.000 Z1.000
  (PullAndSweepHorizontallyFromTo [40.000 -0.000 1.000] [40.000 -0.000] s=15.000)
    (DrillOrPullZFromTo 1.000 15.000)
G00 Z15.000
  (END Subpath 8998.31T[8998.31-8998.34P.dxf] t=[ [50.000 260.000]=>[-0.000 -0.000] / [90.000 260.000]=>[40.000 -0.000] ])
  (PullAndSweepHorizontallyFromTo [40.000 -0.000 15.000] [0.000 -25.000] s=22.000)
    (DrillOrPullZFromTo 15.000 22.000)
G00 Z22.000
G00 X0.000 Y-25.000
  (START Subpath 8998.31R[8998.31-8998.34P.dxf] t=[ [50.000 225.000]=>[-0.000 -25.000] / [90.000 225.000]=>[40.000 -25.000] ])
  (START Subpath 8998.31T[8998.31-8998.34P.dxf] t=[ [50.000 260.000]=>[-0.000 -25.000] / [90.000 260.000]=>[40.000 -25.000] ])
  (PullAndSweepHorizontallyFromTo [0.000 -25.000 22.000] [-0.000 -25.000] s=15.000)
    (DrillOrPullZFromTo 22.000 1.000)
G00 Z10.000
G01 F37.500 Z1.000
  (MillLine s=[-0.000 -25.000] e=[40.000 -25.000] fr=1.000 to=1.000 | G00 X0.000 Y-25.000 | G00 Z1.000)
G01 F150.000 X40.000 Y-25.000 Z1.000
  (PullAndSweepHorizontallyFromTo [40.000 -25.000 1.000] [40.000 -25.000] s=15.000)
    (DrillOrPullZFromTo 1.000 15.000)
G00 Z15.000
  (END Subpath 8998.31T[8998.31-8998.34P.dxf] t=[ [50.000 260.000]=>[-0.000 -25.000] / [90.000 260.000]=>[40.000 -25.000] ])
  (END Subpath 8998.31R[8998.31-8998.34P.dxf] t=[ [50.000 225.000]=>[-0.000 -25.000] / [90.000 225.000]=>[40.000 -25.000] ])
  (PullAndSweepHorizontallyFromTo [40.000 -25.000 15.000] [0.000 -40.000] s=22.000)
    (DrillOrPullZFromTo 15.000 22.000)
G00 Z22.000
G00 X0.000 Y-40.000
  (START Subpath 8998.31S[8998.31-8998.34P.dxf] t=[ [50.000 195.000]=>[-0.000 -40.000] / [90.000 195.000]=>[40.000 -40.000] ])
  (START Subpath 8998.31T[8998.31-8998.34P.dxf] t=[ [50.000 260.000]=>[-0.000 -40.000] / [90.000 260.000]=>[40.000 -40.000] ])
  (PullAndSweepHorizontallyFromTo [0.000 -40.000 22.000] [-0.000 -40.000] s=15.000)
    (DrillOrPullZFromTo 22.000 1.000)
G00 Z10.000
G01 F37.500 Z1.000
  (MillLine s=[-0.000 -40.000] e=[40.000 -40.000] fr=1.000 to=1.000 | G00 X0.000 Y-40.000 | G00 Z1.000)
G01 F150.000 X40.000 Y-40.000 Z1.000
  (PullAndSweepHorizontallyFromTo [40.000 -40.000 1.000] [40.000 -40.000] s=15.000)
    (DrillOrPullZFromTo 1.000 15.000)
G00 Z15.000
  (END Subpath 8998.31T[8998.31-8998.34P.dxf] t=[ [50.000 260.000]=>[-0.000 -40.000] / [90.000 260.000]=>[40.000 -40.000] ])
  (END Subpath 8998.31S[8998.31-8998.34P.dxf] t=[ [50.000 195.000]=>[-0.000 -40.000] / [90.000 195.000]=>[40.000 -40.000] ])
  (PullAndSweepHorizontallyFromTo [40.000 -40.000 15.000] [0.000 -55.000] s=22.000)
    (DrillOrPullZFromTo 15.000 22.000)
G00 Z22.000
G00 X0.000 Y-55.000
  (START Subpath 8998.31T[8998.31-8998.34P.dxf] t=[ [50.000 260.000]=>[-0.000 -55.000] / [90.000 260.000]=>[40.000 -55.000] ])
  (PullAndSweepHorizontallyFromTo [0.000 -55.000 22.000] [-0.000 -55.000] s=15.000)
    (DrillOrPullZFromTo 22.000 2.000)
G00 Z10.000
G01 F37.500 Z2.000
  (MillLine s=[-0.000 -55.000] e=[40.000 -55.000] fr=2.000 to=2.000 | G00 X0.000 Y-55.000 | G00 Z2.000)
G01 F150.000 X40.000 Y-55.000 Z2.000
  (PullAndSweepHorizontallyFromTo [40.000 -55.000 2.000] [40.000 -55.000] s=15.000)
    (DrillOrPullZFromTo 2.000 15.000)
G00 Z15.000
  (END Subpath 8998.31T[8998.31-8998.34P.dxf] t=[ [50.000 260.000]=>[-0.000 -55.000] / [90.000 260.000]=>[40.000 -55.000] ])
G00 Z22.000
  (Fräslänge:     160 mm   ca.  2 min)
  (Bohrungen:      35 mm   ca.  2 min)
  (Leerfahrten:   264 mm   ca.  1 min)
  (Summe:         459 mm   ca.  4 min)
  (Befehlszahl: 23)
M30
%");
    }

    [TestMethod]
    public void TestMethod33_DeepLineWith2Supports() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s8", "8999.33 Pv.dxf"]));
        Compare("8999.33 Pv_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.33 Pv.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 8.000])
G00 Z8.000
G00 X0.000 Y0.000
  (Model 8999.33P[8999.33 Pv.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 8.000] [0.000 0.000] s=8.000)
    (DrillOrPullZFromTo 8.000 3.000)
G00 Z5.000
  (MillLine s=[0.000 0.000] e=[5.671 0.000] fr=5.000 to=4.000 | G00 X0.000 Y0.000 | G00 Z5.000)
G01 F150.000 X5.671 Y0.000 Z4.000
  (MillLine s=[5.671 0.000] e=[0.000 0.000] fr=4.000 to=3.000 | G00 X5.671 Y0.000 | G00 Z4.000)
G01 F150.000 X0.000 Y0.000 Z3.000
  (MillLine s=[0.000 0.000] e=[100.000 0.000] fr=3.000 to=3.000 | G00 X0.000 Y0.000 | G00 Z3.000)
G01 F150.000 X100.000 Y0.000 Z3.000
  (PullAndSweepHorizontallyFromTo [100.000 0.000 3.000] [100.000 0.000] s=8.000)
    (DrillOrPullZFromTo 3.000 2.500)
  (MillLine s=[100.000 0.000] e=[94.329 0.000] fr=3.000 to=2.750 | G00 X100.000 Y0.000 | G00 Z3.000)
G01 F150.000 X94.329 Y0.000 Z2.750
  (MillLine s=[94.329 0.000] e=[100.000 0.000] fr=2.750 to=2.500 | G00 X94.329 Y0.000 | G00 Z2.750)
G01 F150.000 X100.000 Y0.000 Z2.500
  (Support.Bar)
  (MillLine s=[100.000 0.000] e=[93.000 0.000] fr=2.500 to=2.500 | G00 X100.000 Y0.000 | G00 Z2.500)
G01 F150.000 X93.000 Y0.000 Z2.500
  (Support.Down)
  (MillLine s=[93.000 0.000] e=[90.000 0.000] fr=2.500 to=1.000 | G00 X93.000 Y0.000 | G00 Z2.500)
G01 F53.033 X90.000 Y0.000 Z1.000
  (Support.Between)
  (MillLine s=[90.000 0.000] e=[10.000 0.000] fr=1.000 to=1.000 | G00 X90.000 Y0.000 | G00 Z1.000)
G01 F150.000 X10.000 Y0.000 Z1.000
  (Support.Up)
  (MillLine s=[10.000 0.000] e=[7.000 0.000] fr=1.000 to=2.500 | G00 X10.000 Y0.000 | G00 Z1.000)
G01 F150.000 X7.000 Y0.000 Z2.500
  (Support.Bar)
  (MillLine s=[7.000 0.000] e=[0.000 0.000] fr=2.500 to=2.500 | G00 X7.000 Y0.000 | G00 Z2.500)
G01 F150.000 X0.000 Y0.000 Z2.500
  (PullAndSweepHorizontallyFromTo [0.000 0.000 2.500] [0.000 0.000] s=8.000)
  (Support.Bar)
  (MillLine s=[0.000 0.000] e=[7.000 0.000] fr=2.500 to=2.500 | G00 X0.000 Y0.000 | G00 Z2.500)
G01 F150.000 X7.000 Y0.000 Z2.500
  (Support.Down)
  (MillLine s=[7.000 0.000] e=[10.000 0.000] fr=2.500 to=-0.500 | G00 X7.000 Y0.000 | G00 Z2.500)
G01 F53.033 X10.000 Y0.000 Z-0.500
  (Support.Between)
  (MillLine s=[10.000 0.000] e=[90.000 0.000] fr=-0.500 to=-0.500 | G00 X10.000 Y0.000 | G00 Z-0.500)
G01 F150.000 X90.000 Y0.000 Z-0.500
  (Support.Up)
  (MillLine s=[90.000 0.000] e=[93.000 0.000] fr=-0.500 to=2.500 | G00 X90.000 Y0.000 | G00 Z-0.500)
G01 F150.000 X93.000 Y0.000 Z2.500
  (Support.Bar)
  (MillLine s=[93.000 0.000] e=[100.000 0.000] fr=2.500 to=2.500 | G00 X93.000 Y0.000 | G00 Z2.500)
G01 F150.000 X100.000 Y0.000 Z2.500
  (PullAndSweepHorizontallyFromTo [100.000 0.000 2.500] [100.000 0.000] s=8.000)
    (DrillOrPullZFromTo 2.500 8.000)
G00 Z8.000
G00 Z8.000
  (Fräslänge:     323 mm   ca.  4 min)
  (Bohrungen:       0 mm   ca.  0 min)
  (Leerfahrten:     9 mm   ca.  1 min)
  (Summe:         331 mm   ca.  4 min)
  (Befehlszahl: 18)
M30
%");
    }

    [TestMethod]
    public void TestMethod31_34_CheckSubpathsWithVariables() {
        Assert.AreEqual(1, Program.Main(["/f150", "/v500", "/s8", "/c", "8998.31-8998.34P.dxf"]));
    }

    [TestMethod]
    public void TestMethod34_PartslistTest() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s20", "8999.34P.dxf"]));
        Compare("8999.34P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.34P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 20.000])
G00 Z20.000
G00 X0.000 Y0.000
  (Model 8999.34P[8999.34P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 20.000] [30.000 20.000] s=20.000)
    (DrillOrPullZFromTo 20.000 20.000)
G00 Z20.000
G00 X30.000 Y20.000
  (START Subpath 8998.34P[8998.31-8998.34P.dxf] t=[ [95.000 155.000]=>[30.000 20.000] / [95.000 65.000]=>[30.000 -70.000] ])
  (START Subpath 8998.34D[8998.31-8998.34P.dxf] t=[ [45.000 155.000]=>[30.000 20.000] / [45.000 125.000]=>[30.000 -10.000] ])
  (PullAndSweepHorizontallyFromTo [30.000 20.000 20.000] [30.000 20.000] s=4.000)
    (DrillOrPullZFromTo 20.000 0.500)
G00 Z2.000
  (MillLine s=[30.000 20.000] e=[33.403 17.448] fr=2.000 to=1.250 | G00 X30.000 Y20.000 | G00 Z2.000)
G01 F150.000 X33.403 Y17.448 Z1.250
  (MillLine s=[33.403 17.448] e=[30.000 20.000] fr=1.250 to=0.500 | G00 X33.403 Y17.448 | G00 Z1.250)
G01 F150.000 X30.000 Y20.000 Z0.500
  (MillLine s=[30.000 20.000] e=[50.000 5.000] fr=0.500 to=0.500 | G00 X30.000 Y20.000 | G00 Z0.500)
G01 F150.000 X50.000 Y5.000 Z0.500
  (PullAndSweepHorizontallyFromTo [50.000 5.000 0.500] [50.000 5.000] s=4.000)
    (DrillOrPullZFromTo 0.500 1.000)
G00 Z1.000
  (MillLine s=[50.000 5.000] e=[30.000 -10.000] fr=1.000 to=1.000 | G00 X50.000 Y5.000 | G00 Z1.000)
G01 F150.000 X30.000 Y-10.000 Z1.000
  (PullAndSweepHorizontallyFromTo [30.000 -10.000 1.000] [30.000 20.000] s=4.000)
    (DrillOrPullZFromTo 1.000 4.000)
G00 Z4.000
G00 X30.000 Y20.000
    (DrillOrPullZFromTo 4.000 -0.500)
G00 Z2.000
  (MillLine s=[30.000 20.000] e=[33.403 17.448] fr=2.000 to=0.750 | G00 X30.000 Y20.000 | G00 Z2.000)
G01 F133.000 X33.403 Y17.448 Z0.750
  (MillLine s=[33.403 17.448] e=[30.000 20.000] fr=0.750 to=-0.500 | G00 X33.403 Y17.448 | G00 Z0.750)
G01 F133.000 X30.000 Y20.000 Z-0.500
  (MillLine s=[30.000 20.000] e=[50.000 5.000] fr=-0.500 to=-0.500 | G00 X30.000 Y20.000 | G00 Z-0.500)
G01 F150.000 X50.000 Y5.000 Z-0.500
  (PullAndSweepHorizontallyFromTo [50.000 5.000 -0.500] [30.000 -10.000] s=4.000)
    (DrillOrPullZFromTo -0.500 4.000)
G00 Z4.000
G00 X30.000 Y-10.000
  (END Subpath 8998.34D[8998.31-8998.34P.dxf] t=[ [45.000 155.000]=>[30.000 20.000] / [45.000 125.000]=>[30.000 -10.000] ])
  (START Subpath 8998.34V[8998.31-8998.34P.dxf] t=[ [45.000 115.000]=>[30.000 -10.000] / [45.000 85.000]=>[30.000 -40.000] ])
  (PullAndSweepHorizontallyFromTo [30.000 -10.000 4.000] [30.000 -10.000] s=4.000)
    (DrillOrPullZFromTo 4.000 1.000)
G00 Z2.000
  (MillLine s=[30.000 -10.000] e=[34.253 -10.000] fr=2.000 to=1.500 | G00 X30.000 Y-10.000 | G00 Z2.000)
G01 F150.000 X34.253 Y-10.000 Z1.500
  (MillLine s=[34.253 -10.000] e=[30.000 -10.000] fr=1.500 to=1.000 | G00 X34.253 Y-10.000 | G00 Z1.500)
G01 F150.000 X30.000 Y-10.000 Z1.000
  (MillLine s=[30.000 -10.000] e=[50.000 -10.000] fr=1.000 to=1.000 | G00 X30.000 Y-10.000 | G00 Z1.000)
G01 F150.000 X50.000 Y-10.000 Z1.000
  (PullAndSweepHorizontallyFromTo [50.000 -10.000 1.000] [50.000 -10.000] s=4.000)
    (DrillOrPullZFromTo 1.000 0.500)
  (MillLine s=[50.000 -10.000] e=[50.000 -14.253] fr=1.000 to=0.750 | G00 X50.000 Y-10.000 | G00 Z1.000)
G01 F150.000 X50.000 Y-14.253 Z0.750
  (MillLine s=[50.000 -14.253] e=[50.000 -10.000] fr=0.750 to=0.500 | G00 X50.000 Y-14.253 | G00 Z0.750)
G01 F150.000 X50.000 Y-10.000 Z0.500
  (MillLine s=[50.000 -10.000] e=[50.000 -40.000] fr=0.500 to=0.500 | G00 X50.000 Y-10.000 | G00 Z0.500)
G01 F150.000 X50.000 Y-40.000 Z0.500
  (PullAndSweepHorizontallyFromTo [50.000 -40.000 0.500] [50.000 -40.000] s=4.000)
    (DrillOrPullZFromTo 0.500 1.000)
G00 Z1.000
  (MillLine s=[50.000 -40.000] e=[30.000 -40.000] fr=1.000 to=1.000 | G00 X50.000 Y-40.000 | G00 Z1.000)
G01 F150.000 X30.000 Y-40.000 Z1.000
  (PullAndSweepHorizontallyFromTo [30.000 -40.000 1.000] [50.000 -10.000] s=4.000)
    (DrillOrPullZFromTo 1.000 4.000)
G00 Z4.000
G00 X50.000 Y-10.000
    (DrillOrPullZFromTo 4.000 -0.500)
G00 Z2.000
  (MillLine s=[50.000 -10.000] e=[50.000 -14.253] fr=2.000 to=0.750 | G00 X50.000 Y-10.000 | G00 Z2.000)
G01 F133.000 X50.000 Y-14.253 Z0.750
  (MillLine s=[50.000 -14.253] e=[50.000 -10.000] fr=0.750 to=-0.500 | G00 X50.000 Y-14.253 | G00 Z0.750)
G01 F133.000 X50.000 Y-10.000 Z-0.500
  (MillLine s=[50.000 -10.000] e=[50.000 -40.000] fr=-0.500 to=-0.500 | G00 X50.000 Y-10.000 | G00 Z-0.500)
G01 F150.000 X50.000 Y-40.000 Z-0.500
  (PullAndSweepHorizontallyFromTo [50.000 -40.000 -0.500] [30.000 -40.000] s=4.000)
    (DrillOrPullZFromTo -0.500 4.000)
G00 Z4.000
G00 X30.000 Y-40.000
  (END Subpath 8998.34V[8998.31-8998.34P.dxf] t=[ [45.000 115.000]=>[30.000 -10.000] / [45.000 85.000]=>[30.000 -40.000] ])
  (START Subpath 8998.34D[8998.31-8998.34P.dxf] t=[ [45.000 155.000]=>[30.000 -40.000] / [45.000 125.000]=>[30.000 -70.000] ])
  (PullAndSweepHorizontallyFromTo [30.000 -40.000 4.000] [30.000 -40.000] s=4.000)
    (DrillOrPullZFromTo 4.000 0.500)
G00 Z2.000
  (MillLine s=[30.000 -40.000] e=[33.403 -42.552] fr=2.000 to=1.250 | G00 X30.000 Y-40.000 | G00 Z2.000)
G01 F150.000 X33.403 Y-42.552 Z1.250
  (MillLine s=[33.403 -42.552] e=[30.000 -40.000] fr=1.250 to=0.500 | G00 X33.403 Y-42.552 | G00 Z1.250)
G01 F150.000 X30.000 Y-40.000 Z0.500
  (MillLine s=[30.000 -40.000] e=[50.000 -55.000] fr=0.500 to=0.500 | G00 X30.000 Y-40.000 | G00 Z0.500)
G01 F150.000 X50.000 Y-55.000 Z0.500
  (PullAndSweepHorizontallyFromTo [50.000 -55.000 0.500] [50.000 -55.000] s=4.000)
    (DrillOrPullZFromTo 0.500 1.000)
G00 Z1.000
  (MillLine s=[50.000 -55.000] e=[30.000 -70.000] fr=1.000 to=1.000 | G00 X50.000 Y-55.000 | G00 Z1.000)
G01 F150.000 X30.000 Y-70.000 Z1.000
  (PullAndSweepHorizontallyFromTo [30.000 -70.000 1.000] [30.000 -40.000] s=4.000)
    (DrillOrPullZFromTo 1.000 4.000)
G00 Z4.000
G00 X30.000 Y-40.000
    (DrillOrPullZFromTo 4.000 -0.500)
G00 Z2.000
  (MillLine s=[30.000 -40.000] e=[33.403 -42.552] fr=2.000 to=0.750 | G00 X30.000 Y-40.000 | G00 Z2.000)
G01 F133.000 X33.403 Y-42.552 Z0.750
  (MillLine s=[33.403 -42.552] e=[30.000 -40.000] fr=0.750 to=-0.500 | G00 X33.403 Y-42.552 | G00 Z0.750)
G01 F133.000 X30.000 Y-40.000 Z-0.500
  (MillLine s=[30.000 -40.000] e=[50.000 -55.000] fr=-0.500 to=-0.500 | G00 X30.000 Y-40.000 | G00 Z-0.500)
G01 F150.000 X50.000 Y-55.000 Z-0.500
  (PullAndSweepHorizontallyFromTo [50.000 -55.000 -0.500] [30.000 -70.000] s=4.000)
    (DrillOrPullZFromTo -0.500 4.000)
G00 Z4.000
G00 X30.000 Y-70.000
  (END Subpath 8998.34D[8998.31-8998.34P.dxf] t=[ [45.000 155.000]=>[30.000 -40.000] / [45.000 125.000]=>[30.000 -70.000] ])
  (END Subpath 8998.34P[8998.31-8998.34P.dxf] t=[ [95.000 155.000]=>[30.000 20.000] / [95.000 65.000]=>[30.000 -70.000] ])
  (PullAndSweepHorizontallyFromTo [30.000 -70.000 4.000] [0.000 -35.000] s=20.000)
    (DrillOrPullZFromTo 4.000 20.000)
G00 Z20.000
G00 X0.000 Y-35.000
G00 Z20.000
  (Fräslänge:     310 mm   ca.  3 min)
  (Bohrungen:       0 mm   ca.  0 min)
  (Leerfahrten:   316 mm   ca.  1 min)
  (Summe:         626 mm   ca.  4 min)
  (Befehlszahl: 50)
M30
%");
    }

    [TestMethod]
    public void TestMethod35_SubpathWithHeight() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s5", "/x", "O2", "8999.35P.dxf"]));
        Compare("8999.35P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.35P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
  (Model 8999.11P[8999.35P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 5.000] [20.000 0.000] s=5.000)
    (DrillOrPullZFromTo 5.000 5.000)
G00 Z5.000
G00 X20.000 Y0.000
  (START Subpath 8998.2P[8998.dxf] t=[ [120.000 170.000]=>[20.000 0.000] / [120.000 100.000]=>[20.000 70.000] ])
  (PullAndSweepHorizontallyFromTo [20.000 0.000 5.000] [20.000 0.000] s=7.000)
    (DrillOrPullZFromTo 5.000 1.800)
G00 Z3.000
  (MillLine s=[20.000 0.000] e=[17.594 2.406] fr=3.000 to=2.400 | G00 X20.000 Y0.000 | G00 Z3.000)
G01 F150.000 X17.594 Y2.406 Z2.400
  (MillLine s=[17.594 2.406] e=[20.000 0.000] fr=2.400 to=1.800 | G00 X17.594 Y2.406 | G00 Z2.400)
G01 F150.000 X20.000 Y0.000 Z1.800
  (MillLine s=[20.000 0.000] e=[0.000 20.000] fr=1.800 to=1.800 | G00 X20.000 Y0.000 | G00 Z1.800)
G01 F150.000 X0.000 Y20.000 Z1.800
  (PullAndSweepHorizontallyFromTo [0.000 20.000 1.800] [0.000 20.000] s=7.000)
  (MillLine s=[0.000 20.000] e=[0.000 50.000] fr=1.800 to=1.800 | G00 X0.000 Y20.000 | G00 Z1.800)
G01 F150.000 X0.000 Y50.000 Z1.800
  (PullAndSweepHorizontallyFromTo [0.000 50.000 1.800] [0.000 50.000] s=7.000)
  (MillLine s=[0.000 50.000] e=[20.000 70.000] fr=1.800 to=1.800 | G00 X0.000 Y50.000 | G00 Z1.800)
G01 F150.000 X20.000 Y70.000 Z1.800
  (PullAndSweepHorizontallyFromTo [20.000 70.000 1.800] [20.000 70.000] s=7.000)
    (DrillOrPullZFromTo 1.800 1.700)
  (MillLine s=[20.000 70.000] e=[17.594 67.594] fr=1.800 to=1.750 | G00 X20.000 Y70.000 | G00 Z1.800)
G01 F150.000 X17.594 Y67.594 Z1.750
  (MillLine s=[17.594 67.594] e=[20.000 70.000] fr=1.750 to=1.700 | G00 X17.594 Y67.594 | G00 Z1.750)
G01 F150.000 X20.000 Y70.000 Z1.700
  (MillLine s=[20.000 70.000] e=[0.000 50.000] fr=1.700 to=1.700 | G00 X20.000 Y70.000 | G00 Z1.700)
G01 F150.000 X0.000 Y50.000 Z1.700
  (PullAndSweepHorizontallyFromTo [0.000 50.000 1.700] [0.000 50.000] s=7.000)
  (MillLine s=[0.000 50.000] e=[0.000 20.000] fr=1.700 to=1.700 | G00 X0.000 Y50.000 | G00 Z1.700)
G01 F150.000 X0.000 Y20.000 Z1.700
  (PullAndSweepHorizontallyFromTo [0.000 20.000 1.700] [0.000 20.000] s=7.000)
  (MillLine s=[0.000 20.000] e=[20.000 0.000] fr=1.700 to=1.700 | G00 X0.000 Y20.000 | G00 Z1.700)
G01 F150.000 X20.000 Y0.000 Z1.700
  (PullAndSweepHorizontallyFromTo [20.000 0.000 1.700] [20.000 70.000] s=7.000)
    (DrillOrPullZFromTo 1.700 7.000)
G00 Z7.000
G00 X20.000 Y70.000
  (END Subpath 8998.2P[8998.dxf] t=[ [120.000 170.000]=>[20.000 0.000] / [120.000 100.000]=>[20.000 70.000] ])
  (PullAndSweepHorizontallyFromTo [20.000 70.000 7.000] [0.000 70.000] s=5.000)
    (DrillOrPullZFromTo 7.000 5.000)
G00 Z5.000
G00 X0.000 Y70.000
G00 Z5.000
  (Fräslänge:     187 mm   ca.  2 min)
  (Bohrungen:       0 mm   ca.  0 min)
  (Leerfahrten:   119 mm   ca.  1 min)
  (Summe:         306 mm   ca.  3 min)
  (Befehlszahl: 18)
M30
%");
    }

    [TestMethod]
    public void TestMethod36_ZProbesOnArc() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s5", "/z50", "8999.36P.dxf"]));
        Compare("8999.36P_Clean.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.36P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
  (Model 8999.36P[8999.36P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 5.000] [-0.000 0.000] s=5.000)
    (DrillOrPullZFromTo 5.000 0.800)
G00 Z2.000(=2.000+0.787*[#51-2.000]+0.213*[#52-2.000])
  (MillArc l=[28.843 91.433] r=95.874 a0=252.492 a1=254.525 fr=2.000 to=1.400 p0=[-0.000 0.000] p1=[3.263 -0.966] | G00 X0.000 Y0.000 | G00 Z2.000)
G03 F150.000 I28.843 J91.433 X3.263 Y-0.966 Z1.400(=1.400+0.787*[#51-2.000]+0.213*[#52-2.000])
  (MillArc l=[28.843 91.433] r=95.874 a0=254.525 a1=252.492 fr=1.400 to=0.800 p0=[3.263 -0.966] p1=[-0.000 0.000] | G00 X3.263 Y-0.966 | G00 Z1.400)
G02 F150.000 I25.581 J92.399 X-0.000 Y0.000 Z0.800(=0.800+0.789*[#51-2.000]+0.211*[#52-2.000])
  (MillArc l=[28.843 91.433] r=95.874 a0=252.492 a1=287.508 fr=0.800 to=0.800 p0=[-0.000 0.000] p1=[57.687 0.000] | G00 X0.000 Y0.000 | G00 Z0.800)
G03 F150.000 I28.843 J91.433 X57.687 Y0.000 Z0.800(=0.800+0.787*[#51-2.000]+0.213*[#52-2.000])
  (PullAndSweepHorizontallyFromTo [57.687 0.000 0.800] [-0.000 0.000] s=5.000)
    (DrillOrPullZFromTo 0.800 5.000)
G00 Z5.000(=5.000+0.788*[#52-2.000]+0.212*[#51-2.000])
G00 X-0.000 Y0.000
    (DrillOrPullZFromTo 5.000 -0.300)
G00 Z2.000(=2.000+0.787*[#51-2.000]+0.213*[#52-2.000])
  (MillArc l=[28.843 91.433] r=95.874 a0=252.492 a1=254.525 fr=2.000 to=0.850 p0=[-0.000 0.000] p1=[3.263 -0.966] | G00 X-0.000 Y0.000 | G00 Z2.000)
G03 F117.125 I28.843 J91.433 X3.263 Y-0.966 Z0.850(=0.850+0.787*[#51-2.000]+0.213*[#52-2.000])
  (MillArc l=[28.843 91.433] r=95.874 a0=254.525 a1=252.492 fr=0.850 to=-0.300 p0=[3.263 -0.966] p1=[-0.000 0.000] | G00 X3.263 Y-0.966 | G00 Z0.850)
G02 F117.125 I25.581 J92.399 X-0.000 Y0.000 Z-0.300(=-0.300+0.789*[#51-2.000]+0.211*[#52-2.000])
  (MillArc l=[28.843 91.433] r=95.874 a0=252.492 a1=287.508 fr=-0.300 to=-0.300 p0=[-0.000 0.000] p1=[57.687 0.000] | G00 X-0.000 Y0.000 | G00 Z-0.300)
G03 F150.000 I28.843 J91.433 X57.687 Y0.000 Z-0.300(=-0.300+0.787*[#51-2.000]+0.213*[#52-2.000])
  (PullAndSweepHorizontallyFromTo [57.687 0.000 -0.300] [57.687 0.000] s=5.000)
    (DrillOrPullZFromTo -0.300 5.000)
G00 Z5.000(=5.000+0.788*[#52-2.000]+0.212*[#51-2.000])
G00 Z5.000
  (Fräslänge:     131 mm   ca.  2 min)
  (Bohrungen:       0 mm   ca.  0 min)
  (Leerfahrten:    73 mm   ca.  1 min)
  (Summe:         204 mm   ca.  2 min)
  (Befehlszahl: 12)
M30
%");
        Compare("8999.36P_Z.txt", $@"([57.606 242.590]/TH=2.000) #51=
([97.060 242.020]/TH=2.000) #52=");
        Compare("8999.36P_Probing.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.36P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
G00 X8.677 Y10.098
G00 Z4.000
G38.3 Z0 F50.000
G04 P4
G00 Z5.000
G00 X48.131 Y9.528
G00 Z4.000
G38.3 Z0 F50.000
G04 P4
G00 Z5.000
G00 X0.000 Y0.000
G00 Z5.000
M30
%");
    }

    private class TemporaryDir : IDisposable {
        private readonly string _path;

        public TemporaryDir(string fileName, Dictionary<string, string> replacements) {
            _path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(_path);
            string content = File.ReadAllText(fileName);

            foreach (var kvp in replacements) {
                content = content.Replace(kvp.Key, kvp.Value);
            }

            File.WriteAllText(Path.Combine(_path, fileName), content);
        }
        public void Dispose() {
            try {
                Directory.Delete(_path, recursive: true);
            } catch {
                // Ignore exceptions during cleanup
            }
        }

        internal string Combine(string v) => Path.Combine(_path, v);
    }

    [TestMethod]
    public void TestMethod37_ZProbesOnSubpathArc_noH_noH() {
        using (var tempDir = new TemporaryDir("8999.37P.dxf",
                new Dictionary<string, string> { { "##S", "T1" }, { "##Z", "" } })) {
            Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s5", "/z50", "/j90", "/d.", tempDir.Combine("8999.37P.dxf")]));
            Compare(tempDir.Combine("8999.37P_Clean.gcode"), $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.37P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
  (Model 8999.37P[8999.37P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 5.000] [20.000 0.000] s=5.000)
    (DrillOrPullZFromTo 5.000 5.000)
G00 Z5.000(=5.000+0.461*[#51-1.000]+0.345*[#52-1.000]+0.194*[#53-1.000])
G00 X20.000 Y0.000
  (START Subpath 8998.2P[8998.dxf] t=[ [120.000 170.000]=>[20.000 0.000] / [120.000 100.000]=>[20.000 70.000] ])
  (PullAndSweepHorizontallyFromTo [20.000 0.000 5.000] [20.000 0.000] s=5.000)
    (DrillOrPullZFromTo 5.000 -0.300)
G00 Z1.000(=1.000+0.606*[#51-1.000]+0.273*[#52-1.000]+0.121*[#53-1.000])
G01 F37.500 Z-0.300(=-0.300+0.606*[#51-1.000]+0.273*[#52-1.000]+0.121*[#53-1.000])
  (MillLine s=[20.000 0.000] e=[0.000 20.000] fr=-0.300 to=-0.300 | G00 X20.000 Y0.000 | G00 Z-0.300)
G01 F150.000 X0.000 Y20.000 Z-0.300(=-0.300+0.606*[#51-1.000]+0.273*[#52-1.000]+0.121*[#53-1.000])
  (PullAndSweepHorizontallyFromTo [0.000 20.000 -0.300] [0.000 20.000] s=5.000)
  (MillLine s=[0.000 20.000] e=[0.000 50.000] fr=-0.300 to=-0.300 | G00 X0.000 Y20.000 | G00 Z-0.300)
G01 F150.000 X0.000 Y50.000 Z-0.300(=-0.300+0.392*[#51-1.000]+0.391*[#52-1.000]+0.217*[#53-1.000])
  (PullAndSweepHorizontallyFromTo [0.000 50.000 -0.300] [0.000 50.000] s=5.000)
  (MillLine s=[0.000 50.000] e=[20.000 70.000] fr=-0.300 to=-0.300 | G00 X0.000 Y50.000 | G00 Z-0.300)
G01 F150.000 X20.000 Y70.000 Z-0.300(=-0.300+0.368*[#53-1.000]+0.365*[#52-1.000]+0.268*[#51-1.000])
  (PullAndSweepHorizontallyFromTo [20.000 70.000 -0.300] [20.000 70.000] s=5.000)
    (DrillOrPullZFromTo -0.300 5.000)
G00 Z5.000(=5.000+0.687*[#53-1.000]+0.186*[#52-1.000]+0.127*[#51-1.000])
  (END Subpath 8998.2P[8998.dxf] t=[ [120.000 170.000]=>[20.000 0.000] / [120.000 100.000]=>[20.000 70.000] ])
  (PullAndSweepHorizontallyFromTo [20.000 70.000 5.000] [0.000 70.000] s=5.000)
G00 X0.000 Y70.000
G00 Z5.000
  (Fräslänge:      87 mm   ca.  1 min)
  (Bohrungen:       1 mm   ca.  1 min)
  (Leerfahrten:    49 mm   ca.  1 min)
  (Summe:         137 mm   ca.  1 min)
  (Befehlszahl: 10)
M30
%");
            Compare(tempDir.Combine("8999.37P_Z.txt"), $@"([130.841 109.211]/TH=1.000) #51=
([131.394 129.426]/TH=1.000) #52=
([131.394 169.996]/TH=1.000) #53=");
            Compare(tempDir.Combine("8999.37P_Probing.gcode"), $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.37P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
G00 X30.841 Y9.211
G00 Z3.000
G38.3 Z0 F50.000
G04 P4
G00 Z5.000
G00 X31.394 Y29.426
G00 Z3.000
G38.3 Z0 F50.000
G04 P4
G00 Z5.000
G00 X31.394 Y69.996
G00 Z3.000
G38.3 Z0 F50.000
G04 P4
G00 Z5.000
G00 X0.000 Y0.000
G00 Z5.000
M30
%");
        }
    }

    [TestMethod]
    public void TestMethod37_ZProbesOnSubpathArc_H5_noH() {
        using (var tempDir = new TemporaryDir("8999.37P.dxf",
                new Dictionary<string, string> { { "##S", "T1 H5" }, { "##Z", "" } })) {
            Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s15", "/z50", "/d.", tempDir.Combine("8999.37P.dxf")]));
            Compare(tempDir.Combine("8999.37P_Z.txt"),
$@"([130.841 109.211]/TH=6.000) #51=
([131.394 129.426]/TH=6.000) #52=
([131.394 169.996]/TH=6.000) #53=");
        }
    }

    [TestMethod]
    public void TestMethod37_ZProbesOnSubpathArc_H5_T3() {
        using (var tempDir = new TemporaryDir("8999.37P.dxf",
                new Dictionary<string, string> { { "##S", "T1 H5" }, { "##Z", "T3" } })) {
            Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s15", "/z50", "/d.", tempDir.Combine("8999.37P.dxf")]));
            Compare(tempDir.Combine("8999.37P_Z.txt"),
$@"([130.841 109.211]/TH=6.000) #51=
([131.394 129.426]/TH=8.000) #52=
([131.394 169.996]/TH=6.000) #53=");
        }
    }

    [TestMethod]
    public void TestMethod38_ZProbesOnSubpathArcLongerThanSemicircleWithHeight() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s5", "/z50", "8999.38P.dxf"]));
        Compare("8999.38P_Clean.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.38P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
  (Model 8999.38P[8999.38P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 5.000] [20.000 0.000] s=5.000)
    (DrillOrPullZFromTo 5.000 5.000)
G00 Z5.000(=5.000+0.461*[#51-13.000]+0.345*[#52-13.000]+0.194*[#53-13.000])
G00 X20.000 Y0.000
  (START Subpath 8998.2P[8998.dxf] t=[ [120.000 170.000]=>[20.000 -0.000] / [120.000 100.000]=>[20.000 70.000] ])
  (PullAndSweepHorizontallyFromTo [20.000 0.000 5.000] [20.000 -0.000] s=17.000)
    (DrillOrPullZFromTo 5.000 11.800)
G00 Z11.800(=11.800+0.606*[#51-13.000]+0.273*[#52-13.000]+0.121*[#53-13.000])
  (MillLine s=[20.000 -0.000] e=[0.000 20.000] fr=11.800 to=11.800 | G00 X20.000 Y0.000 | G00 Z11.800)
G01 F150.000 X0.000 Y20.000 Z11.800(=11.800+0.606*[#51-13.000]+0.273*[#52-13.000]+0.121*[#53-13.000])
  (PullAndSweepHorizontallyFromTo [0.000 20.000 11.800] [0.000 20.000] s=17.000)
  (MillLine s=[0.000 20.000] e=[0.000 50.000] fr=11.800 to=11.800 | G00 X0.000 Y20.000 | G00 Z11.800)
G01 F150.000 X0.000 Y50.000 Z11.800(=11.800+0.392*[#51-13.000]+0.391*[#52-13.000]+0.217*[#53-13.000])
  (PullAndSweepHorizontallyFromTo [0.000 50.000 11.800] [0.000 50.000] s=17.000)
  (MillLine s=[0.000 50.000] e=[20.000 70.000] fr=11.800 to=11.800 | G00 X0.000 Y50.000 | G00 Z11.800)
G01 F150.000 X20.000 Y70.000 Z11.800(=11.800+0.368*[#53-13.000]+0.365*[#52-13.000]+0.268*[#51-13.000])
  (PullAndSweepHorizontallyFromTo [20.000 70.000 11.800] [20.000 70.000] s=17.000)
    (DrillOrPullZFromTo 11.800 11.700)
  (MillLine s=[20.000 70.000] e=[17.594 67.594] fr=11.800 to=11.750 | G00 X20.000 Y70.000 | G00 Z11.800)
G01 F150.000 X17.594 Y67.594 Z11.750(=11.750+0.687*[#53-13.000]+0.186*[#52-13.000]+0.127*[#51-13.000])
  (MillLine s=[17.594 67.594] e=[20.000 70.000] fr=11.750 to=11.700 | G00 X17.594 Y67.594 | G00 Z11.750)
G01 F150.000 X20.000 Y70.000 Z11.700(=11.700+0.633*[#53-13.000]+0.219*[#52-13.000]+0.148*[#51-13.000])
  (MillLine s=[20.000 70.000] e=[0.000 50.000] fr=11.700 to=11.700 | G00 X20.000 Y70.000 | G00 Z11.700)
G01 F150.000 X0.000 Y50.000 Z11.700(=11.700+0.687*[#53-13.000]+0.186*[#52-13.000]+0.127*[#51-13.000])
  (PullAndSweepHorizontallyFromTo [0.000 50.000 11.700] [0.000 50.000] s=17.000)
  (MillLine s=[0.000 50.000] e=[0.000 20.000] fr=11.700 to=11.700 | G00 X0.000 Y50.000 | G00 Z11.700)
G01 F150.000 X0.000 Y20.000 Z11.700(=11.700+0.368*[#53-13.000]+0.365*[#52-13.000]+0.268*[#51-13.000])
  (PullAndSweepHorizontallyFromTo [0.000 20.000 11.700] [0.000 20.000] s=17.000)
  (MillLine s=[0.000 20.000] e=[20.000 -0.000] fr=11.700 to=11.700 | G00 X0.000 Y20.000 | G00 Z11.700)
G01 F150.000 X20.000 Y-0.000 Z11.700(=11.700+0.392*[#51-13.000]+0.391*[#52-13.000]+0.217*[#53-13.000])
  (PullAndSweepHorizontallyFromTo [20.000 -0.000 11.700] [20.000 70.000] s=17.000)
    (DrillOrPullZFromTo 11.700 17.000)
G00 Z17.000(=17.000+0.606*[#51-13.000]+0.273*[#52-13.000]+0.121*[#53-13.000])
G00 X20.000 Y70.000
  (END Subpath 8998.2P[8998.dxf] t=[ [120.000 170.000]=>[20.000 -0.000] / [120.000 100.000]=>[20.000 70.000] ])
  (PullAndSweepHorizontallyFromTo [20.000 70.000 17.000] [0.000 70.000] s=5.000)
    (DrillOrPullZFromTo 17.000 5.000)
G00 Z5.000(=5.000+0.687*[#53-13.000]+0.186*[#52-13.000]+0.127*[#51-13.000])
G00 X0.000 Y70.000
G00 Z5.000
  (Fräslänge:     180 mm   ca.  2 min)
  (Bohrungen:       0 mm   ca.  0 min)
  (Leerfahrten:   134 mm   ca.  1 min)
  (Summe:         314 mm   ca.  3 min)
  (Befehlszahl: 16)
M30
%");
        Compare("8999.38P_Z.txt", $@"([130.841 109.211]/TH=13.000) #51=
([131.394 129.426]/TH=13.000) #52=
([131.394 169.996]/TH=13.000) #53=");
        Compare("8999.38P_Probing.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.38P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
G00 X30.841 Y9.211
G00 Z15.000
G38.3 Z0 F50.000
G04 P4
G00 Z5.000
G00 X31.394 Y29.426
G00 Z15.000
G38.3 Z0 F50.000
G04 P4
G00 Z5.000
G00 X31.394 Y69.996
G00 Z15.000
G38.3 Z0 F50.000
G04 P4
G00 Z5.000
G00 X0.000 Y0.000
G00 Z5.000
M30
%");
    }

    [TestMethod]
    public void TestMethod39_ZProbesOnDisabledSubpath() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s5", "/z50", "8999.39P.dxf"]));
        Compare("8999.39P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.39P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 5.000])
G00 Z5.000
G00 X0.000 Y0.000
  (Model 8999.39P[8999.39P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 5.000] [20.000 0.000] s=5.000)
    (DrillOrPullZFromTo 5.000 5.000)
G00 Z5.000
; G00 X20.000 Y0.000
  (PullAndSweepHorizontallyFromTo [20.000 0.000 5.000] [20.000 70.000] s=5.000)
; G00 X20.000 Y70.000
  (PullAndSweepHorizontallyFromTo [20.000 70.000 5.000] [0.000 70.000] s=5.000)
G00 X0.000 Y70.000
G00 Z5.000
  (Fräslänge:       0 mm   ca.  0 min)
  (Bohrungen:       0 mm   ca.  0 min)
  (Leerfahrten:    20 mm   ca.  1 min)
  (Summe:          20 mm   ca.  1 min)
  (Befehlszahl: 3)
M30
%");
    }

    [TestMethod]
    public void TestMethod40_LineZigzags() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s15", "8999.40P.dxf"]));
        Compare("8999.40P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.40P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 15.000])
G00 Z15.000
G00 X0.000 Y0.000
  (Model 8999.40P[8999.40P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 15.000] [0.000 0.000] s=15.000)
    (DrillOrPullZFromTo 15.000 0.800)
G00 Z2.000
  (MillLine s=[0.000 0.000] e=[8.580 0.000] fr=2.000 to=1.400 | G00 X0.000 Y0.000 | G00 Z2.000)
G01 F100.000 X8.580 Y0.000 Z1.400
  (MillLine s=[8.580 0.000] e=[0.000 0.000] fr=1.400 to=0.800 | G00 X8.580 Y0.000 | G00 Z1.400)
G01 F100.000 X0.000 Y0.000 Z0.800
  (MillLine s=[0.000 0.000] e=[30.000 0.000] fr=0.800 to=0.800 | G00 X0.000 Y0.000 | G00 Z0.800)
G01 F100.000 X30.000 Y0.000 Z0.800
  (PullAndSweepHorizontallyFromTo [30.000 0.000 0.800] [0.000 0.000] s=15.000)
    (DrillOrPullZFromTo 0.800 15.000)
G00 Z15.000
G00 X0.000 Y0.000
    (DrillOrPullZFromTo 15.000 -0.300)
G00 Z2.000
  (MillLine s=[0.000 0.000] e=[8.580 0.000] fr=2.000 to=0.850 | G00 X0.000 Y0.000 | G00 Z2.000)
G01 F75.279 X8.580 Y0.000 Z0.850
  (MillLine s=[8.580 0.000] e=[0.000 0.000] fr=0.850 to=-0.300 | G00 X8.580 Y0.000 | G00 Z0.850)
G01 F75.279 X0.000 Y0.000 Z-0.300
  (MillLine s=[0.000 0.000] e=[30.000 0.000] fr=-0.300 to=-0.300 | G00 X0.000 Y0.000 | G00 Z-0.300)
G01 F100.000 X30.000 Y0.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [30.000 0.000 -0.300] [30.000 0.000] s=15.000)
    (DrillOrPullZFromTo -0.300 15.000)
G00 Z15.000
  (PullAndSweepHorizontallyFromTo [30.000 0.000 15.000] [0.000 -11.000] s=15.000)
G00 X0.000 Y-11.000
  (PullAndSweepHorizontallyFromTo [0.000 -11.000 15.000] [0.000 -11.000] s=15.000)
    (DrillOrPullZFromTo 15.000 0.800)
G00 Z2.000
  (MillLine s=[0.000 -11.000] e=[8.580 -11.000] fr=2.000 to=1.400 | G00 X0.000 Y-11.000 | G00 Z2.000)
G01 F100.000 X8.580 Y-11.000 Z1.400
  (MillLine s=[8.580 -11.000] e=[0.000 -11.000] fr=1.400 to=0.800 | G00 X8.580 Y-11.000 | G00 Z1.400)
G01 F100.000 X0.000 Y-11.000 Z0.800
  (MillLine s=[0.000 -11.000] e=[15.000 -11.000] fr=0.800 to=0.800 | G00 X0.000 Y-11.000 | G00 Z0.800)
G01 F100.000 X15.000 Y-11.000 Z0.800
  (PullAndSweepHorizontallyFromTo [15.000 -11.000 0.800] [0.000 -11.000] s=15.000)
    (DrillOrPullZFromTo 0.800 15.000)
G00 Z15.000
G00 X0.000 Y-11.000
    (DrillOrPullZFromTo 15.000 -0.300)
G00 Z2.000
  (MillLine s=[0.000 -11.000] e=[8.580 -11.000] fr=2.000 to=0.850 | G00 X0.000 Y-11.000 | G00 Z2.000)
G01 F75.279 X8.580 Y-11.000 Z0.850
  (MillLine s=[8.580 -11.000] e=[0.000 -11.000] fr=0.850 to=-0.300 | G00 X8.580 Y-11.000 | G00 Z0.850)
G01 F75.279 X0.000 Y-11.000 Z-0.300
  (MillLine s=[0.000 -11.000] e=[15.000 -11.000] fr=-0.300 to=-0.300 | G00 X0.000 Y-11.000 | G00 Z-0.300)
G01 F100.000 X15.000 Y-11.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [15.000 -11.000 -0.300] [15.000 -11.000] s=15.000)
    (DrillOrPullZFromTo -0.300 15.000)
G00 Z15.000
  (PullAndSweepHorizontallyFromTo [15.000 -11.000 15.000] [0.000 -22.000] s=15.000)
G00 X0.000 Y-22.000
  (PullAndSweepHorizontallyFromTo [0.000 -22.000 15.000] [0.000 -22.000] s=15.000)
    (DrillOrPullZFromTo 15.000 0.800)
G00 Z2.000
  (MillLine s=[0.000 -22.000] e=[5.000 -22.000] fr=2.000 to=1.400 | G00 X0.000 Y-22.000 | G00 Z2.000)
G01 F83.931 X5.000 Y-22.000 Z1.400
  (MillLine s=[5.000 -22.000] e=[0.000 -22.000] fr=1.400 to=0.800 | G00 X5.000 Y-22.000 | G00 Z1.400)
G01 F83.931 X0.000 Y-22.000 Z0.800
  (MillLine s=[0.000 -22.000] e=[5.000 -22.000] fr=0.800 to=0.800 | G00 X0.000 Y-22.000 | G00 Z0.800)
G01 F100.000 X5.000 Y-22.000 Z0.800
  (PullAndSweepHorizontallyFromTo [5.000 -22.000 0.800] [0.000 -22.000] s=15.000)
    (DrillOrPullZFromTo 0.800 15.000)
G00 Z15.000
G00 X0.000 Y-22.000
    (DrillOrPullZFromTo 15.000 -0.300)
G00 Z2.000
  (MillLine s=[0.000 -22.000] e=[5.000 -22.000] fr=2.000 to=0.850 | G00 X0.000 Y-22.000 | G00 Z2.000)
G01 F44.613 X5.000 Y-22.000 Z0.850
  (MillLine s=[5.000 -22.000] e=[0.000 -22.000] fr=0.850 to=-0.300 | G00 X5.000 Y-22.000 | G00 Z0.850)
G01 F44.613 X0.000 Y-22.000 Z-0.300
  (MillLine s=[0.000 -22.000] e=[5.000 -22.000] fr=-0.300 to=-0.300 | G00 X0.000 Y-22.000 | G00 Z-0.300)
G01 F100.000 X5.000 Y-22.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [5.000 -22.000 -0.300] [5.000 -22.000] s=15.000)
    (DrillOrPullZFromTo -0.300 15.000)
G00 Z15.000
  (PullAndSweepHorizontallyFromTo [5.000 -22.000 15.000] [0.000 -33.000] s=15.000)
G00 X0.000 Y-33.000
  (PullAndSweepHorizontallyFromTo [0.000 -33.000 15.000] [0.000 -33.000] s=15.000)
    (DrillOrPullZFromTo 15.000 0.800)
G00 Z2.000
  (MillLine s=[0.000 -33.000] e=[2.000 -33.000] fr=2.000 to=1.400 | G00 X0.000 Y-33.000 | G00 Z2.000)
G01 F34.801 X2.000 Y-33.000 Z1.400
  (MillLine s=[2.000 -33.000] e=[0.000 -33.000] fr=1.400 to=0.800 | G00 X2.000 Y-33.000 | G00 Z1.400)
G01 F34.801 X0.000 Y-33.000 Z0.800
  (MillLine s=[0.000 -33.000] e=[2.000 -33.000] fr=0.800 to=0.800 | G00 X0.000 Y-33.000 | G00 Z0.800)
G01 F100.000 X2.000 Y-33.000 Z0.800
  (PullAndSweepHorizontallyFromTo [2.000 -33.000 0.800] [0.000 -33.000] s=15.000)
    (DrillOrPullZFromTo 0.800 15.000)
G00 Z15.000
G00 X0.000 Y-33.000
    (DrillOrPullZFromTo 15.000 -0.300)
G00 Z2.000
  (MillLine s=[0.000 -33.000] e=[2.000 -33.000] fr=2.000 to=0.850 | G00 X0.000 Y-33.000 | G00 Z2.000)
G01 F20.061 X2.000 Y-33.000 Z0.850
  (MillLine s=[2.000 -33.000] e=[0.000 -33.000] fr=0.850 to=-0.300 | G00 X2.000 Y-33.000 | G00 Z0.850)
G01 F20.061 X0.000 Y-33.000 Z-0.300
  (MillLine s=[0.000 -33.000] e=[2.000 -33.000] fr=-0.300 to=-0.300 | G00 X0.000 Y-33.000 | G00 Z-0.300)
G01 F100.000 X2.000 Y-33.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [2.000 -33.000 -0.300] [2.000 -33.000] s=15.000)
    (DrillOrPullZFromTo -0.300 15.000)
G00 Z15.000
  (PullAndSweepHorizontallyFromTo [2.000 -33.000 15.000] [0.000 -44.000] s=15.000)
G00 X0.000 Y-44.000
  (PullAndSweepHorizontallyFromTo [0.000 -44.000 15.000] [0.000 -44.000] s=15.000)
    (DrillOrPullZFromTo 15.000 0.800)
G00 Z2.000
  (MillLine s=[0.000 -44.000] e=[1.000 -44.000] fr=2.000 to=1.400 | G00 X0.000 Y-44.000 | G00 Z2.000)
G01 F19.437 X1.000 Y-44.000 Z1.400
  (MillLine s=[1.000 -44.000] e=[0.000 -44.000] fr=1.400 to=0.800 | G00 X1.000 Y-44.000 | G00 Z1.400)
G01 F19.437 X0.000 Y-44.000 Z0.800
  (MillLine s=[0.000 -44.000] e=[1.000 -44.000] fr=0.800 to=0.800 | G00 X0.000 Y-44.000 | G00 Z0.800)
G01 F100.000 X1.000 Y-44.000 Z0.800
  (PullAndSweepHorizontallyFromTo [1.000 -44.000 0.800] [0.000 -44.000] s=15.000)
    (DrillOrPullZFromTo 0.800 15.000)
G00 Z15.000
G00 X0.000 Y-44.000
    (DrillOrPullZFromTo 15.000 -0.300)
G00 Z2.000
  (MillLine s=[0.000 -44.000] e=[1.000 -44.000] fr=2.000 to=0.850 | G00 X0.000 Y-44.000 | G00 Z2.000)
G01 F13.252 X1.000 Y-44.000 Z0.850
  (MillLine s=[1.000 -44.000] e=[0.000 -44.000] fr=0.850 to=-0.300 | G00 X1.000 Y-44.000 | G00 Z0.850)
G01 F13.252 X0.000 Y-44.000 Z-0.300
  (MillLine s=[0.000 -44.000] e=[1.000 -44.000] fr=-0.300 to=-0.300 | G00 X0.000 Y-44.000 | G00 Z-0.300)
G01 F100.000 X1.000 Y-44.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [1.000 -44.000 -0.300] [1.000 -44.000] s=15.000)
    (DrillOrPullZFromTo -0.300 15.000)
G00 Z15.000
  (PullAndSweepHorizontallyFromTo [1.000 -44.000 15.000] [0.000 -55.000] s=15.000)
G00 X0.000 Y-55.000
  (PullAndSweepHorizontallyFromTo [0.000 -55.000 15.000] [0.000 -55.000] s=15.000)
    (DrillOrPullZFromTo 15.000 0.800)
G00 Z2.000
  (MillLine s=[0.000 -55.000] e=[0.100 -55.000] fr=2.000 to=1.400 | G00 X0.000 Y-55.000 | G00 Z2.000)
G01 F10.138 X0.100 Y-55.000 Z1.400
  (MillLine s=[0.100 -55.000] e=[0.000 -55.000] fr=1.400 to=0.800 | G00 X0.100 Y-55.000 | G00 Z1.400)
G01 F10.138 X0.000 Y-55.000 Z0.800
  (MillLine s=[0.000 -55.000] e=[0.100 -55.000] fr=0.800 to=0.800 | G00 X0.000 Y-55.000 | G00 Z0.800)
G01 F100.000 X0.100 Y-55.000 Z0.800
  (PullAndSweepHorizontallyFromTo [0.100 -55.000 0.800] [0.000 -55.000] s=15.000)
    (DrillOrPullZFromTo 0.800 15.000)
G00 Z15.000
G00 X0.000 Y-55.000
    (DrillOrPullZFromTo 15.000 -0.300)
G00 Z2.000
  (MillLine s=[0.000 -55.000] e=[0.100 -55.000] fr=2.000 to=0.850 | G00 X0.000 Y-55.000 | G00 Z2.000)
G01 F10.038 X0.100 Y-55.000 Z0.850
  (MillLine s=[0.100 -55.000] e=[0.000 -55.000] fr=0.850 to=-0.300 | G00 X0.100 Y-55.000 | G00 Z0.850)
G01 F10.038 X0.000 Y-55.000 Z-0.300
  (MillLine s=[0.000 -55.000] e=[0.100 -55.000] fr=-0.300 to=-0.300 | G00 X0.000 Y-55.000 | G00 Z-0.300)
G01 F100.000 X0.100 Y-55.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [0.100 -55.000 -0.300] [0.100 -55.000] s=15.000)
    (DrillOrPullZFromTo -0.300 15.000)
G00 Z15.000
  (PullAndSweepHorizontallyFromTo [0.100 -55.000 15.000] [10.000 -55.000] s=15.000)
G00 X10.000 Y-55.000
G00 Z15.000
  (Fräslänge:     207 mm   ca.  4 min)
  (Bohrungen:       0 mm   ca.  0 min)
  (Leerfahrten:   481 mm   ca.  2 min)
  (Summe:         688 mm   ca.  6 min)
  (Befehlszahl: 73)
M30
%");
    }


    [TestMethod]
    public void TestMethod41_ArcZigzags() {
        Assert.AreEqual(0, Program.Main(["/f150", "/v500", "/s15", "8999.41P.dxf"]));
        Compare("8999.41P_Milling.gcode", $@"%
(PathDxf2GCode - HMMüller 2024-2026 V.{Program.VERSION})
(8999.41P.dxf)
F150
G17 G21 G40 G49 G54 G80 G90 G94
T1
(SweepSafelyTo [0.000 0.000 15.000])
G00 Z15.000
G00 X0.000 Y0.000
  (Model 8999.41P[8999.41P.dxf])
  (PullAndSweepHorizontallyFromTo [0.000 0.000 15.000] [-0.000 -0.000] s=15.000)
    (DrillOrPullZFromTo 15.000 0.800)
G00 Z2.000
  (MillArc l=[13.229 -15.000] r=20.000 a0=131.410 a1=106.829 fr=2.000 to=1.400 p0=[-0.000 -0.000] p1=[7.439 4.144] | G00 X0.000 Y0.000 | G00 Z2.000)
G02 F100.000 I13.229 J-15.000 X7.439 Y4.144 Z1.400
  (MillArc l=[13.229 -15.000] r=20.000 a0=106.829 a1=131.410 fr=1.400 to=0.800 p0=[7.439 4.144] p1=[-0.000 -0.000] | G00 X7.439 Y4.144 | G00 Z1.400)
G03 F100.000 I5.790 J-19.144 X-0.000 Y-0.000 Z0.800
  (MillArc l=[13.229 -15.000] r=20.000 a0=131.410 a1=48.590 fr=0.800 to=0.800 p0=[-0.000 -0.000] p1=[26.458 -0.000] | G00 X0.000 Y0.000 | G00 Z0.800)
G02 F100.000 I13.229 J-15.000 X26.458 Y-0.000 Z0.800
  (PullAndSweepHorizontallyFromTo [26.458 -0.000 0.800] [26.458 0.000] s=15.000)
  (MillArc l=[35.118 -5.000] r=10.000 a0=150.000 a1=90.000 fr=0.800 to=0.800 p0=[26.458 0.000] p1=[35.118 5.000] | G00 X26.458 Y-0.000 | G00 Z0.800)
G02 F100.000 I8.660 J-5.000 X35.118 Y5.000 Z0.800
  (PullAndSweepHorizontallyFromTo [35.118 5.000 0.800] [-0.000 -0.000] s=15.000)
    (DrillOrPullZFromTo 0.800 15.000)
G00 Z15.000
G00 X-0.000 Y-0.000
    (DrillOrPullZFromTo 15.000 -0.300)
G00 Z2.000
  (MillArc l=[13.229 -15.000] r=20.000 a0=131.410 a1=106.829 fr=2.000 to=0.850 p0=[-0.000 -0.000] p1=[7.439 4.144] | G00 X-0.000 Y-0.000 | G00 Z2.000)
G02 F75.279 I13.229 J-15.000 X7.439 Y4.144 Z0.850
  (MillArc l=[13.229 -15.000] r=20.000 a0=106.829 a1=131.410 fr=0.850 to=-0.300 p0=[7.439 4.144] p1=[-0.000 -0.000] | G00 X7.439 Y4.144 | G00 Z0.850)
G03 F75.279 I5.790 J-19.144 X-0.000 Y-0.000 Z-0.300
  (MillArc l=[13.229 -15.000] r=20.000 a0=131.410 a1=48.590 fr=-0.300 to=-0.300 p0=[-0.000 -0.000] p1=[26.458 -0.000] | G00 X-0.000 Y-0.000 | G00 Z-0.300)
G02 F100.000 I13.229 J-15.000 X26.458 Y-0.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [26.458 -0.000 -0.300] [26.458 0.000] s=15.000)
  (MillArc l=[35.118 -5.000] r=10.000 a0=150.000 a1=90.000 fr=-0.300 to=-0.300 p0=[26.458 0.000] p1=[35.118 5.000] | G00 X26.458 Y-0.000 | G00 Z-0.300)
G02 F100.000 I8.660 J-5.000 X35.118 Y5.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [35.118 5.000 -0.300] [35.118 5.000] s=15.000)
    (DrillOrPullZFromTo -0.300 15.000)
G00 Z15.000
  (PullAndSweepHorizontallyFromTo [35.118 5.000 15.000] [0.000 -22.000] s=15.000)
G00 X0.000 Y-22.000
  (PullAndSweepHorizontallyFromTo [0.000 -22.000 15.000] [-0.000 -22.000] s=15.000)
    (DrillOrPullZFromTo 15.000 0.800)
G00 Z2.000
  (MillArc l=[13.229 -37.000] r=20.000 a0=131.410 a1=119.179 fr=2.000 to=1.400 p0=[-0.000 -22.000] p1=[3.478 -19.538] | G00 X0.000 Y-22.000 | G00 Z2.000)
G02 F71.853 I13.229 J-15.000 X3.478 Y-19.538 Z1.400
  (MillArc l=[13.229 -37.000] r=20.000 a0=119.179 a1=131.410 fr=1.400 to=0.800 p0=[3.478 -19.538] p1=[-0.000 -22.000] | G00 X3.478 Y-19.538 | G00 Z1.400)
G03 F71.853 I9.751 J-17.462 X-0.000 Y-22.000 Z0.800
  (MillArc l=[13.229 -37.000] r=20.000 a0=131.410 a1=48.590 fr=0.800 to=0.800 p0=[-0.000 -22.000] p1=[26.458 -22.000] | G00 X0.000 Y-22.000 | G00 Z0.800)
G02 F100.000 I13.229 J-15.000 X26.458 Y-22.000 Z0.800
  (PullAndSweepHorizontallyFromTo [26.458 -22.000 0.800] [26.458 -22.000] s=15.000)
  (MillArc l=[35.118 -27.000] r=10.000 a0=150.000 a1=90.000 fr=0.800 to=0.800 p0=[26.458 -22.000] p1=[35.118 -17.000] | G00 X26.458 Y-22.000 | G00 Z0.800)
G02 F100.000 I8.660 J-5.000 X35.118 Y-17.000 Z0.800
  (PullAndSweepHorizontallyFromTo [35.118 -17.000 0.800] [-0.000 -22.000] s=15.000)
    (DrillOrPullZFromTo 0.800 15.000)
G00 Z15.000
G00 X-0.000 Y-22.000
    (DrillOrPullZFromTo 15.000 -0.300)
G00 Z2.000
  (MillArc l=[13.229 -37.000] r=20.000 a0=131.410 a1=119.179 fr=2.000 to=0.850 p0=[-0.000 -22.000] p1=[3.478 -19.538] | G00 X-0.000 Y-22.000 | G00 Z2.000)
G02 F38.447 I13.229 J-15.000 X3.478 Y-19.538 Z0.850
  (MillArc l=[13.229 -37.000] r=20.000 a0=119.179 a1=131.410 fr=0.850 to=-0.300 p0=[3.478 -19.538] p1=[-0.000 -22.000] | G00 X3.478 Y-19.538 | G00 Z0.850)
G03 F38.447 I9.751 J-17.462 X-0.000 Y-22.000 Z-0.300
  (MillArc l=[13.229 -37.000] r=20.000 a0=131.410 a1=48.590 fr=-0.300 to=-0.300 p0=[-0.000 -22.000] p1=[26.458 -22.000] | G00 X-0.000 Y-22.000 | G00 Z-0.300)
G02 F100.000 I13.229 J-15.000 X26.458 Y-22.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [26.458 -22.000 -0.300] [26.458 -22.000] s=15.000)
  (MillArc l=[35.118 -27.000] r=10.000 a0=150.000 a1=90.000 fr=-0.300 to=-0.300 p0=[26.458 -22.000] p1=[35.118 -17.000] | G00 X26.458 Y-22.000 | G00 Z-0.300)
G02 F100.000 I8.660 J-5.000 X35.118 Y-17.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [35.118 -17.000 -0.300] [35.118 -17.000] s=15.000)
    (DrillOrPullZFromTo -0.300 15.000)
G00 Z15.000
  (PullAndSweepHorizontallyFromTo [35.118 -17.000 15.000] [0.000 -33.000] s=15.000)
G00 X0.000 Y-33.000
  (PullAndSweepHorizontallyFromTo [0.000 -33.000 15.000] [-0.000 -33.000] s=15.000)
    (DrillOrPullZFromTo 15.000 0.800)
G00 Z2.000
  (MillArc l=[13.229 -48.000] r=20.000 a0=131.410 a1=125.415 fr=2.000 to=1.400 p0=[-0.000 -33.000] p1=[1.639 -31.701] | G00 X0.000 Y-33.000 | G00 Z2.000)
G02 F36.280 I13.229 J-15.000 X1.639 Y-31.701 Z1.400
  (MillArc l=[13.229 -48.000] r=20.000 a0=125.415 a1=131.410 fr=1.400 to=0.800 p0=[1.639 -31.701] p1=[-0.000 -33.000] | G00 X1.639 Y-31.701 | G00 Z1.400)
G03 F36.280 I11.590 J-16.299 X-0.000 Y-33.000 Z0.800
  (MillArc l=[13.229 -48.000] r=20.000 a0=131.410 a1=48.590 fr=0.800 to=0.800 p0=[-0.000 -33.000] p1=[26.458 -33.000] | G00 X0.000 Y-33.000 | G00 Z0.800)
G02 F100.000 I13.229 J-15.000 X26.458 Y-33.000 Z0.800
  (PullAndSweepHorizontallyFromTo [26.458 -33.000 0.800] [26.458 -33.000] s=15.000)
  (MillArc l=[35.118 -38.000] r=10.000 a0=150.000 a1=90.000 fr=0.800 to=0.800 p0=[26.458 -33.000] p1=[35.118 -28.000] | G00 X26.458 Y-33.000 | G00 Z0.800)
G02 F100.000 I8.660 J-5.000 X35.118 Y-28.000 Z0.800
  (PullAndSweepHorizontallyFromTo [35.118 -28.000 0.800] [-0.000 -33.000] s=15.000)
    (DrillOrPullZFromTo 0.800 15.000)
G00 Z15.000
G00 X-0.000 Y-33.000
    (DrillOrPullZFromTo 15.000 -0.300)
G00 Z2.000
  (MillArc l=[13.229 -48.000] r=20.000 a0=131.410 a1=125.415 fr=2.000 to=0.850 p0=[-0.000 -33.000] p1=[1.639 -31.701] | G00 X-0.000 Y-33.000 | G00 Z2.000)
G02 F20.762 I13.229 J-15.000 X1.639 Y-31.701 Z0.850
  (MillArc l=[13.229 -48.000] r=20.000 a0=125.415 a1=131.410 fr=0.850 to=-0.300 p0=[1.639 -31.701] p1=[-0.000 -33.000] | G00 X1.639 Y-31.701 | G00 Z0.850)
G03 F20.762 I11.590 J-16.299 X-0.000 Y-33.000 Z-0.300
  (MillArc l=[13.229 -48.000] r=20.000 a0=131.410 a1=48.590 fr=-0.300 to=-0.300 p0=[-0.000 -33.000] p1=[26.458 -33.000] | G00 X-0.000 Y-33.000 | G00 Z-0.300)
G02 F100.000 I13.229 J-15.000 X26.458 Y-33.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [26.458 -33.000 -0.300] [26.458 -33.000] s=15.000)
  (MillArc l=[35.118 -38.000] r=10.000 a0=150.000 a1=90.000 fr=-0.300 to=-0.300 p0=[26.458 -33.000] p1=[35.118 -28.000] | G00 X26.458 Y-33.000 | G00 Z-0.300)
G02 F100.000 I8.660 J-5.000 X35.118 Y-28.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [35.118 -28.000 -0.300] [35.118 -28.000] s=15.000)
    (DrillOrPullZFromTo -0.300 15.000)
G00 Z15.000
  (PullAndSweepHorizontallyFromTo [35.118 -28.000 15.000] [0.000 -44.000] s=15.000)
G00 X0.000 Y-44.000
  (PullAndSweepHorizontallyFromTo [0.000 -44.000 15.000] [-0.000 -44.000] s=15.000)
    (DrillOrPullZFromTo 15.000 0.800)
G00 Z2.000
  (MillArc l=[13.229 -59.000] r=20.000 a0=131.410 a1=128.659 fr=2.000 to=1.400 p0=[-0.000 -44.000] p1=[0.735 -43.382] | G00 X0.000 Y-44.000 | G00 Z2.000)
G02 F18.871 I13.229 J-15.000 X0.735 Y-43.382 Z1.400
  (MillArc l=[13.229 -59.000] r=20.000 a0=128.659 a1=131.410 fr=1.400 to=0.800 p0=[0.735 -43.382] p1=[-0.000 -44.000] | G00 X0.735 Y-43.382 | G00 Z1.400)
G03 F18.871 I12.494 J-15.618 X-0.000 Y-44.000 Z0.800
  (MillArc l=[13.229 -59.000] r=20.000 a0=131.410 a1=48.590 fr=0.800 to=0.800 p0=[-0.000 -44.000] p1=[26.458 -44.000] | G00 X0.000 Y-44.000 | G00 Z0.800)
G02 F100.000 I13.229 J-15.000 X26.458 Y-44.000 Z0.800
  (PullAndSweepHorizontallyFromTo [26.458 -44.000 0.800] [26.458 -44.000] s=15.000)
  (MillArc l=[35.118 -49.000] r=10.000 a0=150.000 a1=90.000 fr=0.800 to=0.800 p0=[26.458 -44.000] p1=[35.118 -39.000] | G00 X26.458 Y-44.000 | G00 Z0.800)
G02 F100.000 I8.660 J-5.000 X35.118 Y-39.000 Z0.800
  (PullAndSweepHorizontallyFromTo [35.118 -39.000 0.800] [-0.000 -44.000] s=15.000)
    (DrillOrPullZFromTo 0.800 15.000)
G00 Z15.000
G00 X-0.000 Y-44.000
    (DrillOrPullZFromTo 15.000 -0.300)
G00 Z2.000
  (MillArc l=[13.229 -59.000] r=20.000 a0=131.410 a1=128.659 fr=2.000 to=0.850 p0=[-0.000 -44.000] p1=[0.735 -43.382] | G00 X-0.000 Y-44.000 | G00 Z2.000)
G02 F13.027 I13.229 J-15.000 X0.735 Y-43.382 Z0.850
  (MillArc l=[13.229 -59.000] r=20.000 a0=128.659 a1=131.410 fr=0.850 to=-0.300 p0=[0.735 -43.382] p1=[-0.000 -44.000] | G00 X0.735 Y-43.382 | G00 Z0.850)
G03 F13.027 I12.494 J-15.618 X-0.000 Y-44.000 Z-0.300
  (MillArc l=[13.229 -59.000] r=20.000 a0=131.410 a1=48.590 fr=-0.300 to=-0.300 p0=[-0.000 -44.000] p1=[26.458 -44.000] | G00 X-0.000 Y-44.000 | G00 Z-0.300)
G02 F100.000 I13.229 J-15.000 X26.458 Y-44.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [26.458 -44.000 -0.300] [26.458 -44.000] s=15.000)
  (MillArc l=[35.118 -49.000] r=10.000 a0=150.000 a1=90.000 fr=-0.300 to=-0.300 p0=[26.458 -44.000] p1=[35.118 -39.000] | G00 X26.458 Y-44.000 | G00 Z-0.300)
G02 F100.000 I8.660 J-5.000 X35.118 Y-39.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [35.118 -39.000 -0.300] [35.118 -39.000] s=15.000)
    (DrillOrPullZFromTo -0.300 15.000)
G00 Z15.000
  (PullAndSweepHorizontallyFromTo [35.118 -39.000 15.000] [0.000 -55.000] s=15.000)
G00 X0.000 Y-55.000
  (PullAndSweepHorizontallyFromTo [0.000 -55.000 15.000] [-0.000 -55.000] s=15.000)
    (DrillOrPullZFromTo 15.000 0.800)
G00 Z2.000
  (MillArc l=[13.229 -70.000] r=20.000 a0=131.410 a1=130.571 fr=2.000 to=1.400 p0=[-0.000 -55.000] p1=[0.221 -54.808] | G00 X0.000 Y-55.000 | G00 Z2.000)
G02 F11.126 I13.229 J-15.000 X0.221 Y-54.808 Z1.400
  (MillArc l=[13.229 -70.000] r=20.000 a0=130.571 a1=131.410 fr=1.400 to=0.800 p0=[0.221 -54.808] p1=[-0.000 -55.000] | G00 X0.221 Y-54.808 | G00 Z1.400)
G03 F11.126 I13.008 J-15.192 X-0.000 Y-55.000 Z0.800
  (MillArc l=[13.229 -70.000] r=20.000 a0=131.410 a1=48.590 fr=0.800 to=0.800 p0=[-0.000 -55.000] p1=[26.458 -55.000] | G00 X0.000 Y-55.000 | G00 Z0.800)
G02 F100.000 I13.229 J-15.000 X26.458 Y-55.000 Z0.800
  (PullAndSweepHorizontallyFromTo [26.458 -55.000 0.800] [26.458 -55.000] s=15.000)
  (MillArc l=[35.118 -60.000] r=10.000 a0=150.000 a1=90.000 fr=0.800 to=0.800 p0=[26.458 -55.000] p1=[35.118 -50.000] | G00 X26.458 Y-55.000 | G00 Z0.800)
G02 F100.000 I8.660 J-5.000 X35.118 Y-50.000 Z0.800
  (PullAndSweepHorizontallyFromTo [35.118 -50.000 0.800] [-0.000 -55.000] s=15.000)
    (DrillOrPullZFromTo 0.800 15.000)
G00 Z15.000
G00 X-0.000 Y-55.000
    (DrillOrPullZFromTo 15.000 -0.300)
G00 Z2.000
  (MillArc l=[13.229 -70.000] r=20.000 a0=131.410 a1=130.571 fr=2.000 to=0.850 p0=[-0.000 -55.000] p1=[0.221 -54.808] | G00 X-0.000 Y-55.000 | G00 Z2.000)
G02 F10.319 I13.229 J-15.000 X0.221 Y-54.808 Z0.850
  (MillArc l=[13.229 -70.000] r=20.000 a0=130.571 a1=131.410 fr=0.850 to=-0.300 p0=[0.221 -54.808] p1=[-0.000 -55.000] | G00 X0.221 Y-54.808 | G00 Z0.850)
G03 F10.319 I13.008 J-15.192 X-0.000 Y-55.000 Z-0.300
  (MillArc l=[13.229 -70.000] r=20.000 a0=131.410 a1=48.590 fr=-0.300 to=-0.300 p0=[-0.000 -55.000] p1=[26.458 -55.000] | G00 X-0.000 Y-55.000 | G00 Z-0.300)
G02 F100.000 I13.229 J-15.000 X26.458 Y-55.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [26.458 -55.000 -0.300] [26.458 -55.000] s=15.000)
  (MillArc l=[35.118 -60.000] r=10.000 a0=150.000 a1=90.000 fr=-0.300 to=-0.300 p0=[26.458 -55.000] p1=[35.118 -50.000] | G00 X26.458 Y-55.000 | G00 Z-0.300)
G02 F100.000 I8.660 J-5.000 X35.118 Y-50.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [35.118 -50.000 -0.300] [35.118 -50.000] s=15.000)
    (DrillOrPullZFromTo -0.300 15.000)
G00 Z15.000
  (PullAndSweepHorizontallyFromTo [35.118 -50.000 15.000] [0.000 -66.000] s=15.000)
G00 X0.000 Y-66.000
  (PullAndSweepHorizontallyFromTo [0.000 -66.000 15.000] [-0.000 -66.000] s=15.000)
    (DrillOrPullZFromTo 15.000 0.800)
G00 Z2.000
G01 F10.000 Z0.800
  (MillArc l=[13.229 -81.000] r=20.000 a0=131.410 a1=48.590 fr=0.800 to=0.800 p0=[-0.000 -66.000] p1=[26.458 -66.000] | G00 X0.000 Y-66.000 | G00 Z0.800)
G02 F100.000 I13.229 J-15.000 X26.458 Y-66.000 Z0.800
  (PullAndSweepHorizontallyFromTo [26.458 -66.000 0.800] [26.458 -66.000] s=15.000)
  (MillArc l=[35.118 -71.000] r=10.000 a0=150.000 a1=90.000 fr=0.800 to=0.800 p0=[26.458 -66.000] p1=[35.118 -61.000] | G00 X26.458 Y-66.000 | G00 Z0.800)
G02 F100.000 I8.660 J-5.000 X35.118 Y-61.000 Z0.800
  (PullAndSweepHorizontallyFromTo [35.118 -61.000 0.800] [-0.000 -66.000] s=15.000)
    (DrillOrPullZFromTo 0.800 15.000)
G00 Z15.000
G00 X-0.000 Y-66.000
    (DrillOrPullZFromTo 15.000 -0.300)
G00 Z2.000
G01 F10.000 Z-0.300
  (MillArc l=[13.229 -81.000] r=20.000 a0=131.410 a1=48.590 fr=-0.300 to=-0.300 p0=[-0.000 -66.000] p1=[26.458 -66.000] | G00 X-0.000 Y-66.000 | G00 Z-0.300)
G02 F100.000 I13.229 J-15.000 X26.458 Y-66.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [26.458 -66.000 -0.300] [26.458 -66.000] s=15.000)
  (MillArc l=[35.118 -71.000] r=10.000 a0=150.000 a1=90.000 fr=-0.300 to=-0.300 p0=[26.458 -66.000] p1=[35.118 -61.000] | G00 X26.458 Y-66.000 | G00 Z-0.300)
G02 F100.000 I8.660 J-5.000 X35.118 Y-61.000 Z-0.300
  (PullAndSweepHorizontallyFromTo [35.118 -61.000 -0.300] [35.118 -61.000] s=15.000)
    (DrillOrPullZFromTo -0.300 15.000)
G00 Z15.000
G00 Z15.000
  (Fräslänge:     537 mm   ca.  9 min)
  (Bohrungen:       4 mm   ca.  1 min)
  (Leerfahrten:   744 mm   ca.  3 min)
  (Summe:        1285 mm   ca. 12 min)
  (Befehlszahl: 82)
M30
%");
    }
}
