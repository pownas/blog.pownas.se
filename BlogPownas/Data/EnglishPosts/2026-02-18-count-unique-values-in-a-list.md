---
title: How many unique values are there in a list?
date: '2026-02-18T00:00:00+00:00'
translationId: 2026-02-18-unika-varden-i-en-lista
tags: ["csharp", "programmering"]
---

To count how many unique values are in a list using LINQ in C#, you can use the `.Distinct()` method.
<!--more-->

## Here's the solution:
A solution using `.Distinct().Count()`.  
The `Distinct()` method filters the list so that all duplicates are removed. Then use `Count()` to see how many remain.
```csharp
using System;
using System.Collections.Generic;
using System.Linq; // Viktigt! Krävs för LINQ

// Exempel 1: Samma ID upprepat
List<string> lista1 = new List<string> { "Id1", "Id1", "Id1" };

int unikaILista1 = lista1.Distinct().Count();
Console.WriteLine($"Lista 1 har {unikaILista1} unikt id."); // Output: 1

// ---------------------------------------------------------

// Exempel 2: Blandade ID:n
List<string> lista2 = new List<string> { "Id1", "Id2", "Id1" };

int unikaILista2 = lista2.Distinct().Count();
Console.WriteLine($"Lista 2 har {unikaILista2} unika id:n."); // Output: 2
```

If you want to perform a check (If statement)
If you want to write logic based on this, for example, "If there's only 1 unique ID, do X, otherwise do Y":
`var antalUnika = lista.Distinct().Count();`

```csharp
if (antalUnika == 1)
{
    Console.WriteLine("Alla värden i listan är likadana (eller listan har bara 1 element).");
}
else if (antalUnika > 1)
{
    Console.WriteLine("Det finns flera olika värden i listan.");
}
``` 

## Important to remember (case sensitivity)
C# distinguishes between uppercase and lowercase by default.  
"Id1" and "id1" count as 2 unique values.  
To ignore case, do this:  
```csharp
// Detta ignorerar om det är "ID1" eller "id1"
int antal = lista.Distinct(StringComparer.OrdinalIgnoreCase).Count();
```

## Group the results
Would you like help grouping them to see exactly which values have duplicates?

Then use GroupBy. It's the best way to sort the list into "piles" based on the value, so you can see how many of each there are.

Here are two common scenarios:
### 1. See how many there are of each ID
This gives you a list of each unique ID and the number of times it occurs.

```csharp
var lista = new List<string> { "Id1", "Id2", "Id1", "Id3", "Id2", "Id1" };

// Gruppera på själva värdet (x => x)
var grupper = lista.GroupBy(x => x)
                   .Select(g => new { 
                       Id = g.Key, 
                       Antal = g.Count() 
                   });

foreach (var grupp in grupper)
{
    Console.WriteLine($"Värde: {grupp.Id}, Antal: {grupp.Antal}");
}

// Output:
// Värde: Id1, Antal: 3
// Värde: Id2, Antal: 2
// Värde: Id3, Antal: 1
``` 

### 2. Find ONLY the duplicates
If you want to filter out the unique values and see only those causing problems (appearing more than once):

```csharp
var dubbletter = lista.GroupBy(x => x)
                      .Where(g => g.Count() > 1) // Filtrera: Bara de med mer än 1
                      .Select(g => g.Key);       // Plocka ut själva ID:t

Console.WriteLine("Dessa ID:n finns det dubbletter av: " + string.Join(", ", dubbletter));

// Output:
// Dessa ID:n finns det dubbletter av: Id1, Id2
```

Brief explanation:  
* `GroupBy(x => x)`: Creates a group for each unique value.  
* `g.Key`: Is the value (e.g. "Id1").  
* `g.Count()`: Is how many times that value appeared in the list.
