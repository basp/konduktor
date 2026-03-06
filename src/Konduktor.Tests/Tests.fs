module Konduktor.Tests

open System
open FSharp.Data.UnitSystems.SI.UnitSymbols
open Xunit

let pi = Math.PI

let eps = 1e-9

[<Fact>]
let ``constant is constant for all time values`` () =
    let ts =
        [(-2.0 * pi) .. 0.1 .. (2.0 * pi)]
        |> List.map LanguagePrimitives.FloatWithMeasure<s>
    let ys = ts |> List.map (Signal.constant 42)
    Assert.All(ys, (fun y -> Assert.Equal(42.0, y, eps)))

[<Fact>]
let ``sample sine at well known points`` () =
    let s = Signal.sine 1.0<Hz>
    Assert.Equal(0.0, s 0.0<s>, eps)
    Assert.Equal(1.0, s 0.25<s>, eps)
    Assert.Equal(0.0, s 0.5<s>, eps)
    Assert.Equal(-1.0, s 0.75<s>, eps)
    Assert.Equal(0.0, s 1.0<s>, eps)

[<Fact>]
let ``sample square at well known points`` () =
    let s = Signal.square 1.0<Hz>
    Assert.Equal(1.0, s 0.0<s>, eps)
    Assert.Equal(1.0, s 0.25<s>, eps)
    Assert.Equal(-1.0, s 0.5<s>, eps)
    Assert.Equal(-1.0, s 0.75<s>, eps)
    Assert.Equal(-1.0, s 0.99<s>, eps)
    Assert.Equal(1.0, s 1.0<s>, eps)
