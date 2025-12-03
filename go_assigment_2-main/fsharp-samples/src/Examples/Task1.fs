module Task1

// F# Syntax & Basics
// F# is a functional-first language on .NET, emphasizing immutability and type inference.
// Unlike C# or Java, F# uses indentation for blocks, has no semicolons, and prefers functions over statements.

// Data types: F# infers types, but you can annotate them.
// Primitive types: int, float, bool, string, char, etc.
// Unlike traditional languages, F# has units of measure for type safety.

let integer = 42          // int
let floating = 3.14       // float
let boolean = true        // bool
let text = "Hello, F#"    // string
let character = 'A'       // char

// Variables: Use 'let' for immutable bindings. 'mutable' for mutable, but discouraged.
// Difference: In C#, variables are mutable by default; in F#, immutable by default.

let immutableValue = 10
let mutable mutableValue = 20
mutableValue <- 30  // Mutation allowed but not preferred

// Operators: Standard arithmetic, comparison, logical.
// F# uses = for equality (not ==), and <> for inequality.
// No ++ or --; use +1 or -1.

let sum = 5 + 3
let product = 5 * 3
let isEqual = 5 = 5      // true
let isNotEqual = 5 <> 3  // true
let logicalAnd = true && false  // false
let logicalOr = true || false   // true

// Functions are first-class; defined with 'let'.
// No return keyword; last expression is return value.

let add x y = x + y

// Tuples: Immutable pairs or groups.
// Unlike arrays in C#, tuples are fixed-size and type-safe.

let pair = (1, "one")
let triple = (1, 2, 3)

// Lists: Immutable linked lists.
// Unlike arrays, lists are immutable; use :: for prepend, @ for concat.

let numbers = [1; 2; 3; 4; 5]
let moreNumbers = 0 :: numbers  // [0; 1; 2; 3; 4; 5]

// Arrays: Mutable, but F# prefers lists.
// Use [| |] syntax.

let array = [|1; 2; 3|]

// Records: Immutable structs.
// Like classes but immutable and with structural equality.

type Person = { Name: string; Age: int }
let person = { Name = "Alice"; Age = 30 }

// Discriminated Unions: Sum types.
// Powerful for modeling choices; no direct equivalent in many OOP languages.

type Shape =
    | Circle of radius: float
    | Rectangle of width: float * height: float

let circle = Circle 5.0
let rect = Rectangle (4.0, 6.0)

// Units of measure: Type-safe units.
// Prevents mixing incompatible units.

[<Measure>] type m  // meters
[<Measure>] type s  // seconds

let distance: float<m> = 100.0<m>
let time: float<s> = 10.0<s>
let speed = distance / time  // float<m/s>

// Printing
let main () =
    printfn "Integer: %d" integer
    printfn "Sum: %d" (add 2 3)
    printfn "Person: %A" person