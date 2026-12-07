module DictIO

open System.IO
open System.Text.Json
open Types

let defaultFilePath = "dictionary.json"

let loadFromFile (filePath: string) : Result<Dictionary, string> =
    try
        if not (File.Exists(filePath)) then
            Error $"File '{filePath}' was not found."
        else
            let json = File.ReadAllText(filePath)
            let loaded = JsonSerializer.Deserialize<Dictionary>(json)
            if isNull (box loaded) then Ok Map.empty else Ok loaded
    with ex ->
        Error $"Could not load file: {ex.Message}"

// Serializes the dictionary to formatted JSON and writes it to the specified file path.
let saveToFile (filePath: string) (dict: Dictionary) : Result<unit, string> =
    try
        // Reject empty or whitespace-only paths before attempting to write to disk
        if System.String.IsNullOrWhiteSpace(filePath) then
            Error "Could not save file: File path cannot be empty."
        else
            // Format JSON with indentation so the file is clean and human-readable
            let options = JsonSerializerOptions(WriteIndented = true)
            // Convert the F# Map<string, string> into a JSON string
            let json = JsonSerializer.Serialize<Dictionary>(dict, options)
            // Write the JSON text to the file (creates the file or overwrites it)
            File.WriteAllText(filePath, json)
            // Return Ok () to tell the GUI that saving succeeded
            Ok ()
    with ex ->
        // Catch any I/O or serialization errors without crashing the app
        Error $"Could not save file: {ex.Message}"