#load "helpers/helpers.fsx"
open Helpers

// Core

let waypoints = [ "r"; "o"; "y"; "g"; "b"; "v" ]

let input: string = readFile "day_02_input.txt"

let getDistance (start: string) (finish: string) : int =
    let startIndex = waypoints |> List.findIndex (fun s -> s = start)
    let endIndex = waypoints |> List.findIndex (fun e -> e = finish)
    let distance = endIndex - startIndex
    if (distance > 0) then distance else (waypoints |> List.length) + distance

let getTotalDistance (steps: string list) : int =
    steps
    |> List.windowed 2
    |> List.map (fun pair -> (pair[0], pair[1]))
    |> List.fold (fun sum (s, e) -> sum + getDistance s e) 0

let getFurthestWaypoint (start: string) (waypoints: string list) : string =
    waypoints
    |> List.map (fun w -> (w, getDistance start w))
    |> List.sortByDescending snd
    |> List.head
    |> fst

// Parts

let part1 (input: string) : int =
    $"r{input}" |> Seq.toList |> List.map string |> getTotalDistance

let part1Answer = part1 input


let part2 (input: string) : int =
    let rec part2Runner (newPath: string list) (input: string list) : string list =
        if (input |> List.isEmpty) then
            newPath
        else
            let nextStep = getFurthestWaypoint newPath.Head (input |> List.distinct)
            part2Runner (nextStep :: newPath) (input |> remove_first (fun x -> x = nextStep))

    part2Runner [ "r" ] (input |> Seq.toList |> List.map string)
    |> List.rev
    |> getTotalDistance

let part2Answer = part2 input

// Tests
check part1 "obbvb" 16
check part1 "roygbv" 11
check part1 "vbgyor" 30
check part1 "vvvvvv" 35

check part2 "vrvbvg" 33
check part2 "groovyyoyo" 55
check part2 "roygbvroygbvroygbv" 103
