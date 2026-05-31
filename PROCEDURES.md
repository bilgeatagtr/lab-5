## LAB 5 PROCEDURES

This document explains how to work on Lab 5 and submit your work. Lab 5 consists of three exercises in `Lab5-Task1`, `Lab5-Task2`, and `Lab5-Task3`.

### Prerequisites
- .NET 8 SDK installed
- Git installed (if using the Git workflow)
- A code editor (VS Code recommended)

## Workflows

### Option A: Clone with Git and work locally
1. Clone your repository and open it in your editor. Run the following commands in your terminal:
```bash
git clone <your-repo-url>
cd <your-repo-folder>
```
2. Run the task from the lab's main folder or inside the task folder. When your terminal is in the lab's main folder, run:
```bash
dotnet run --project Lab5-Task1
dotnet run --project Lab5-Task2
dotnet run --project Lab5-Task3
```
3. **Work by hand first**, then edit the `Program.cs` file:
   - **Read** the instructions at the top of each `Program.cs` file
   - **Create iteration tables on paper** for each loop exercise in all three tasks
   - **Fill in the tuple literals** in the Console.WriteLine statements with your hand-calculated state values
   - **Implement the required loop logic** where indicated in the TODO sections
   - **Run the programs** to verify your hand work matches the computer's output (all equality checks should print "True")
4. Commit and push your changes. When your terminal is in the lab's main folder, run:
```bash
git add Lab5-Task1/Program.cs Lab5-Task2/Program.cs Lab5-Task3/Program.cs
git commit -m "Complete Lab 5 tasks"
git push origin main
```

### Option B: Download ZIP, work locally, then paste into GitHub
1. Download the repository ZIP from the Code menu on GitHub and extract it.
2. Open the folder in your editor.
3. Work by hand first, then edit and run locally. When your terminal is in the lab's main folder, run:
```bash
cd Lab5-Task1
dotnet run
# Create iteration tables on paper for the loop analysis exercises
# Fill in Program.cs with your hand-calculated tuple literals, then run again to verify
cd ../Lab5-Task2
dotnet run
# Create iteration tables on paper for the loop implementation exercises
# Fill in Program.cs with your hand-calculated tuple literals and implement loop logic, then run again to verify
cd ../Lab5-Task3
dotnet run
# Create iteration tables on paper for the loop synthesis exercises
# Fill in Program.cs with your hand-calculated tuple literals and implement loop logic, then run again to verify
```
4. When done, open your repository in the browser. For each `Program.cs` in `Lab5-Task1`, `Lab5-Task2`, and `Lab5-Task3`:
   - Open each file, click the pencil icon, paste your updated code, and commit the changes.


## Running and building
- From a task folder: `dotnet run`
- From the lab's main folder: `dotnet run --project Lab5-Task1`, `dotnet run --project Lab5-Task2`, or `dotnet run --project Lab5-Task3`
- Optional: `dotnet build` to check compilation for all projects (run from the lab's main folder)

## What to edit
- Only edit these files:
  - `Lab5-Task1/Program.cs`
  - `Lab5-Task2/Program.cs`
  - `Lab5-Task3/Program.cs`

## What to submit
- Ensure all three `Program.cs` files are committed and pushed to your repository. Double check by refreshing the repository in your browser and checking that the files are updated.
- Verify on GitHub that your changes are present in `Lab5-Task1`, `Lab5-Task2`, and `Lab5-Task3`.
- Your submitted code should contain the tuple literals that match your hand-calculated state values and complete loop logic implementations.

## Important: Hand Work First
The key to success in this lab is **working by hand first**:

1. **Lab5-Task1 (Loop Analysis)**: Create iteration tables on paper for all exercises, tracing variable values through existing loop structures before verifying with the program
2. **Lab5-Task2 (Loop Implementation)**: Create iteration tables on paper for all exercises, implementing loops from specifications and tracing state changes before coding
3. **Lab5-Task3 (Loop Synthesis)**: Create iteration tables on paper for all exercises, designing loops from scratch with pre/post conditions and tracing execution before coding

The C# programs are your verification tools - you're done when all equality checks print "True", confirming your hand-calculated state values and loop implementations match the program execution.


