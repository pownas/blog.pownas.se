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
using System.Linq; // Important! Required for LINQ

// Example 1: The same ID repeated
List<string> list1 = new List<string> { "Id1", "Id1", "Id1" };

int uniqueInList1 = list1.Distinct().Count();
Console.WriteLine($"List 1 has {uniqueInList1} unique ID."); // Output: 1

// ---------------------------------------------------------

// Example 2: Mixed IDs
List<string> list2 = new List<string> { "Id1", "Id2", "Id1" };

int uniqueInList2 = list2.Distinct().Count();
Console.WriteLine($"List 2 has {uniqueInList2} unique IDs."); // Output: 2
```

If you want to perform a check (If statement)
If you want to write logic based on this, for example, "If there's only 1 unique ID, do X, otherwise do Y":
`var uniqueCount = values.Distinct().Count();`

```csharp
if (uniqueCount == 1)
{
    Console.WriteLine("All values in the list are identical (or the list has only 1 element).");
}
else if (uniqueCount > 1)
{
    Console.WriteLine("There are several different values in the list.");
}
``` 

## Important to remember (case sensitivity)
C# distinguishes between uppercase and lowercase by default.  
"Id1" and "id1" count as 2 unique values.  
To ignore case, do this:  
```csharp
// This ignores whether it is "ID1" or "id1"
int count = values.Distinct(StringComparer.OrdinalIgnoreCase).Count();
```

## Group the results
Would you like help grouping them to see exactly which values have duplicates?

Then use GroupBy. It's the best way to sort the list into "piles" based on the value, so you can see how many of each there are.

Here are two common scenarios:
### 1. See how many there are of each ID
This gives you a list of each unique ID and the number of times it occurs.

```csharp
var values = new List<string> { "Id1", "Id2", "Id1", "Id3", "Id2", "Id1" };

// Group by the value itself (x => x)
var groups = values.GroupBy(x => x)
                   .Select(g => new {
                       Id = g.Key, 
                       Count = g.Count()
                   });

foreach (var group in groups)
{
    Console.WriteLine($"Value: {group.Id}, Count: {group.Count}");
}

// Output:
// Value: Id1, Count: 3
// Value: Id2, Count: 2
// Value: Id3, Count: 1
``` 

### 2. Find ONLY the duplicates
If you want to filter out the unique values and see only those causing problems (appearing more than once):

```csharp
var duplicates = values.GroupBy(x => x)
                      .Where(g => g.Count() > 1) // Filter: only those with more than 1
                      .Select(g => g.Key);       // Select the ID itself

Console.WriteLine("These IDs have duplicates: " + string.Join(", ", duplicates));

// Output:
// These IDs have duplicates: Id1, Id2
```

Brief explanation:  
* `GroupBy(x => x)`: Creates a group for each unique value.  
* `g.Key`: Is the value (e.g. "Id1").  
* `g.Count()`: Is how many times that value appeared in the list.
