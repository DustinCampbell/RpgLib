# RpgMoney Auto-Balance Feature

## Overview

The `RpgMoney` struct now supports an **auto-balance** feature that automatically manages coin denominations to maintain the smallest number of coins possible. This feature makes the currency system more flexible and realistic by allowing "making change" during transactions.

## Key Features

### 1. Automatic Coin Optimization

When auto-balance is enabled, coins are automatically converted to the optimal denomination breakdown:

```csharp
// Creates: 1 PP, 2 GP, 3 SP, 4 CP (not 0, 0, 0, 1234)
var money = new RpgMoney(0, 0, 0, 1234, autoBalance: true);
```

### 2. Flexible Subtraction Operations

Without auto-balance, subtraction requires exact coin matches:

```csharp
var money = new RpgMoney(5, 0, 0, 0);  // 5 PP, no other coins
money.TrySubtract(CoinValue.GP(1), out var result);  // FAILS - no gold to subtract
```

With auto-balance, the system can "make change":

```csharp
var money = new RpgMoney(5, 0, 0, 0, autoBalance: true);  // 5 PP
money.TrySubtract(CoinValue.GP(1), out var result);  // SUCCESS!
// Result: 4 PP, 9 GP (made change from platinum)
```

### 3. Maintained Through Operations

The auto-balance setting is preserved through arithmetic operations:

```csharp
var purse = new RpgMoney(10, 0, 0, 0, autoBalance: true);
var loot = new RpgMoney(0, 0, 50, 0);  // 50 SP

var result = purse + loot;  // Still auto-balanced
// Result: 10 PP, 5 GP (50 SP was converted)
```

## API Changes

### New Constructor

```csharp
public RpgMoney(int pp, int gp, int sp, int cp, bool autoBalance)
```

- `autoBalance`: When `true`, automatically maintains the minimum number of coins

### New Property

```csharp
public bool AutoBalance { get; }
```

- Returns whether this instance uses auto-balancing

### New Method

```csharp
public RpgMoney Balance()
```

- Manually converts any `RpgMoney` to use the minimum number of coins
- Returns a new instance with optimized coin distribution

### Enhanced TrySubtract Behavior

When `AutoBalance` is `true`:
- Subtraction operations compare total values (in CP) instead of individual coin counts
- Automatically converts higher denominations to lower ones as needed
- Still returns `false` if there are insufficient total funds

When `AutoBalance` is `false`:
- Original behavior: requires exact coin matches
- Backward compatible with existing code

## Use Cases

### 1. NPC Shop Transactions

```csharp
// Player has a platinum piece and wants to buy something for 3 GP
var playerMoney = new RpgMoney(1, 0, 0, 0, autoBalance: true);
var itemCost = new RpgMoney(0, 3, 0, 0);

if (playerMoney.TrySubtract(itemCost, out var remaining))
{
    // Success! Player receives: 0 PP, 7 GP (change from the PP)
    Console.WriteLine($"Purchase successful. Change: {remaining}");
}
```

### 2. Treasure Hoards

```csharp
// Found treasure with lots of copper
var treasure = new RpgMoney(0, 0, 0, 5847, autoBalance: true);
// Automatically becomes: 5 PP, 8 GP, 4 SP, 7 CP
```

### 3. Currency Conversion

```csharp
// Convert mixed coins to optimal breakdown
var mixedCoins = new RpgMoney(2, 15, 37, 123);
var optimized = mixedCoins.Balance();
// Result: 3 PP, 8 GP, 9 SP, 3 CP
```

## Conversion Table

| Denomination | Value in CP |
|--------------|-------------|
| 1 PP         | 1,000 CP    |
| 1 GP         | 100 CP      |
| 1 SP         | 10 CP       |
| 1 CP         | 1 CP        |

## Backward Compatibility

The feature is **fully backward compatible**:

- Default constructor behavior unchanged: `new RpgMoney(pp, gp, sp, cp)` defaults to `autoBalance: false`
- Existing code continues to work without modifications
- All existing unit tests pass without changes
- Only new code that explicitly uses `autoBalance: true` gets the new behavior

## Performance Considerations

Auto-balancing operations involve:
1. Converting all coins to copper pieces (4 multiplications + 3 additions)
2. Calculating optimal breakdown (4 divisions + modulo operations)

These are simple integer operations and have negligible performance impact for typical game scenarios.

## Examples

### Example 1: Making Change

```csharp
var purse = new RpgMoney(5, 0, 0, 0, autoBalance: true);  // 5 PP = 5,000 CP

// Buy item worth 1 GP, 5 SP, 7 CP (157 CP)
var cost = new RpgMoney(0, 1, 5, 7);

if (purse.TrySubtract(cost, out var remaining))
{
    // remaining = 4 PP, 8 GP, 4 SP, 3 CP (4,843 CP)
    Console.WriteLine($"Remaining money: {remaining}");
}
```

### Example 2: Accumulating Coins

```csharp
var wallet = new RpgMoney(0, 0, 0, 0, autoBalance: true);

// Collect loot over time
wallet += CoinValue.GP(15);   // Becomes: 0 PP, 15 GP
wallet += CoinValue.SP(250);  // Becomes: 2 PP, 7 GP, 5 SP
wallet += CoinValue.CP(1000); // Becomes: 3 PP, 7 GP, 5 SP

Console.WriteLine($"Total wealth: {wallet}");
```

### Example 3: Manual Balancing

```csharp
// Without auto-balance
var unbalanced = new RpgMoney(0, 0, 0, 5000);  // 5000 copper pieces

// Manually optimize
var balanced = unbalanced.Balance();  // 5 PP

Console.WriteLine($"Unbalanced: {unbalanced}");  // "5,000 cp"
Console.WriteLine($"Balanced: {balanced}");       // "5 pp"
```

## Testing

Comprehensive unit tests have been added to `RpgMoneyTests.cs` covering:
- Auto-balance construction and initialization
- Making change during subtraction
- Preservation of auto-balance flag through operations
- Edge cases (zero values, large amounts, insufficient funds)
- Integration with existing arithmetic operators

All existing tests continue to pass, ensuring backward compatibility.
