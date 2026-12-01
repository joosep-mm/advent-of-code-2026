module Helpers

open System.IO

/// This helper assumes the input file resides in src/inputs/...
/// The file name passed should just be the name of the file, e.g. day1_input.txt
let readFile (fileName: string) : string list =
    File.ReadAllLines(@$"src/inputs/{fileName}") |> Seq.toList