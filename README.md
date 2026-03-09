# cslox

A C# port of **jlox** from Robert Nystrom's [Crafting Interpreters](https://craftinginterpreters.com/).

Rather than copy-pasting the original Java, this project re-implements the tree-walk interpreter in idiomatic C#, following along with the book chapter by chapter.

## Requirements

- .NET 10 SDK

## Usage

```bash
# Run a script
dotnet run --project cslox -- path/to/script.lox

# Start the REPL
dotnet run --project cslox
```

## Project structure

| Project | Description |
|---|---|
| `cslox` | The interpreter — scanner, parser, AST, and tree-walk evaluator |
| `AstGenerator` | Code generator for expression AST classes (mirrors the book's `GenerateAst` tool) |

## Progress

Currently through **Chapter 7 — Evaluating Expressions**: scanning, parsing, and evaluating expressions with a tree-walk interpreter.

---

*This README was generated with [Claude Code](https://claude.com/claude-code).*
