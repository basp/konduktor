namespace Konduktor

open System
open FSharp.Data.UnitSystems.SI.UnitSymbols

type [<Measure>] rad

type Sample = float
type Time = float<s>
type Frequency = float<Hz>
type Signal = Time -> Sample

module Signal =
    let π = Math.PI |> LanguagePrimitives.FloatWithMeasure<rad>
    
    let constant (v: Sample) : Signal =
        fun _ -> v
    
    let map (f: Sample -> Sample) (s: Signal) : Signal =
        s >> f

    let zipWith
        (f: Sample -> Sample -> Sample)
        (s1: Signal) (s2: Signal) : Signal =
        fun t -> f (s1 t) (s2 t)
    
    let add (s1: Signal) (s2: Signal) : Signal =
        zipWith (+) s1 s2
    
    let mul (s1: Signal) (s2: Signal) : Signal =
        zipWith (*) s1 s2
    
    let sine (f: Frequency) : Signal =
        let ``2π`` = 2.0 * π
        fun t ->            
            // Normalized phase between [0, 1).
            let totalCycles = t * f
            let phase = totalCycles - floor totalCycles
            ``2π`` * phase |> float |> sin

    let square (freq: Frequency) : Signal =
        fun t ->
            let totalCycles = t * freq
            if totalCycles % 1.0 < 0.5 then 1.0
            else -1.0
        
        // sine freq
        // |> map (fun x ->
        //     if x >= 0.0 then 1.0
        //     else -1.0)
        
             