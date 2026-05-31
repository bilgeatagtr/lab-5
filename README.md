## Lab 5: Looping — Program State Tables

Complete the exercises in `Lab5-Task1`, `Lab5-Task2`, and `Lab5-Task3`. Each folder contains a `Program.cs` with clear instructions at the top comment.

### Folder structure
```
Lab-5/
├── Lab5-Task1/
│   ├── Program.cs
│   └── Lab5-Task1.csproj
├── Lab5-Task2/
│   ├── Program.cs
│   └── Lab5-Task2.csproj
├── Lab5-Task3/
│   ├── Program.cs
│   └── Lab5-Task3.csproj

```

### What you will do
You must **work by hand first**, then use the C# program to verify your answers:

1. **Read the instructions** in the `Program.cs` file carefully
2. **Work by hand** to trace program state:
   - Create iteration tables on paper for each loop exercise
   - Track variables, loop conditions, and state changes through each iteration
   - Fill in state values at each checkpoint (BEFORE, INSIDE, AFTER loop)
3. **Edit the `Program.cs` files** to fill in the tuple literals with your hand-calculated state values and implement the required loop logic
4. **Run the programs** to verify your hand work matches the computer's calculations
5. **You are done** when all equality checks print "True"

- Do not add new files. Only edit the `Lab5-Task1/Program.cs`, `Lab5-Task2/Program.cs`, and `Lab5-Task3/Program.cs` files.
- The C# code is for verification only - the learning happens when you trace program state by hand and implement loop logic.

## Choose how you want to work

You can complete the lab in any of the three ways below.

### Option A: Clone with Git and work locally
1. Install the prerequisites: .NET 8 SDK, Git, and a code editor (VS Code recommended).
2. Clone your repository. Run the following commands in your terminal:
```bash
git clone <your-repo-url>
cd <your-repo-folder>
```
3. Open the folder in your editor.
4. Run the exercise and make changes:
   - From inside the task folder. When your terminal is in the lab's main folder, first run:
     ```bash
     cd Lab5-Task1
     dotnet run
     # edit Program.cs, then run again
     cd ../Lab5-Task2
     dotnet run
     # edit Program.cs, then run again
     cd ../Lab5-Task3
     dotnet run
     # edit Program.cs, then run again
     ```
   - Or from the lab's main folder using project targeting:
     ```bash
     dotnet run --project Lab5-Task1
     dotnet run --project Lab5-Task2
     dotnet run --project Lab5-Task3
     ```
5. Save, commit, and push. When your terminal is in the lab's main folder, run:
```bash
git add Lab5-Task1/Program.cs Lab5-Task2/Program.cs Lab5-Task3/Program.cs
git commit -m "Complete Lab 5 tasks"
git push origin main
```

### Option B: Download ZIP, work locally, then paste changes into GitHub
1. On your repository page, click Code > Download ZIP.
2. Extract the ZIP and open the folder in your editor.
3. Run and edit locally. When your terminal is in the lab's main folder, run:
```bash
cd Lab5-Task1
dotnet run
# edit Program.cs, then run again
cd ../Lab5-Task2
dotnet run
# edit Program.cs, then run again
cd ../Lab5-Task3
dotnet run
# edit Program.cs, then run again
```
4. When finished, go back to your repository in the browser.
5. For the task files (`Lab5-Task1/Program.cs`, `Lab5-Task2/Program.cs`, and `Lab5-Task3/Program.cs`):
   - Open each file on GitHub.
   - Click the pencil icon to edit.
   - Paste the contents from your local `Program.cs` files.
   - Add a short commit message and click Commit changes.


- Or from the lab's main folder: `dotnet run --project Lab5-Task1`, `dotnet run --project Lab5-Task2`, or `dotnet run --project Lab5-Task3`
- Optional build step: `dotnet build` (run from the lab's main folder)

## What to submit
- Ensure all three `Program.cs` files are updated and committed to your repository.
- Verify the changes are visible on GitHub under `Lab5-Task1`, `Lab5-Task2`, and `Lab5-Task3`.
- Your submitted code should contain the tuple literals that match your hand-calculated state values and complete loop logic implementations.

## Task Details

### Lab5-Task1: Looping — Program State Tables (Reading and analyzing existing loops)
- **Method**: Trace program state by hand using iteration tables for loop analysis exercises
- **Process**: Work through exercises analyzing existing loop structures, tracking variables through multiple iterations, and understanding loop behavior on paper
- **Verification**: Run the program to confirm your hand-calculated state values match C#'s execution through tuple equality checks at BEFORE/INSIDE/AFTER checkpoints
- **Success**: All equality checks should print "True" when your paper work matches the program's loop execution

### Lab5-Task2: Looping — From Spec to Code (Implementing loops from specifications)
- **Method**: Trace program state by hand using iteration tables for loop implementation exercises
- **Process**: Work through exercises implementing loops from given pre/post conditions, designing loop structure and tracking state changes through iterations
- **Verification**: Run the program to confirm your hand-calculated state values and loop implementations match C#'s execution through tuple equality checks
- **Success**: All equality checks should print "True" when your paper work and code implementations match the program state

### Lab5-Task3: Looping — Synthesis & Debugging (Creating loops from scratch and fixing bugs)
- **Method**: Trace program state by hand using iteration tables for loop synthesis and debugging exercises
- **Process**: Work through exercises creating loops from problem descriptions, authoring pre/post conditions, and debugging faulty loop logic
- **Verification**: Run the program to confirm your hand-calculated state values and loop implementations match C#'s execution through tuple equality checks
- **Success**: All equality checks should print "True" when your paper work and code implementations match the program state







