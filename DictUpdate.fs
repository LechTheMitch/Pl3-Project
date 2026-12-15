module DictUpdate

open System
open Types

let updateWord (word: string) (newDefinition: string) (dict: Dictionary) : Result<Dictionary, string> =
    if String.IsNullOrWhiteSpace word then
        Error "Word cannot be empty"
    elif String.IsNullOrWhiteSpace newDefinition then
        Error "Definition cannot be empty"
    else
        let target = word.Trim()
        let definition = newDefinition.Trim()

        match dict |> Map.tryFindKey (fun k _ -> String.Equals(k, target, StringComparison.OrdinalIgnoreCase)) with
        | Some existingKey ->
            Ok (Map.add existingKey definition dict)
        | None ->
            Error "Word not found"
