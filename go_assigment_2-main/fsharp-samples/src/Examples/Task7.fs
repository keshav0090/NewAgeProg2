module Task7

open System

type IShape =
    abstract Area : unit -> float
    abstract Perimeter : unit -> float

type Circle(radius: float) =
    member this.Radius = radius
    interface IShape with
        member this.Area() = Math.PI * radius * radius
        member this.Perimeter() = 2.0 * Math.PI * radius

type Animal(name: string) =
    member this.Name = name
    abstract Speak : unit -> string
    default this.Speak() = "Unknown sound"

type Dog(name: string) =
    inherit Animal(name)
    override this.Speak() = "Woof!"

let createRectangle width height =
    { new IShape with
        member this.Area() = width * height
        member this.Perimeter() = 2.0 * (width + height) }

open System.Collections.Generic

let list = List<int>()
list.Add(1)
list.Add(2)
printfn "List: %A" list

let main () =
    let circle = Circle(5.0)
    printfn "Circle area: %.2f" ((circle :> IShape).Area())
    printfn "Circle perimeter: %.2f" ((circle :> IShape).Perimeter())

    let dog = Dog("Buddy")
    printfn "%s says: %s" dog.Name (dog.Speak())

    let rect = createRectangle 4.0 6.0
    printfn "Rectangle area: %.2f" (rect.Area())
    printfn "Rectangle perimeter: %.2f" (rect.Perimeter())
