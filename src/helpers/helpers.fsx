module Helpers

open System.IO

/// This helper assumes the input file resides in src/inputs/...
/// The file name passed should just be the name of the file, e.g. day1_input.txt
let readFileLines (fileName: string) : string list =
    File.ReadAllLines(@$"src/inputs/{fileName}") |> Seq.toList

let readFile (fileName: string) : string =
    File.ReadAllText(@$"src/inputs/{fileName}")

let check myFunction input expected =
    let actual = myFunction input

    if actual <> expected then
        failwithf $"Input %A{input}: expected %A{expected}, got %A{actual}"

let rec remove_first (pred: 'a -> bool) (lst: 'a list) : 'a list =
    match lst with
    | h :: t when pred h -> t
    | h :: t -> h :: remove_first pred t
    | _ -> []
