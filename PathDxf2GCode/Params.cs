namespace de.hmmueller.PathDxf2GCode;

using System.Globalization;
using System.Text.RegularExpressions;
using netDxf;
using netDxf.Entities;

public class ParamsText {
    private readonly Dictionary<char, string> _rawStrings;
    public readonly IReadOnlyDictionary<char, string> VariableStrings;
    public string Text { get; }
    public string Context { get; }
    public string? LayerName { get; }
    public Vector2 Position { get; }
    public Vector2 TextCenter { get; }
    public double TextRadius { get; }
    private readonly HashSet<string> _uniqueErrors = new();

    public static readonly ParamsText EMPTY = new("", "", null, Vector2.Zero, Vector2.Zero, 0);

    public ParamsText(string text, EntityObject source, Vector2 position, string dxfFileName, Vector2 textCenter, double textRadius)
        : this(text, MessageHandlerForEntities.Context(source, position, dxfFileName), source?.Layer.Name, position, textCenter, textRadius) {
    }

    private ParamsText(string text, string context, string? layerName, Vector2 position, Vector2 textCenter, double textRadius)
        : this(text, context, layerName, position, Regex.Replace(text, @"~([\r\n]\s*)+", "")
            .Split(['\n', ' '])
            .Select(s => s.Trim())
            .Where(s => !string.IsNullOrEmpty(s))
            .Select(s => (Key: s[0], Value: s[1..]))
            .ToList(), textCenter, textRadius) {
    }

    private ParamsText(string text, string context, string? layerName, Vector2 position, List<(char Key, string Value)> rawStrings, Vector2 textCenter, double textRadius) {
        Text = text;
        Context = context;
        LayerName = layerName;
        Position = position;
        IEnumerable<(char Key, string Value)> nonVariableEntries = rawStrings.Where(kv => kv.Key != ':');
        string duplicates = new string(nonVariableEntries.GroupBy(kv => kv.Key)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToArray());
        if (duplicates != "") {
            throw new ArgumentException(string.Format(Messages.Params_DuplicateParametersFound_Text_Duplicates, text, duplicates));
        } else {
            _rawStrings = nonVariableEntries.ToDictionary(kv => kv.Key, kv => kv.Value);
            if (_rawStrings.TryGetValue('N', out string? n) && n.Contains("=")) {
                throw new ArgumentException(string.Format(Messages.Params_NCannotUseVariable_Text, n));
            }
            if (_rawStrings.TryGetValue('O', out string? o) && o.Contains("=")) {
                throw new ArgumentException(string.Format(Messages.Params_OCannotUseVariable_Text, o));
            }
            if (_rawStrings.TryGetValue('@', out string? a) && a.Contains("=")) {
                throw new ArgumentException(string.Format(Messages.Params_AtCannotUseVariable_Text, a));
            }
        }
        VariableStrings = rawStrings.Where(kv => kv.Key == ':' && kv.Value.Length > 0)
                                             .ToDictionary(kv => kv.Value[0], kv => kv.Value[1..]);
        TextCenter = textCenter;
        TextRadius = textRadius;
    }

    public static bool IsNullOrEmpty(ParamsText? p) => p == null || !p.Keys.Any();

    public ParamsText LimitedTo(string keys) {
        if (keys.Contains('=')) {
            throw new ArgumentException(nameof(keys), "keys must not contain =, no support for limiting of Variables");
        }
        return new ParamsText(Text, Context, LayerName, Position,
            _rawStrings.Where(kvp => keys.Contains(kvp.Key)).Select(kvp => (kvp.Key, kvp.Value)).ToList(),
            TextCenter, TextRadius);
    }

    public IEnumerable<char> Keys
        => _rawStrings.Select(kv => kv.Key);

    public void AddError(MessageHandlerForEntities mh, string errorContext, string message) {
        if (_uniqueErrors.Add(message)) { // Each error should be output only once
            mh.AddError(errorContext, message);
        }
    }

    public void InterpolateVariablesAndCreateValues(ActualVariables variables,
        out Dictionary<char, string> stringValues, out Dictionary<char, double> doubleValues) {
        stringValues = _rawStrings.ToDictionary(kv => kv.Key, kv => variables.Interpolate(kv.Value));
        doubleValues = stringValues
            .Select(kvp => new {
                kvp.Key,
                Value = double.TryParse(kvp.Value.Replace(',', '.').Trim(),
                                        CultureInfo.InvariantCulture, out double d) ? d : (double?)null
            })
            .Where(kvp => kvp.Value != null)
            .ToDictionary(kvp => kvp.Key, kvp => (double)kvp.Value!);
    }

    internal int? GetN()
        => _rawStrings.TryGetValue('N', out string? n)
            && int.TryParse(n, CultureInfo.InvariantCulture, out int result) ? result : null;

    internal double? GetO()
        => _rawStrings.TryGetValue('O', out string? o)
            && double.TryParse(o.Replace(',', '.'), CultureInfo.InvariantCulture, out double result) ? result : null;

    internal ParamsText Referenced(Dictionary<string, ParamsText> modelName2RawText,
                                   string pathNamePattern, MessageHandlerForEntities mh) {
        if (_rawStrings.TryGetValue('@', out string? modelName)) {
            if (_rawStrings.Count > 1) {
                mh.AddError(Context, Messages.Params_AtCannotContainOtherParameters_Text, Text);
                return this;
            } else if (!Regex.IsMatch(modelName, pathNamePattern)) {
                mh.AddError(Context, Messages.Params_AtPathDoesNotMatchPathNamePattern_Text_Pattern, Text, pathNamePattern);
                return this;
            } else if (!modelName2RawText.TryGetValue(modelName, out ParamsText? referencedPathText)) {
                mh.AddError(Context, Messages.Params_PathNotFoundInThisDXF_Name, modelName);
                return this;
            } else if (referencedPathText._rawStrings.TryGetValue('@', out string? innerAt)) {
                mh.AddError(Context, Messages.Params_AtNotAllowedInReferencedPathText_Text, innerAt);
                return this;
            } else {
                return referencedPathText;
            }
        } else {
            return this;
        }
    }
}

public interface IEmitParams {
    double B_mm { get; }
    double? RawF_mmpmin { get; }
    double? RawG_mmpmin { get; }
    double? RawI_mm { get; }
    double? RawJ_deg { get; }
    double? RawS_mm { get; }
    double? RawY_mm { get; }
    double? RawZ_mmpmin { get; }
    double K_mm { get; }
}

public interface IParams : IEmitParams {
    double F_mmpmin { get; }
    double G_mmpmin { get; }
    double I_mm { get; }
    double J_deg { get; }
    double S_mm { get; }
    double? Y_mm { get; }
    double Z_mmpmin { get; }

    double? RawD_mm { get; }
    double? RawP_mm { get; }
    double? RawU_mm { get; }

    double T_mm { get; }
    double O_mm { get; }
    string M { get; }
    double? W_mm { get; }

    double D_mm { get; }
    double P_mm { get; }
    double U_mm { get; }
    double A_mm { get; }
}

public abstract class AbstractParams : IParams {
    public readonly ParamsText Text;
    private readonly string _errorContext;
    private readonly Action<string, string> _onError;
    private readonly HashSet<string> _uniqueErrors = new();

    private readonly Dictionary<char, string> _stringValues;
    private readonly Dictionary<char, double> _doubleValues;

    public virtual string? GetString(char key)
        => _stringValues.TryGetValue(key, out string? s) ? s : null;

    public virtual double? GetDouble(char key)
        => _doubleValues.TryGetValue(key, out double d) ? d : null;

    public virtual double GetDouble(char key, Func<string, double> errorAndNull)
        => _doubleValues.TryGetValue(key, out double d) ? d : errorAndNull($"{key}-Wert fehlt");

    protected void OnError(string msg) {
        Error(msg);
    }

    protected double OnErrorNaN(string msg) {
        Error(msg);
        return double.NaN;
    }

    protected AbstractParams(ParamsText text, ActualVariables superpathVariables, string errorContext, Action<string, string> onError) {
        text.InterpolateVariablesAndCreateValues(superpathVariables, out _stringValues, out _doubleValues);
        Text = text;
        _errorContext = errorContext;
        _onError = onError;
    }

    protected void Error(string msg, params object[] pars) {
        string m = string.Format(msg, pars);
        if (_uniqueErrors.Add(m)) {
            _onError(_errorContext, m);
        }
    }

    protected void CheckKeys(ParamsText text, string expectedKeys) {
        foreach (char c in text.Keys.Except(expectedKeys)) {
            Error(Messages.Params_UnsupportedKey_Name_Context, c, text.Context);
        }
    }

    // TODO: Must be called somehow after each change of PathParams._emitparams far above; only idea I have: Lazy check when first propery is accessed.
    protected virtual void CheckValues() {
        if (O_mm.Le(0)) {
            Error(Messages.Params_OMustBeGtThan0_O, O_mm);
        }
        if (T_mm.Le(0)) {
            Error(Messages.Params_TMustBeGtThan0_T, T_mm);
        }
        if (B_mm.Ge(T_mm)) {
            Error(Messages.Params_BMustBeLessThanT_B_T, B_mm, T_mm);
        }
        if (RawD_mm.HasValue && RawD_mm.Value.Ge(T_mm)) {
            Error(Messages.Params_DMustBeLessThanT_D_T, RawD_mm, T_mm);
        }
        if (A_mm.Le(0)) {
            Error(Messages.Params_AMustBeGtThan0_A, A_mm);
        }
        if (W_mm.HasValue && W_mm.Value.Le(0)) {
            Error(Messages.Params_WMustBeGtThan0_W, W_mm);
        }
    }

    protected string GetString(ParamsText text, char key, Action<string> onError) {
        string MissingOnError(string s) {
            onError(s);
            return "***Missing***";
        }
        return GetString(key) ?? MissingOnError(string.Format(Messages.Params_MissingKey_Keys, key));
    }

    public abstract double? RawF_mmpmin { get; }
    public abstract double? RawG_mmpmin { get; }
    public abstract double? RawI_mm { get; }
    public abstract double K_mm { get; }
    public abstract double? RawJ_deg { get; }
    public abstract double? RawS_mm { get; }
    public abstract double? RawY_mm { get; }
    public abstract double? RawZ_mmpmin { get; }

    public virtual double F_mmpmin => RawF_mmpmin
        ?? throw new EmitGCodeException(_errorContext, Messages.Params_MissingKey_Keys, "F");
    public virtual double G_mmpmin => RawG_mmpmin ?? RawF_mmpmin / 4
        ?? throw new EmitGCodeException(_errorContext, Messages.Params_MissingKey_Keys, "F, G");
    public virtual double I_mm => RawI_mm
        ?? throw new EmitGCodeException(_errorContext, Messages.Params_MissingKey_Keys, "I");
    public virtual double J_deg => RawJ_deg ?? 10;
    public virtual double S_mm => RawS_mm ?? T_mm + RawY_mm
        ?? throw new EmitGCodeException(_errorContext, Messages.Params_MissingKey_Keys, "S, Y");
    public virtual double? Y_mm => RawY_mm;
    public virtual double Z_mmpmin => RawZ_mmpmin
        ?? throw new EmitGCodeException(_errorContext, Messages.Params_MissingKey_Keys, "Z");

    public abstract double T_mm { get; }
    public abstract double O_mm { get; }
    public abstract double A_mm { get; }
    public abstract string M { get; }
    public abstract double? W_mm { get; }
    public abstract double B_mm { get; }

    public abstract double? RawD_mm { get; }
    public abstract double? RawP_mm { get; }
    public abstract double? RawU_mm { get; }

    public double D_mm => RawD_mm ?? throw new EmitGCodeException(_errorContext, Messages.Params_MissingKey_Keys, "D");
    public double P_mm => RawP_mm ?? throw new EmitGCodeException(_errorContext, Messages.Params_MissingKey_Keys, "P");
    public double U_mm => RawU_mm ?? throw new EmitGCodeException(_errorContext, Messages.Params_MissingKey_Keys, "U");
}

public class PathParams : AbstractParams {
    private readonly bool _topLevel;
    private IEmitParams? _emitParams;

    private class WithEmitParamsWrapper : IDisposable {
        private readonly PathParams _pathParams;
        public WithEmitParamsWrapper(PathParams pathParams, IEmitParams emitParams) {
            _pathParams = pathParams;
            _pathParams._emitParams = emitParams;
            _pathParams.CheckValues();
        }

        public void Dispose() {
            _pathParams._emitParams = null;
        }
    }

    public IDisposable WithEmitParams(IEmitParams millingParams) => new WithEmitParamsWrapper(this, millingParams);

    private T? CheckEmitParams<T>() {
        if (_emitParams == null) {
            throw new NullReferenceException("Internal error: _emitParams is null");
        }
        return default;
    }

    private T Check<T>(T value, Func<T, bool> ok, Action<T> error) {
        CheckEmitParams<object>();
        if (!ok(value)) {
            error(value);
        }
        return value;
    }

    private double CheckGt0(double value, string msg)
        => Check(value, value => value.Gt(0), value => Error(msg, value));

    private double? CheckGt0(double? value, string msg)
        => Check(value, value => !value.HasValue || value.Value.Gt(0), value => Error(msg, value!));

    public override double GetDouble(char key, Func<string, double> errorAndNull)
        => CheckEmitParams<double?>() ?? base.GetDouble(key, errorAndNull);

    public override double? GetDouble(char key) 
        => CheckEmitParams<double?>() ?? base.GetDouble(key);

    public override string? GetString(char key)
        => CheckEmitParams<string>() ?? base.GetString(key);

    public override double F_mmpmin => CheckGt0(base.F_mmpmin, Messages.Params_FMustBeGtThan0_F);
    public override double G_mmpmin => CheckGt0(base.G_mmpmin, Messages.Params_GMustBeGtThan0_G);
    public override double I_mm => CheckGt0(base.I_mm, Messages.Params_IMustBeGtThan0_I);
    public override double J_deg => CheckGt0(base.J_deg, Messages.Params_JMustBeGtThan0_J);
    public override double S_mm => Check(base.S_mm, value => value.Gt(T_mm),
                                         value => Error(Messages.Params_SMustBeGtThanT_S_T, value, T_mm));
    public override double? Y_mm => CheckGt0(base.Y_mm, Messages.Params_YMustBeGtThan0_Y);
    public override double Z_mmpmin => CheckGt0(base.Z_mmpmin, Messages.Params_ZMustBeGtThan0_Z);

    public override double? RawI_mm => GetDouble('I') ?? _emitParams!.RawI_mm;
    public override double K_mm => GetDouble('K') ?? _emitParams!.K_mm;
    public override double? RawJ_deg => GetDouble('J') ?? _emitParams!.RawJ_deg;
    public override double? RawF_mmpmin => GetDouble('F') ?? _emitParams!.RawF_mmpmin;
    public override double? RawG_mmpmin => GetDouble('G') ?? _emitParams!.RawG_mmpmin;
    public override double? RawS_mm => GetDouble('S') ?? T_mm + RawY_mm
                                           ?? (_topLevel ? _emitParams!.RawS_mm : T_mm + O_mm);
    public override double? RawY_mm => GetDouble('Y') ?? _emitParams!.RawY_mm;
    public override double? RawZ_mmpmin => GetDouble('Z') ?? _emitParams!.RawZ_mmpmin;
    public override double B_mm => GetDouble('B') ?? _emitParams!.B_mm;

    public override double? RawD_mm => GetDouble('D');
    public override double? RawP_mm => GetDouble('P');
    public override double? RawU_mm => GetDouble('U');

    public override double A_mm => GetDouble('A') ?? 4 * O_mm;
    public override double T_mm => GetDouble('T', OnErrorNaN);
    public override double O_mm => GetDouble('O', OnErrorNaN);
    public override string M => GetString(Text, 'M', OnError);
    public string? E => GetString('E');
    public override double? W_mm => GetDouble('W');
    public string OutFileSuffix => GetString('R') ?? "";
    public FormalVariables FormalVariables { get; }

    public PathParams(ParamsText text, bool topLevel, ActualVariables superpathVariables, string errorContext, Action<string, string> onError) : base(text, superpathVariables, errorContext, onError) {
        _topLevel = topLevel;

        CheckKeys(text, "FGBDIJSTOMPUZAWREY");
        FormalVariables = new FormalVariables(errorContext, text.VariableStrings);
    }

    protected override void CheckValues() {
        base.CheckValues();
        if (RawD_mm.HasValue && B_mm.Ge(RawD_mm.Value)) {
            Error(Messages.Params_DMustBeGtThanB_D_B, RawD_mm, B_mm);
        }
        if (RawP_mm.HasValue && RawP_mm.Value.Le(0)) {
            Error(Messages.Params_PMustBeGtThan0_P, RawP_mm);
        }
        if (RawU_mm.HasValue && RawU_mm.Value.Le(0)) {
            Error(Messages.Params_UMustBeGtThan0_U, RawU_mm);
        }
    }
}

public abstract class AbstractChildParams : AbstractParams {
    private readonly IParams _parent;

    public override double  B_mm => _parent.B_mm;
    public override double? RawD_mm => _parent.RawD_mm;
    public override double? RawP_mm => _parent.RawP_mm;
    public override double? RawU_mm => _parent.RawU_mm;

    public override double? RawF_mmpmin => _parent.RawF_mmpmin;
    public override double? RawG_mmpmin => _parent.RawG_mmpmin;
    public override double? RawI_mm => _parent.RawI_mm;
    public override double K_mm => _parent.K_mm;
    public override double? RawJ_deg => _parent.RawJ_deg;
    public override double? RawS_mm => GetDouble('S') ?? _parent.RawS_mm;
    public override double? RawY_mm => _parent.RawY_mm;
    public override double? RawZ_mmpmin => _parent.RawZ_mmpmin;

    public override double T_mm => _parent.T_mm;
    public override double O_mm => _parent.O_mm;
    public override string M => _parent.M;
    public override double A_mm => _parent.A_mm;
    public override double? W_mm => _parent.W_mm;

    protected AbstractChildParams(ParamsText text, ActualVariables superpathVariables, string errorContext, IParams parent, Action<string, string> onError) : base(text, superpathVariables, errorContext, onError) {
        _parent = parent;
    }
}

public class ChainParams : AbstractChildParams, IParams {
    public const string KEYS = "NIKJW";
    public override double? RawI_mm => GetDouble('I') ?? base.RawI_mm;
    public override double? RawJ_deg => GetDouble('J') ?? base.RawJ_deg;
    public override double K_mm => GetDouble('K') ?? base.K_mm;
    public override double? W_mm => GetDouble('W') ?? base.W_mm;

    public ChainParams(ParamsText text, ActualVariables superpathVariables, string errorContext, IParams pathParams, Action<string, string> onError) : base(text.LimitedTo(KEYS), superpathVariables, errorContext, pathParams, onError) {
        CheckKeys(text, KEYS + MillParams.MILL_KEYS + MillParams.MARK_KEYS);
    }
}

public class SweepParams : AbstractChildParams {
    public SweepParams(ParamsText text, ActualVariables superpathVariables, string errorContext, IParams pathParams, Action<string, string> onError) : base(text, superpathVariables, errorContext, pathParams, onError) {
        CheckKeys(text, "SN");
    }
}

public class MillParams : AbstractChildParams {
    public const string MILL_KEYS = "FBSNQ";
    public const string MARK_KEYS = "FDSNQ";
    public const string SUPPORT_KEYS = "FDBSNPUQ";
    public override double? RawF_mmpmin => GetDouble('F') ?? base.RawF_mmpmin;
    public override double B_mm => GetDouble('B') ?? base.B_mm;
    public override double? RawD_mm => GetDouble('D') ?? base.RawD_mm;
    public override double? RawP_mm => GetDouble('P') ?? base.RawP_mm;
    public override double? RawU_mm => GetDouble('U') ?? base.RawU_mm;
    public string? Q => GetString('Q');

    public MillParams(ParamsText text, ActualVariables superpathVariables, MillType millType, string errorContext, IParams chainParams, Action<string, string> onError) : base(text.LimitedTo(
        millType switch {
            MillType.Mill => MILL_KEYS,
            MillType.Mark => MARK_KEYS,
            MillType.WithSupports => SUPPORT_KEYS,
            _ => throw new Exception("Internal error: Unexpected Milltype " + millType)
        }), superpathVariables, errorContext, chainParams, onError) {
        CheckKeys(text, MILL_KEYS + MARK_KEYS + SUPPORT_KEYS + ChainParams.KEYS);
    }
}

public class HelixParams : AbstractChildParams {
    public const string MILL_KEYS = "FBIQ";
    public const string MARK_KEYS = "FDIQ";
    public const string SUPPORT_KEYS = "FDBIPUQ";

    public override double? RawF_mmpmin => GetDouble('F') ?? base.RawF_mmpmin;
    public override double B_mm => GetDouble('B') ?? base.B_mm;
    public override double? RawD_mm => GetDouble('D') ?? base.RawD_mm;
    public override double? RawI_mm => GetDouble('I') ?? base.RawI_mm;
    public override double? RawP_mm => GetDouble('P') ?? base.RawP_mm;
    public override double? RawU_mm => GetDouble('U') ?? base.RawU_mm;
    public string? Q => GetString('Q');

    public HelixParams(ParamsText text, ActualVariables superpathVariables, MillType millType, string errorContext, IParams pathParams, Action<string, string> onError) : base(text, superpathVariables, errorContext, pathParams, onError) {
        CheckKeys(text,
                    millType switch {
                        MillType.Mill => MILL_KEYS,
                        MillType.Mark => MARK_KEYS,
                        MillType.WithSupports => SUPPORT_KEYS,
                        _ => throw new Exception("Internal error: Unexpected Milltype " + millType)
                    });
    }
}

public class DrillParams : AbstractChildParams {
    public override double? RawG_mmpmin => GetDouble('G') ?? base.RawG_mmpmin;
    public override double  B_mm => GetDouble('B') ?? base.B_mm;
    public override double? RawD_mm => GetDouble('D') ?? base.RawD_mm;
    public string? Q => GetString('Q');

    public DrillParams(ParamsText text, ActualVariables superpathVariables, bool isMark, string errorContext, IParams pathParams, Action<string, string> onError) : base(text, superpathVariables, errorContext, pathParams, onError) {
        CheckKeys(text, isMark ? "GDQ" : "GBQ");
    }
}

public class SubpathParams : AbstractChildParams {
    public override double T_mm => GetDouble('T') ?? base.T_mm;
    public override double O_mm => GetDouble('O') ?? base.O_mm;
    public override string M => GetString('M') ?? base.M;
    public double H_mm => GetDouble('H') ?? 0;
    public Regex? ParentE { get; }

    public ActualVariables ActualVariables { get; }

    public SubpathParams(ParamsText text, ActualVariables superpathVariables, string errorContext, PathParams pathParams, Action<string, string> onError) : base(text, superpathVariables, errorContext, pathParams, onError) {
        CheckKeys(text, "THOMNC>"); // C is not stored anywhere; see documentation for its purpose
        if (pathParams.E == null) {
            ParentE = null;
        } else {
            try {
                ParentE = new Regex(pathParams.E);
            } catch (ArgumentException ex) {
                Error(Messages.Params_InvalidRegexInPath_E_Message, pathParams.E, ex.Message);
            }
        }
        ActualVariables = new ActualVariables(superpathVariables.InterpolateInto(text.VariableStrings));
    }
}

public class ZProbeParams : AbstractChildParams {
    public double? RawT_mm => GetDouble('T');
    public string? L => GetString('L');
    public override double? RawZ_mmpmin => GetDouble('Z') ?? base.RawZ_mmpmin;

    public ZProbeParams(ParamsText text, ActualVariables superpathVariables, string errorContext, IParams pathParams,
        Action<string, string> onError) : base(text, superpathVariables, errorContext, pathParams, onError) {
        CheckKeys(text, "TLZ");
    }
}
