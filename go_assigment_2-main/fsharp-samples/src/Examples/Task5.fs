module Task5

// Tuple matching
let describePair (x, y) =
    match (x, y) with
    | (0, 0) -> "Origin"
    | (0, _) -> "Y-axis"
    | (_, 0) -> "X-axis"
    | _ -> "Somewhere else"

type Person = { Name: string; Age: int }

let greetPerson person =
    match person with
    | { Name = "Alice"; Age = age } when age < 30 -> "Young Alice"
    | { Name = name; Age = age } when age >= 30 -> sprintf "Mature %s" name
    | _ -> "Unknown"

type Shape =
    | Circle of radius: float
    | Rectangle of width: float * height: float
    | Triangle of baseLength: float * height: float

let area shape =
    match shape with
    | Circle r -> System.Math.PI * r * r
    | Rectangle (w, h) -> w * h
    | Triangle (b, h) -> 0.5 * b * h

let describeList lst =
    match lst with
    | [] -> "Empty"
    | [x] -> sprintf "Single: %d" x
    | x :: y :: _ -> sprintf "First two: %d, %d" x y

let (|Even|Odd|) n = if n % 2 = 0 then Even else Odd

let describeNumber n =
    match n with
    | Even -> "Even"
    | Odd -> "Odd"

let main () =
    printfn "Pair (0,0): %s" (describePair (0, 0))
    printfn "Pair (0,5): %s" (describePair (0, 5))
    printfn "Greet Alice 25: %s" (greetPerson { Name = "Alice"; Age = 25 })
    printfn "Area Circle 5: %.2f" (area (Circle 5.0))
    printfn "Area Rectangle 4x6: %.2f" (area (Rectangle (4.0, 6.0)))
    printfn "List []: %s" (describeList [])
    printfn "List [5]: %s" (describeList [5])
    printfn "List [1;2;3]: %s" (describeList [1;2;3])
    printfn "Number 4: %s" (describeNumber 4)
