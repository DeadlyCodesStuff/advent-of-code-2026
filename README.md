# Advent of Code 2026

My solutions to [Advent of Code 2026](https://adventofcode.com/2026), written in C#.

I'm using this event to build my C# proficiency and to practice testing:
each puzzle's logic is split into small functions, and every one of them
has its own xUnit tests based on the puzzle examples.

## Running

Each day is its own project with a matching test project:

    cd AOC_puzzle_1
    dotnet run

To run every test across all days, from the repository root:

    dotnet test

Puzzle inputs aren't included, since Advent of Code asks that they not be shared.
To run a solution, place your own input in that day's folder as `input.txt`.

## What's next

Once I've finished this year, I plan to work through Advent of Code 2025,
probably in Python. This event has been a lot of fun and I'm looking forward to more.
