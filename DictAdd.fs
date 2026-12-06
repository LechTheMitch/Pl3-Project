module DictAdd
open System
open System.Collections.Generic
open Types

// Adds a new word and its definition to the dictionary without mutating the original map.
let addWord (word: string) (definition: string) (dict: Dictionary) : Result<Dictionary, string> =
    if String.IsNullOrWhiteSpace word then
        Error "Word cannot be empty"
    elif String.IsNullOrWhiteSpace definition then
        Error "Definition cannot be empty"
    else
        let targetWord = word.Trim()
        let targetDefinition = definition.Trim()

        // Compare keys case-insensitively to prevent duplicates like "Book" and "book".
        let exists =
            dict
            |> Map.exists (fun k _ -> String.Equals(k, targetWord, StringComparison.OrdinalIgnoreCase))

        if exists then
            Error "Word already exists"
        else
            Ok (Map.add targetWord targetDefinition dict)

// Deletes a word from the dictionary 
let deleteWord (word: string) (dict: Dictionary) : Result<Dictionary, string> =
    let target = word.Trim()

    if String.IsNullOrWhiteSpace target then
        Error "Word cannot be empty"
    else
        match dict |> Map.tryFindKey (fun k _ -> k.Equals(target, StringComparison.OrdinalIgnoreCase)) with
        | Some key -> Ok (Map.remove key dict)
        | None -> Error "Word not found"




































