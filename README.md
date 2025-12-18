## FsMs

Use this F# library to easily convert various time formats to milliseconds, and to format millisecond values back into human‑readable strings.  
It is a port of the popular JavaScript package `ms`, adapted to idiomatic F# and .NET.

### Examples – Parse to Milliseconds

```fsharp
open Ms

parse "2 days"   // 172800000.0
parse "1d"       // 86400000.0
parse "10h"      // 36000000.0
parse "2.5 hrs"  // 9000000.0
parse "2h"       // 7200000.0
parse "1m"       // 60000.0
parse "5s"       // 5000.0
parse "1y"       // 31557600000.0
parse "100"      // 100.0
parse "-3 days"  // -259200000.0
parse "-1h"      // -3600000.0
parse "-200"     // -200.0
```

### Convert from Milliseconds

```fsharp
open Ms

format 60000.0 None              // "1m"
format (2.0 * 60000.0) None      // "2m"
format (-3.0 * 60000.0) None     // "-3m"
format (parse "10 hours") None   // "10h"
```

### Time Format Written Out (Long Form)

```fsharp
open Ms

let long = Some { Long = true }

format 60000.0 long              // "1 minute"
format (2.0 * 60000.0) long      // "2 minutes"
format (-3.0 * 60000.0) long     // "-3 minutes"
format (parse "10 hours") long   // "10 hours"
```

### Input Formats (Units)

The following unit names are supported:

```text
Years:          "years", "year", "yrs", "yr", "y"
Months:         "months", "month", "mo"
Weeks:          "weeks", "week", "w"
Days:           "days", "day", "d"
Hours:          "hours", "hour", "hrs", "hr", "h"
Minutes:        "minutes", "minute", "mins", "min", "m"
Seconds:        "seconds", "second", "secs", "sec", "s"
Milliseconds:   "milliseconds", "millisecond", "msecs", "msec", "ms"
```

These formats can be lowercase (`"minutes"`), uppercase (`"MINUTES"`), or capitalized (`"Minutes"`).  
There can be a space (`"2 minutes"`) or not (`"2minutes"`).

If no unit is passed (e.g. `"2"`), the unit defaults to **milliseconds**.  
Fractional input values like `"0.5m"`, `"-0.5m"`, `".5m"`, and `"-.5m"` are supported.

### Installation

Add the library to your .NET / F# project using your preferred package manager. For example, with the .NET CLI:

```bash
dotnet add package FsMs
```

Or using Paket:

```bash
paket add FsMs
```

(Replace `FsMs` with the actual package ID you publish under, if different.)

### Features

- Works in any .NET runtime where F# runs (e.g. .NET 6+, .NET Framework with F# support)
- If you pass a **number of milliseconds** to `format`, you get a **string with a unit**
- If you pass a **string containing only a number**, `parse` returns that number as milliseconds (e.g. `"100"` → `100.0`)
- If you pass a **string with a number and a valid unit**, `parse` returns the number of equivalent milliseconds

### F# API Overview

The main functions are exposed from the `Ms` module:

```fsharp
module Ms =
    val parse : string -> float
    val parseStrict : string -> float
    val format : float -> Options option -> string

type Options =
    { Long : bool }
```

- **`parse`**: Parses a string and returns a `float` representing milliseconds.  
  - Throws `ArgumentException` if the input is not a non‑empty string with length between 1 and 99.
  - Returns `Double.NaN` if the format is not recognized.

- **`parseStrict`**: Same runtime behavior as `parse` in this F# port, but kept as a separate function to mirror the original JavaScript API and to allow you to distinguish “strict” use in your own code.

- **`format`**: Formats a millisecond value to a human‑readable string.
  - `format ms None` uses the **short** format (e.g. `"2h"`, `"5m"`, `"500ms"`).
  - `format ms (Some { Long = true })` uses the **long** format (e.g. `"2 hours"`, `"5 minutes"`, `"500 ms"`).
  - Throws `ArgumentException` if `ms` is `NaN`, `PositiveInfinity`, or `NegativeInfinity`.

### Advanced Usage

You can use the helpers directly if you prefer more explicit code:

```fsharp
open Ms

let msValue = parse "1h"        // 3600000.0
let short   = format 2000.0 None   // "2s"
let long    = format 2000.0 (Some { Long = true })  // "2 seconds"
```

Because F# is statically typed, you can wrap these calls in your own domain‑specific types or modules to further constrain valid inputs if desired.

### Error Handling

Both `parse` and `format` throw `ArgumentException` when given invalid arguments (e.g. empty string, overly long string, non‑finite numbers).  
You can safely handle these cases using standard F# exception handling:

```fsharp
open Ms

let tryParseMs (s: string) =
    try
        let v = parse s
        if Double.IsNaN v then
            None
        else
            Some v
    with :? ArgumentException ->
        None
```

This mirrors the behavior of the original JavaScript `ms` package while fitting naturally into common F# patterns.
