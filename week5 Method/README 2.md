# Chapter 5 – Modularizing Your Code with Methods

## Overview
This chapter explains how to organize a C# program into smaller, manageable parts called **methods**. This approach is known as **modularization** or **divide and conquer**.

## Learning Topics
1. Introduction to methods
2. `void` methods
3. Passing arguments to methods
4. Passing arguments by reference (`ref`)
5. Output parameters (`out`)
6. Value-returning methods

## Key Concepts

### 1. Methods
A method is a named block of code that performs a particular task. Methods help make programs easier to read, test, reuse, and maintain.

There are two main types in this chapter:
- **Void method:** performs statements and does not return a value.
- **Value-returning method:** sends a value back to the statement that called it.

### 2. Method Definition
A method definition contains a header and a body. Example:

```csharp
private void DisplayMessage()
{
    MessageBox.Show("Hello");
}
```

- `private` – access modifier.
- `void` – return type; no value is returned.
- `DisplayMessage` – method name.
- `()` – parameter list.
- `{ }` – method body.

Methods are commonly defined inside a class, such as `Form1` in a Windows Forms application.

### 3. Calling a Method
A method runs when it is called:

```csharp
DisplayMessage();
```

When the method finishes, execution returns to the point after the method call.

### 4. Arguments and Parameters
An **argument** is the data supplied when calling a method. A **parameter** is the variable that receives that data.

```csharp
private void DisplayValue(int value)
{
    MessageBox.Show(value.ToString());
}

DisplayValue(5);
```

For multiple parameters:

```csharp
private void Add(int num1, int num2)
{
    int sum = num1 + num2;
    MessageBox.Show(sum.ToString());
}

Add(10, 20);
```

The argument types must be compatible with the parameter types.

### 5. Named and Default Arguments
Named arguments identify the parameter by name:

```csharp
ShowName(firstName: "Ali", lastName: "Hassan");
```

A default argument provides a value when the caller does not supply one:

```csharp
private void ShowTax(decimal price, decimal taxRate = 0.07m)
{
    decimal tax = price * taxRate;
}
```

### 6. Passing Arguments by Reference: `ref`
A `ref` parameter refers to the original variable. Changes made inside the method can affect the caller's variable.

```csharp
private void SetToZero(ref int number)
{
    number = 0;
}

int myVar = 99;
SetToZero(ref myVar);
```

The `ref` keyword is used in both the method declaration and the method call.

### 7. Output Parameters: `out`
An `out` parameter is used to send a value out of a method. The method must assign a value to it before it finishes.

```csharp
private void SetToZero(out int number)
{
    number = 0;
}

int myVar;
SetToZero(out myVar);
```

### 8. Value-Returning Methods
A value-returning method declares a return type and uses `return` to send a value back.

```csharp
private int Sum(int num1, int num2)
{
    return num1 + num2;
}

int total = Sum(10, 20);
```

The returned value must match the method's declared return type. The chapter also introduces Boolean methods (`bool`) and methods that return strings (`string`).

## Important Terms
- **Modularization:** dividing a program into smaller units.
- **Method header:** identifies access modifier, return type, method name, and parameters.
- **Method body:** statements executed by the method.
- **Argument:** value passed to a method.
- **Parameter:** variable receiving an argument.
- **Return point:** the place where execution continues after a method finishes.
- **`ref`:** passes an argument by reference.
- **`out`:** returns a value through an output parameter.
- **`return`:** sends a value back to the caller.

## Source
Prepared from the uploaded PowerPoint: **Chapter_05_Gaddis_CSharp_6e.pptx**. The presentation labels its lesson sections as 6.1–6.6 even though the uploaded file is named Chapter 05; the original section numbering has been retained.
