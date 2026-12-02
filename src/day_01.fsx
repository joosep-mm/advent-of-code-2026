#load "helpers/helpers.fsx"
open Helpers

let productOfFirstThree (xs: (string * int) list) =
    xs
    |> List.take 3
    |> List.map fst
    |> List.map (fun x -> x |> int)
    |> List.fold (fun agg x -> x * agg) 1

let input = readFileLines "day_01_input.txt"

let idAndCount: (string * int) list = input |> List.countBy id

// Part 1
let part1Ordering: (string * int) list = idAndCount |> List.sortByDescending snd

let part1Solution: int = part1Ordering |> productOfFirstThree

// Part 2
let part2Ordering: (string * int) list = idAndCount |> List.sortBy snd

let part2Solution: int = part2Ordering |> productOfFirstThree
