module Task4

// Strings, Options, and Immutable Data
// Strings: Immutable, like in C# but with more methods.
// Options: Safe null handling.
// Immutable collections: Lists, maps, sets.

// String operations
let str = "Hello, F#"
let upper = str.ToUpper()
let substring = str.Substring(0, 5)
let contains = str.Contains("F#")

// Option type: Some(value) or None.
// Avoids null reference exceptions.

let safeDivide x y =
    if y = 0 then None
    else Some (x / y)

// Pattern match on options
let describeResult result =
    match result with
    | Some value -> sprintf "Result: %d" value
    | None -> "Division by zero"

// Immutable lists
let numbers = [1; 2; 3; 4; 5]
let doubled = List.map ((*) 2) numbers
let evens = List.filter (fun x -> x % 2 = 0) numbers

// Immutable maps (dictionaries)
let ages = Map [("Alice", 30); ("Bob", 25); ("Charlie", 35)]
let aliceAge = Map.tryFind "Alice" ages

// Immutable sets
let set1 = Set [1; 2; 3]
let set2 = Set [3; 4; 5]
let union = Set.union set1 set2

// Examples
let main () =
    printfn "Upper: %s" upper
    printfn "Substring: %s" substring
    printfn "Contains F#: %b" contains
    printfn "%s" (describeResult (safeDivide 10 2))
    printfn "%s" (describeResult (safeDivide 10 0))
    printfn "Doubled: %A" doubled
    printfn "Evens: %A" evens
    printfn "Alice age: %A" aliceAge
    printfn "Union: %A" union