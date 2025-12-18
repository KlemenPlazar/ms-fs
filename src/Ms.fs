module Ms

open System
open System.Text.RegularExpressions
open System.Globalization

// Time constants (in milliseconds)
let private s = 1000.0
let private m = s * 60.0
let private h = m * 60.0
let private d = h * 24.0
let private w = d * 7.0
let private y = d * 365.25
let private mo = y / 12.0

type Options =
    { /// Set to `true` to use verbose formatting. Defaults to `false`.
      Long: bool }

let private defaultOptions = { Long = false }

/// Parse the given string and return milliseconds as a float.
/// Throws if input length is 0 or > 100.
let parse (str: string) : float =
    if isNull str || str.Length = 0 || str.Length > 100 then
        raise (
            ArgumentException(
                $"Value provided to ms.parse() must be a string with length between 1 and 99. value={str}"
            )
        )

    // Regex equivalent to the JS implementation
    let pattern =
        "^(?<value>-?\\d*\\.?\\d+) *(?<unit>milliseconds?|msecs?|ms|seconds?|secs?|s|minutes?|mins?|m|hours?|hrs?|h|days?|d|weeks?|w|months?|mo|years?|yrs?|y)?$"

    let mMatch =
        Regex.Match(str, pattern, RegexOptions.IgnoreCase ||| RegexOptions.CultureInvariant)

    if not mMatch.Success then
        Double.NaN
    else
        let valueStr = mMatch.Groups.["value"].Value
        let unit =
            let g = mMatch.Groups.["unit"]
            if g.Success then g.Value.ToLowerInvariant() else "ms"

        let n =
            match Double.TryParse(valueStr, NumberStyles.Float, CultureInfo.InvariantCulture) with
            | true, v -> v
            | _ -> Double.NaN

        match unit with
        | "years"
        | "year"
        | "yrs"
        | "yr"
        | "y" -> n * y
        | "months"
        | "month"
        | "mo" -> n * mo
        | "weeks"
        | "week"
        | "w" -> n * w
        | "days"
        | "day"
        | "d" -> n * d
        | "hours"
        | "hour"
        | "hrs"
        | "hr"
        | "h" -> n * h
        | "minutes"
        | "minute"
        | "mins"
        | "min"
        | "m" -> n * m
        | "seconds"
        | "second"
        | "secs"
        | "sec"
        | "s" -> n * s
        | "milliseconds"
        | "millisecond"
        | "msecs"
        | "msec"
        | "ms" -> n
        | unknown ->
            raise (
                ArgumentException(
                    $"Unknown unit \"{unknown}\" provided to ms.parse(). value={str}"
                )
            )

/// Parse the given string in a "strict" way (same behavior as `parse` in this port).
let parseStrict (value: string) : float = parse value

// Short format
let private fmtShort (ms: float) : string =
    let msAbs = Math.Abs ms
    let formatNumber (v: float) =
        v.ToString("0.############", CultureInfo.InvariantCulture)

    if msAbs >= y then
        Math.Round(ms / y) |> int64 |> sprintf "%dy"
    elif msAbs >= mo then
        Math.Round(ms / mo) |> int64 |> sprintf "%dmo"
    elif msAbs >= w then
        Math.Round(ms / w) |> int64 |> sprintf "%dw"
    elif msAbs >= d then
        Math.Round(ms / d) |> int64 |> sprintf "%dd"
    elif msAbs >= h then
        Math.Round(ms / h) |> int64 |> sprintf "%dh"
    elif msAbs >= m then
        Math.Round(ms / m) |> int64 |> sprintf "%dm"
    elif msAbs >= s then
        Math.Round(ms / s) |> int64 |> sprintf "%ds"
    else
        // Preserve exact ms value (can be fractional)
        formatNumber ms + "ms"

// Pluralization helper
let private plural (ms: float) (msAbs: float) (n: float) (name: string) : string =
    let isPlural = msAbs >= n * 1.5
    let count = Math.Round(ms / n) |> int64
    if isPlural then
        sprintf "%d %ss" count name
    else
        sprintf "%d %s" count name

// Long format
let private fmtLong (ms: float) : string =
    let msAbs = Math.Abs ms
    let formatNumber (v: float) =
        v.ToString("0.############", CultureInfo.InvariantCulture)

    if msAbs >= y then
        plural ms msAbs y "year"
    elif msAbs >= mo then
        plural ms msAbs mo "month"
    elif msAbs >= w then
        plural ms msAbs w "week"
    elif msAbs >= d then
        plural ms msAbs d "day"
    elif msAbs >= h then
        plural ms msAbs h "hour"
    elif msAbs >= m then
        plural ms msAbs m "minute"
    elif msAbs >= s then
        plural ms msAbs s "second"
    else
        formatNumber ms + " ms"

/// Format the given milliseconds value to a human‑readable string.
/// Throws if the value is not finite.
let format (ms: float) (options: Options option) : string =
    if Double.IsNaN ms || Double.IsInfinity ms then
        raise (ArgumentException("Value provided to ms.format() must be of type number."))

    let opts = defaultArg options defaultOptions
    if opts.Long then
        fmtLong ms
    else
        fmtShort ms
