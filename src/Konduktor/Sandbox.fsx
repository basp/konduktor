#r "nuget: Plotly.NET"

open System
open Plotly.NET

let pi = Math.PI

let xs = [-pi .. 0.1 .. pi]

let charts = [
    Chart.Line(xs, [ for x in xs -> sin x ])
    Chart.Line(xs, [ for x in xs -> cos x ])
]

charts |> Chart.combine |> Chart.show