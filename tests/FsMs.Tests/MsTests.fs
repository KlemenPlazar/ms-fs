namespace FsMs.Tests

open System
open Xunit
open Ms

type ``parse(string) tests`` () =

    [<Fact>]
    member _.``does not throw for basic value`` () =
        let action () = parse "1m" |> ignore
        action ()
        |> ignore

    [<Fact>]
    member _.``preserves ms when no unit`` () =
        Assert.Equal(100.0, parse "100")

    [<Fact>]
    member _.``converts units to ms (short forms)`` () =
        Assert.Equal(60000.0, parse "1m")
        Assert.Equal(3600000.0, parse "1h")
        Assert.Equal(172800000.0, parse "2d")
        Assert.Equal(1814400000.0, parse "3w")
        Assert.Equal(1000.0, parse "1s")
        Assert.Equal(100.0, parse "100ms")
        Assert.Equal(31557600000.0, parse "1y")

    [<Fact>]
    member _.``works with decimals and spaces`` () =
        Assert.Equal(5400000.0, parse "1.5h")
        Assert.Equal(1000.0, parse "1   s")

    [<Fact>]
    member _.``returns NaN for invalid strings`` () =
        Assert.True(Double.IsNaN (parse "☃"))
        Assert.True(Double.IsNaN (parse "10-.5"))
        Assert.True(Double.IsNaN (parse "foo"))

    [<Fact>]
    member _.``is case-insensitive`` () =
        Assert.Equal(1672552800000.0, parse "53 YeArS")
        Assert.Equal(32054400000.0, parse "53 WeEkS")
        Assert.Equal(4579200000.0, parse "53 DaYS")
        Assert.Equal(190800000.0, parse "53 HoUrs")
        Assert.Equal(53.0, parse "53 MiLliSeCondS")

    [<Fact>]
    member _.``supports numbers starting with dot`` () =
        Assert.Equal(0.5, parse ".5ms")

    [<Fact>]
    member _.``supports negative integers and decimals`` () =
        Assert.Equal(-100.0, parse "-100ms")
        Assert.Equal(-5400000.0, parse "-1.5h")
        Assert.Equal(-37800000.0, parse "-10.5h")
        Assert.Equal(-1800000.0, parse "-.5h")

type ``parse(long string) tests`` () =

    [<Fact>]
    member _.``converts long units to ms`` () =
        Assert.Equal(53.0, parse "53 milliseconds")
        Assert.Equal(17.0, parse "17 msecs")
        Assert.Equal(1000.0, parse "1 sec")
        Assert.Equal(60000.0, parse "1 min")
        Assert.Equal(3600000.0, parse "1 hr")
        Assert.Equal(172800000.0, parse "2 days")
        Assert.Equal(604800000.0, parse "1 week")
        Assert.Equal(2629800000.0, parse "1 month")
        Assert.Equal(31557600000.0, parse "1 year")
        Assert.Equal(5400000.0, parse "1.5 hours")
        Assert.Equal(-100.0, parse "-100 milliseconds")
        Assert.Equal(-5400000.0, parse "-1.5 hours")
        Assert.Equal(-1800000.0, parse "-.5 hr")

type ``parse(invalid inputs) tests`` () =

    [<Fact>]
    member _.``throws on empty or too long strings`` () =
        Assert.Throws<ArgumentException>(fun () -> parse "" |> ignore) |> ignore
        let longStr = String('▲', 101)
        Assert.Throws<ArgumentException>(fun () -> parse longStr |> ignore) |> ignore

    [<Fact>]
    member _.``throws on null`` () =
        Assert.Throws<ArgumentException>(fun () -> parse null |> ignore) |> ignore

type ``format(long=true) tests`` () =

    let long = Some { Long = true }

    [<Fact>]
    member _.``supports milliseconds`` () =
        Assert.Equal("500 ms", format 500.0 long)
        Assert.Equal("-500 ms", format -500.0 long)

    [<Fact>]
    member _.``supports seconds`` () =
        Assert.Equal("1 second", format 1000.0 long)
        Assert.Equal("1 second", format 1200.0 long)
        Assert.Equal("10 seconds", format 10000.0 long)
        Assert.Equal("-1 second", format -1000.0 long)
        Assert.Equal("-1 second", format -1200.0 long)
        Assert.Equal("-10 seconds", format -10000.0 long)

    [<Fact>]
    member _.``supports minutes`` () =
        Assert.Equal("1 minute", format (60.0 * 1000.0) long)
        Assert.Equal("1 minute", format (60.0 * 1200.0) long)
        Assert.Equal("10 minutes", format (60.0 * 10000.0) long)
        Assert.Equal("-1 minute", format (-1.0 * 60.0 * 1000.0) long)
        Assert.Equal("-1 minute", format (-1.0 * 60.0 * 1200.0) long)
        Assert.Equal("-10 minutes", format (-1.0 * 60.0 * 10000.0) long)

    [<Fact>]
    member _.``supports hours`` () =
        Assert.Equal("1 hour", format (60.0 * 60.0 * 1000.0) long)
        Assert.Equal("1 hour", format (60.0 * 60.0 * 1200.0) long)
        Assert.Equal("10 hours", format (60.0 * 60.0 * 10000.0) long)
        Assert.Equal("-1 hour", format (-1.0 * 60.0 * 60.0 * 1000.0) long)
        Assert.Equal("-1 hour", format (-1.0 * 60.0 * 60.0 * 1200.0) long)
        Assert.Equal("-10 hours", format (-1.0 * 60.0 * 60.0 * 10000.0) long)

    [<Fact>]
    member _.``supports days`` () =
        Assert.Equal("1 day", format (1.0 * 24.0 * 60.0 * 60.0 * 1000.0) long)
        Assert.Equal("1 day", format (1.0 * 24.0 * 60.0 * 60.0 * 1200.0) long)
        Assert.Equal("6 days", format (6.0 * 24.0 * 60.0 * 60.0 * 1000.0) long)
        Assert.Equal("-1 day", format (-1.0 * 1.0 * 24.0 * 60.0 * 60.0 * 1000.0) long)
        Assert.Equal("-1 day", format (-1.0 * 1.0 * 24.0 * 60.0 * 60.0 * 1200.0) long)
        Assert.Equal("-6 days", format (-1.0 * 6.0 * 24.0 * 60.0 * 60.0 * 1000.0) long)

    [<Fact>]
    member _.``supports weeks`` () =
        Assert.Equal("1 week", format (1.0 * 7.0 * 24.0 * 60.0 * 60.0 * 1000.0) long)
        Assert.Equal("2 weeks", format (2.0 * 7.0 * 24.0 * 60.0 * 60.0 * 1000.0) long)
        Assert.Equal("-1 week", format (-1.0 * 1.0 * 7.0 * 24.0 * 60.0 * 60.0 * 1000.0) long)
        Assert.Equal("-2 weeks", format (-1.0 * 2.0 * 7.0 * 24.0 * 60.0 * 60.0 * 1000.0) long)

    [<Fact>]
    member _.``supports months`` () =
        let month = 30.4375 * 24.0 * 60.0 * 60.0 * 1000.0
        Assert.Equal("1 month", format month long)
        Assert.Equal("1 month", format (30.4375 * 24.0 * 60.0 * 60.0 * 1200.0) long)
        Assert.Equal("10 months", format (30.4375 * 24.0 * 60.0 * 60.0 * 10000.0) long)
        Assert.Equal("-1 month", format (-1.0 * month) long)
        Assert.Equal("-1 month", format (-1.0 * 30.4375 * 24.0 * 60.0 * 60.0 * 1200.0) long)
        Assert.Equal("-10 months", format (-1.0 * 30.4375 * 24.0 * 60.0 * 60.0 * 10000.0) long)

    [<Fact>]
    member _.``supports years`` () =
        let year = 365.25 * 24.0 * 60.0 * 60.0 * 1000.0
        Assert.Equal("1 year", format (year + 1.0) long)
        Assert.Equal("1 year", format (365.25 * 24.0 * 60.0 * 60.0 * 1200.0 + 1.0) long)
        Assert.Equal("10 years", format (365.25 * 24.0 * 60.0 * 60.0 * 10000.0 + 1.0) long)
        Assert.Equal("-1 year", format (-1.0 * year - 1.0) long)
        Assert.Equal("-1 year", format (-1.0 * 365.25 * 24.0 * 60.0 * 60.0 * 1200.0 - 1.0) long)
        Assert.Equal("-10 years", format (-1.0 * 365.25 * 24.0 * 60.0 * 60.0 * 10000.0 - 1.0) long)

    [<Fact>]
    member _.``rounds long format`` () =
        Assert.Equal("3 days", format 234234234.0 long)
        Assert.Equal("-3 days", format -234234234.0 long)

type ``format(short) tests`` () =

    [<Fact>]
    member _.``supports milliseconds`` () =
        Assert.Equal("500ms", format 500.0 None)
        Assert.Equal("-500ms", format -500.0 None)

    [<Fact>]
    member _.``supports seconds`` () =
        Assert.Equal("1s", format 1000.0 None)
        Assert.Equal("10s", format 10000.0 None)
        Assert.Equal("-1s", format -1000.0 None)
        Assert.Equal("-10s", format -10000.0 None)

    [<Fact>]
    member _.``supports minutes`` () =
        Assert.Equal("1m", format (60.0 * 1000.0) None)
        Assert.Equal("10m", format (60.0 * 10000.0) None)
        Assert.Equal("-1m", format (-1.0 * 60.0 * 1000.0) None)
        Assert.Equal("-10m", format (-1.0 * 60.0 * 10000.0) None)

    [<Fact>]
    member _.``supports hours`` () =
        Assert.Equal("1h", format (60.0 * 60.0 * 1000.0) None)
        Assert.Equal("10h", format (60.0 * 60.0 * 10000.0) None)
        Assert.Equal("-1h", format (-1.0 * 60.0 * 60.0 * 1000.0) None)
        Assert.Equal("-10h", format (-1.0 * 60.0 * 60.0 * 10000.0) None)

    [<Fact>]
    member _.``supports days`` () =
        Assert.Equal("1d", format (24.0 * 60.0 * 60.0 * 1000.0) None)
        Assert.Equal("6d", format (24.0 * 60.0 * 60.0 * 6000.0) None)
        Assert.Equal("-1d", format (-1.0 * 24.0 * 60.0 * 60.0 * 1000.0) None)
        Assert.Equal("-6d", format (-1.0 * 24.0 * 60.0 * 60.0 * 6000.0) None)

    [<Fact>]
    member _.``supports weeks`` () =
        Assert.Equal("1w", format (1.0 * 7.0 * 24.0 * 60.0 * 60.0 * 1000.0) None)
        Assert.Equal("2w", format (2.0 * 7.0 * 24.0 * 60.0 * 60.0 * 1000.0) None)
        Assert.Equal("-1w", format (-1.0 * 1.0 * 7.0 * 24.0 * 60.0 * 60.0 * 1000.0) None)
        Assert.Equal("-2w", format (-1.0 * 2.0 * 7.0 * 24.0 * 60.0 * 60.0 * 1000.0) None)

    [<Fact>]
    member _.``supports months`` () =
        let month = 30.4375 * 24.0 * 60.0 * 60.0 * 1000.0
        Assert.Equal("1mo", format month None)
        Assert.Equal("1mo", format (30.4375 * 24.0 * 60.0 * 60.0 * 1200.0) None)
        Assert.Equal("10mo", format (30.4375 * 24.0 * 60.0 * 60.0 * 10000.0) None)
        Assert.Equal("-1mo", format (-1.0 * month) None)
        Assert.Equal("-1mo", format (-1.0 * 30.4375 * 24.0 * 60.0 * 60.0 * 1200.0) None)
        Assert.Equal("-10mo", format (-1.0 * 30.4375 * 24.0 * 60.0 * 60.0 * 10000.0) None)

    [<Fact>]
    member _.``supports years`` () =
        let year = 365.25 * 24.0 * 60.0 * 60.0 * 1000.0
        Assert.Equal("1y", format (year + 1.0) None)
        Assert.Equal("1y", format (365.25 * 24.0 * 60.0 * 60.0 * 1200.0 + 1.0) None)
        Assert.Equal("10y", format (365.25 * 24.0 * 60.0 * 60.0 * 10000.0 + 1.0) None)
        Assert.Equal("-1y", format (-1.0 * year - 1.0) None)
        Assert.Equal("-1y", format (-1.0 * 365.25 * 24.0 * 60.0 * 60.0 * 1200.0 - 1.0) None)
        Assert.Equal("-10y", format (-1.0 * 365.25 * 24.0 * 60.0 * 60.0 * 10000.0 - 1.0) None)

    [<Fact>]
    member _.``rounds short format`` () =
        Assert.Equal("3d", format 234234234.0 None)
        Assert.Equal("-3d", format -234234234.0 None)

type ``format(invalid inputs) tests`` () =

    [<Fact>]
    member _.``throws on NaN and infinities`` () =
        Assert.Throws<ArgumentException>(fun () -> format Double.NaN None |> ignore) |> ignore
        Assert.Throws<ArgumentException>(fun () -> format Double.PositiveInfinity None |> ignore) |> ignore
        Assert.Throws<ArgumentException>(fun () -> format Double.NegativeInfinity None |> ignore) |> ignore
