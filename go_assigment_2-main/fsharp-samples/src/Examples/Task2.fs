module Task2

// Control Flow
// F# uses if/elif/else for decisions, match for pattern matching.
// Loops: for (iterative), while (conditional).
// Unlike C#, no break/continue; recursion preferred over loops.

// If expressions: Return values, not statements.
// Real-life: Check if a person is adult.

let isAdult age =
    if age >= 18 then
        "Adult"
    elif age >= 13 then
        "Teen"
    else
        "Child"

// Match: Exhaustive pattern matching.
// Real-life: Process user input.

let processInput input =
    match input with
    | "yes" -> "Affirmative"
    | "no" -> "Negative"
    | _ -> "Unknown"

// For loops: Iterate over ranges or collections.
// Real-life: Sum numbers in a list.

let sumList lst =
    let mutable sum = 0
    for num in lst do
        sum <- sum + num
    sum

// While loops: Condition-based.
// Real-life: Countdown timer.

let countdown n =
    let mutable count = n
    while count > 0 do
        printfn "%d" count
        count <- count - 1
    printfn "Done!"

// Recursive loop alternative (preferred in F#).
// Real-life: Factorial.

let rec factorial n =
    if n <= 1 then 1
    else n * factorial (n - 1)

// Examples
let main () =
    printfn "Is 20 adult? %s" (isAdult 20)
    printfn "Process 'yes': %s" (processInput "yes")
    printfn "Sum [1;2;3]: %d" (sumList [1;2;3])
    countdown 3
    printfn "Factorial 5: %d" (factorial 5)