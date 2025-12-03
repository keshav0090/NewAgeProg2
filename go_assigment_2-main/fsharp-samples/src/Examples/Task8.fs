module Task8

open System

// Uncomment these after adding NuGet dependencies!
(*
open System.Data.SqlClient
open MongoDB.Driver
open MongoDB.Bson
*)

let sqlExample () =
    // In-memory SQLite (Note: This code needs System.Data.SQLite, not SqlClient!)
    // For demonstration, you must install and reference proper packages.
    printfn "SQL Example: Requires System.Data.SQLite or System.Data.SqlClient NuGet package"

let mongoExample () =
    printfn "MongoDB Example: Requires MongoDB.Driver NuGet package"

let main () =
    printfn "Running SQL example..."
    try sqlExample () with ex -> printfn "SQL error: %s" ex.Message

    printfn "Running MongoDB example..."
    try mongoExample () with ex -> printfn "MongoDB error: %s" ex.Message
