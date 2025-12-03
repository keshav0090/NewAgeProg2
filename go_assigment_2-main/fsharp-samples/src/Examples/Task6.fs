module Task6

open System
open System.Threading.Tasks

// Async workflow
let asyncTask (delay: int) msg =
    async {
        do! Async.Sleep delay
        return sprintf "%s after %d ms" msg delay
    }

let runAsyncExample () =
    async {
        let! result1 = asyncTask 1000 "Task 1"
        let! result2 = asyncTask 500 "Task 2"
        printfn "%s" result1
        printfn "%s" result2
    } |> Async.RunSynchronously

let parallelExample () =
    let tasks = [|
        Task.Run(fun () -> printfn "Parallel task 1"; 1) :> Task
        Task.Run(fun () -> printfn "Parallel task 2"; 2) :> Task
        Task.Run(fun () -> printfn "Parallel task 3"; 3) :> Task
    |]
    Task.WaitAll(tasks)
    printfn "All parallel tasks done"

let asyncParallelExample () =
    let asyncTasks = [
        asyncTask 1000 "Async 1"
        asyncTask 1500 "Async 2"
    ]
    async {
        let! results = Async.Parallel asyncTasks
        for result in results do
            printfn "%s" result
    } |> Async.RunSynchronously

let main () =
    printfn "Running async example..."
    runAsyncExample ()
    printfn "Running parallel example..."
    parallelExample ()
    printfn "Running async parallel example..."
    asyncParallelExample ()
