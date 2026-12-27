# Observer Design Pattern (ObserverDP)

A C# (.NET 10) console application demonstrating the **Observer Design Pattern** using a stock price notification example.

## Overview

The Observer pattern defines a one-to-many dependency between objects so that when one object (the subject) changes state, all of its dependents (observers) are notified automatically.

In this lab:
- **`Stock`** (Subject): Abstract base class holding the stock symbol, price, and a `Change` event. Provides `Attach` and `Detach` methods for observers.
- **`IBM`** (Concrete Subject): Represents IBM stock, inheriting from `Stock`.
- **`IInvestor`** (Observer interface): Defines the `Update` method called when stock price changes.
- **`Investor`** (Concrete Observer): Implements `IInvestor` and prints price update notifications to the console.
- **`ChangeEventArgs`**: Event arguments carrying the updated stock `Symbol` and `Price`.

## Project Structure

```
ObserverDP/
├── ObserverDP.slnx
└── ObserverDP/
    ├── ObserverDP.csproj
    └── Program.cs
```

## How to Run

Prerequisites: [.NET 10 SDK](https://dotnet.microsoft.com/download)

```bash
cd ObserverDP
dotnet run
```

## Example Flow

1. Creates an `IBM` stock with an initial price of `$120.00`.
2. Attaches two investors (`Sorros` and `Berkshire`).
3. Updates the stock price several times — both investors are notified.
4. Detaches `Berkshire`.
5. Updates the price again — only `Sorros` is notified.
