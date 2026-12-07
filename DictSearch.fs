module DictSearch

open Types

let search (query: string) (dict: Dictionary) : (string * string) list =
    let q = if isNull query then "" else query.Trim().ToLowerInvariant()

    let isMatch (word: string) =
        q = "" || word.ToLowerInvariant().Contains(q)

    dict
    |> Map.toList
    |> List.filter (fun (word, _) -> isMatch word)
    |> List.sortBy (fun (word, _) -> word.ToLowerInvariant())
