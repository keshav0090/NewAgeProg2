module Task9

open System
open System.Linq

type Person = { Name: string; Age: int; City: string }

let people = [
    { Name = "Alice"; Age = 30; City = "NYC" }
    { Name = "Bob"; Age = 25; City = "LA" }
    { Name = "Charlie"; Age = 35; City = "NYC" }
    { Name = "Diana"; Age = 28; City = "Chicago" }
]

let adults =
    people |> List.filter (fun p -> p.Age >= 30)

let byCity =
    people
    |> Seq.groupBy (fun p -> p.City)
    |> Seq.map (fun (city, persons) -> city, Seq.length persons)
    |> Seq.toList

let pairs =
    [ for p1 in people do
        for p2 in people do
            if p1.City = p2.City && p1.Name <> p2.Name then
                yield (p1.Name, p2.Name, p1.City)
    ]

let averageAge =
    people |> Seq.averageBy (fun p -> float p.Age)

let main () =
    printfn "Adults: %A" adults
    printfn "By city: %A" byCity
    printfn "Pairs in same city: %A" pairs
    printfn "Average age: %.2f" averageAge
