module DictAdd
open System
open System.Collections.Generic
open Types

// Stub: to be implemented by Ahmed Mostafa (Khaled may help)
let addWord (word: string) (definition: string) (dict: Dictionary) : Result<Dictionary, string> =
    Error "Not implemented yet (Ahmed Mostafa)"

// Deletes a word from the dictionary 
let deleteWord (word: string) (dict: Dictionary) : Result<Dictionary, string> =
    let target = word.Trim()

    if String.IsNullOrWhiteSpace target then
        Error "Word cannot be empty"
    else
        match dict |> Map.tryFindKey (fun k _ -> k.Equals(target, StringComparison.OrdinalIgnoreCase)) with
        | Some key -> Ok (Map.remove key dict)
        | None -> Error "Word not found"




































