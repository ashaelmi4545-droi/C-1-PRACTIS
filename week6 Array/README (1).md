# Chapter 6: Arrays and Lists

## Course
Starting Out With Visual C# – Sixth Edition

## Chapter Overview
This chapter explains how to store, access, process, sort, and search groups of data using Arrays and Lists in C#.

## 1. Value Types and Reference Types

### Value Types
- Store actual data directly.
- Each variable has its own copy.
- Changing one variable does not affect another.

Example:
```csharp
int x = 10;
int y = x;

y = 20;

Console.WriteLine(x); // 10
Console.WriteLine(y); // 20
```

### Reference Types
- Store a reference to an object.
- Variables can refer to the same object.
- Changes to the shared object can be seen through both references.

Example:
```csharp
Random rand = new Random();
```

## 2. Array Basics

An array stores multiple items of the same data type in one variable.

### Declaring and Creating an Array
```csharp
int[] numbers = new int[5];
```

### Initializing an Array
```csharp
int[] numbers = { 10, 20, 30, 40, 50 };
```

### Accessing Array Elements
```csharp
Console.WriteLine(numbers[0]);
Console.WriteLine(numbers[2]);
```

**Important:** Array indexes start from 0.

### Using a For Loop
```csharp
int[] numbers = { 10, 20, 30, 40, 50 };

for (int i = 0; i < numbers.Length; i++)
{
    Console.WriteLine(numbers[i]);
}
```

### Using Foreach
```csharp
foreach (int number in numbers)
{
    Console.WriteLine(number);
}
```

## 3. Working with Files and Arrays

Arrays can be used with files to store and retrieve data.

- Write array contents to a file.
- Read values from a file.
- Store retrieved values in an array.

## 4. Passing Arrays as Arguments to Methods

An entire array can be passed to a method as one argument.

Example:
```csharp
static void DisplayArray(int[] numbers)
{
    foreach (int number in numbers)
    {
        Console.WriteLine(number);
    }
}
```

## 5. Finding the Highest and Lowest Values

### Highest Value
```csharp
int[] numbers = { 10, 50, 20, 80, 30 };

int max = numbers[0];

for (int i = 1; i < numbers.Length; i++)
{
    if (numbers[i] > max)
    {
        max = numbers[i];
    }
}

Console.WriteLine("Highest: " + max);
```

### Lowest Value
```csharp
int min = numbers[0];

for (int i = 1; i < numbers.Length; i++)
{
    if (numbers[i] < min)
    {
        min = numbers[i];
    }
}

Console.WriteLine("Lowest: " + min);
```

## 6. Sorting and Searching Arrays

### Selection Sort
Selection sort works by:
1. Finding the smallest value.
2. Moving it to the correct position.
3. Repeating the process until all elements are sorted.

### Binary Search
Binary search searches for a value by repeatedly dividing a sorted array into smaller sections.

**Note:** Binary search requires sorted data.

## 7. Two-Dimensional Arrays

A two-dimensional array stores data in rows and columns.

Example:
```csharp
int[,] scores =
{
    { 71, 67, 45 },
    { 54, 87, 90 },
    { 80, 75, 39 }
};
```

### Accessing Elements
```csharp
Console.WriteLine(scores[0, 0]);
```

### Using Nested Loops
```csharp
for (int row = 0; row < scores.GetLength(0); row++)
{
    for (int col = 0; col < scores.GetLength(1); col++)
    {
        Console.Write(scores[row, col] + " ");
    }

    Console.WriteLine();
}
```

## 8. Jagged Arrays

A jagged array is an array of arrays. Each row can have a different length.

Example:
```csharp
int[][] numbers = new int[3][];

numbers[0] = new int[] { 10, 20 };
numbers[1] = new int[] { 30, 40, 50 };
numbers[2] = new int[] { 60 };
```

## 9. List Collection

A List is similar to an array, but its size can change automatically.

### Creating a List
```csharp
List<int> numbers = new List<int>();
```

### Adding Items
```csharp
numbers.Add(10);
numbers.Add(20);
numbers.Add(30);
```

### Inserting Items
```csharp
numbers.Insert(1, 15);
```

### Removing Items
```csharp
numbers.Remove(20);
numbers.RemoveAt(0);
```

### Count Property
```csharp
Console.WriteLine(numbers.Count);
```

## 10. ImageList Control

The ImageList control stores multiple images in a Windows Forms application.

Important guidelines:
- All images should have the same size.
- Images should not exceed 256 × 256 pixels.
- All images should use the same file format.

The ImageList control can be used with a PictureBox to display images.

## Key Concepts

| Concept | Meaning |
|---|---|
| Array | Stores multiple values of the same type |
| Index | Position of an array element |
| Length | Number of elements in an array |
| Foreach | Processes array elements |
| 2D Array | Stores data in rows and columns |
| Jagged Array | Array containing arrays of different lengths |
| List | Dynamic collection of items |
| Add() | Adds an item |
| Insert() | Inserts an item at an index |
| Remove() | Removes an item by value |
| RemoveAt() | Removes an item by index |
| Count | Number of items in a List |

## Conclusion

Chapter 7 teaches important C# concepts for managing collections of data. Arrays, Lists, sorting, searching, and multidimensional arrays help programmers organize and process data efficiently.

**Reference:** Starting Out With Visual C#, Sixth Edition, Chapter 7 – Arrays and Lists.
