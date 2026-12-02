# C# Variables and Data Types

## 1. What is a Variable?

A variable is a named memory location used to store data that can be accessed and modified during program execution.

### Syntax

```csharp
dataType variableName = value;
```

### Example

```csharp
int age = 26;
string name = "Shreya";

Console.WriteLine(name);
Console.WriteLine(age);
```

**Output:**
```text
Shreya
26
```

### Explanation

- `int` – Data type.
- `age` – Variable name.
- `26` – Value assigned to the variable.
- `=` – Assignment operator.

A variable's declared type determines what kind of value it can hold.

---

## 2. Rules for Naming Variables

C# follows certain naming rules:

1. Variable names can contain letters, digits and underscores.
2. A variable name cannot start with a digit.
3. Spaces are not allowed.
4. C# keywords cannot be used as variable names unless escaped.
5. Variable names are case-sensitive.

### Valid names

```csharp
int age = 26;
int studentAge = 25;
int _count = 10;
int number1 = 100;
```

### Invalid names

```csharp
int 1number = 10;       // Cannot start with a digit
int student age = 25;   // Spaces not allowed
int class = 10;         // class is a reserved keyword
```

### Naming convention

C# generally uses camelCase for local variables.

```csharp
string firstName = "Shreya";
int totalMarks = 450;
double accountBalance = 25000.50;
```

---

## 3. Data Types in C#

A data type specifies the kind of value a variable can store.

C# data types are broadly divided into:

1. Value Types
2. Reference Types

### 3.1 Value Types

Value types store their values directly within the variable's storage.

Examples:

| Data Type | Description | Example |
|---|---|---|
| int | Integer numbers | 100 |
| long | Large integer numbers | 9876543210L |
| short | Small integer numbers | 100 |
| byte | 0 to 255 | 255 |
| float | Single-precision decimal | 10.5f |
| double | Double-precision decimal | 25.75 |
| decimal | High-precision decimal | 99.99m |
| char | Single character | 'A' |
| bool | True or false | true |

### Example

```csharp
int age = 26;
long population = 9876543210L;
short marks = 95;
byte percentage = 100;

float temperature = 36.5f;
double salary = 45000.75;
decimal price = 999.99m;

char grade = 'A';
bool isEmployed = true;

Console.WriteLine(age);
Console.WriteLine(salary);
Console.WriteLine(grade);
Console.WriteLine(isEmployed);
```

**Important:**

- Use `f` for float literals.
- Use `m` for decimal literals.
- Use `L` for long literals when needed.
- `double` is the default type for decimal-point numeric literals.
- `decimal` is commonly used for financial calculations where decimal precision matters.

### 3.2 Reference Types

Reference types store references to objects rather than storing the object itself directly in the variable.

Examples:

- string
- object
- arrays
- classes
- interfaces
- delegates

### Example

```csharp
string name = "Shreya";

int[] marks = { 90, 85, 95 };

Console.WriteLine(name);
Console.WriteLine(marks[0]);
```

**Important:** Strings are reference types, but they are immutable. Once a string object is created, its contents cannot be modified.

---

## 4. Difference Between Value Types and Reference Types

| Value Types | Reference Types |
|---|---|
| Store values directly | Store references to objects |
| Examples: int, float, bool | Examples: string, arrays, classes |
| Assignment copies the value | Assignment copies the reference |
| Can be non-nullable by default | Can be null by default |

### Example: Value Type

```csharp
int a = 10;
int b = a;

b = 20;

Console.WriteLine(a);
Console.WriteLine(b);
```

**Output:**
```text
10
20
```

Changing `b` does not affect `a`.

### Example: Reference Type

```csharp
int[] numbers1 = { 10, 20, 30 };

int[] numbers2 = numbers1;

numbers2[0] = 100;

Console.WriteLine(numbers1[0]);
Console.WriteLine(numbers2[0]);
```

**Output:**
```text
100
100
```

Both variables refer to the same array object.

---

## 5. The var Keyword

The `var` keyword allows the compiler to infer a variable's type based on its assigned value.

### Example

```csharp
var age = 26;
var name = "Shreya";
var salary = 45000.50;

Console.WriteLine(age);
Console.WriteLine(name);
Console.WriteLine(salary);
```

The compiler infers:

- age → int
- name → string
- salary → double

### Important points

1. A local variable declared using `var` must be initialized.
2. Its type is determined at compile time.
3. Its type cannot be changed later.
4. `var` is not the same as dynamic.

### Example

```csharp
var age = 26;

age = 27;       // Valid

// age = "Shreya";  // Compilation error
```

---

## 6. The dynamic Keyword

Unlike `var`, the `dynamic` keyword allows the variable's type to be resolved at runtime.

### Example

```csharp
dynamic value = 100;

Console.WriteLine(value);

value = "Hello C#";

Console.WriteLine(value);
```

**Output:**
```text
100
Hello C#
```

### var vs dynamic

| var | dynamic |
|---|---|
| Type inferred at compile time | Type resolved at runtime |
| Cannot change its type | Can hold different types |
| Compile-time type checking | Runtime binding and checking |

---

## 7. Constants (const)

A constant is a variable whose value cannot be changed after declaration.

Use the `const` keyword.

### Example

```csharp
const double Pi = 3.14159;
const int MaxAttempts = 3;

Console.WriteLine(Pi);
Console.WriteLine(MaxAttempts);
```

This is invalid:

```csharp
const int age = 26;

age = 27; // Compilation error
```

### Important points

- A constant must be initialized when declared.
- Its value must be known at compile time.
- Constants are implicitly static.

---

## 8. Nullable Types

Normally, value types such as `int` cannot store null.

Nullable value types allow them to represent the absence of a value.

Use `?` after the data type.

### Example

```csharp
int? age = null;

Console.WriteLine(age);

age = 26;

Console.WriteLine(age);
```

**Output:**
```text

26
```

### Checking for null

```csharp
int? age = null;

if (age.HasValue)
{
    Console.WriteLine(age.Value);
}
else
{
    Console.WriteLine("Age is not provided");
}
```

### Nullable reference types

C# also supports nullable reference type annotations.

```csharp
string? name = null;
string city = "Hyderabad";
```

With nullable reference types enabled, the compiler provides warnings when potentially null values are used unsafely.

---

## 9. Default Values of Data Types

Fields of a class or struct receive default values automatically.

| Data Type | Default Value |
|---|---|
| int | 0 |
| long | 0 |
| float | 0 |
| double | 0 |
| decimal | 0 |
| bool | false |
| char | '\0' |
| string | null |
| object | null |

**Important:** Local variables do not receive automatic default values. They must be definitely assigned before being read.

### Example

```csharp
int number;
number = 10;

Console.WriteLine(number);
```

---

## 10. Checking the Size of Data Types

Use `sizeof` for supported built-in value types.

```csharp
Console.WriteLine(sizeof(int));
Console.WriteLine(sizeof(long));
Console.WriteLine(sizeof(float));
Console.WriteLine(sizeof(double));
Console.WriteLine(sizeof(decimal));
```

**Output:**
```text
4
8
4
8
16
```

These values represent sizes in bytes.

---

# Hands-on Exercises

## Level 1 – Beginner

### Exercise 1: Personal Information

Declare variables for:

- Name
- Age
- City
- Salary
- IsEmployed

Print all the values.

**Expected output:**

```text
Name: Shreya
Age: 26
City: Hyderabad
Salary: 45000.50
Is Employed: True
```

### Exercise 2: Different Data Types

Declare one variable for each of the following:

- int
- long
- float
- double
- decimal
- char
- bool
- string

Print their values and identify their data types.

### Exercise 3: Variable Reassignment

1. Declare an integer variable with value 100.
2. Assign it to another variable.
3. Change the second variable to 200.
4. Print both variables.

Explain why their values are different.

### Exercise 4: Swap Two Variables

Declare:

```csharp
int a = 10;
int b = 20;
```

Swap their values without directly assigning one value over the other.

**Expected output:**

```text
Before swapping:
a = 10
b = 20

After swapping:
a = 20
b = 10
```

## Level 2 – Intermediate

### Exercise 5: Value Type vs Reference Type

Create two examples:

1. Assign one integer variable to another.
2. Assign one integer array to another.

Modify the second variable in each example.

Observe how the original values behave.

Explain the difference.

### Exercise 6: var vs dynamic

Create variables using both `var` and `dynamic`.

- Assign integer values.
- Try assigning string values.
- Observe which assignments compile successfully.
- Explain why.

### Exercise 7: Constants

Create a program to calculate the area of a circle.

Use:

- A constant for PI.
- A variable for radius.
- The formula: Area = PI × Radius × Radius.

### Exercise 8: Nullable Variables

Create nullable variables for:

- Age
- Salary
- Employee ID

Initially assign null values.

Later assign actual values and print them using null checks.

## Level 3 – Interview Challenge

### Exercise 9: Predict the Output

Without executing the program, predict the output.

```csharp
int a = 10;
int b = a;

b = 50;

Console.WriteLine(a);
Console.WriteLine(b);
```

### Exercise 10: Predict the Output

```csharp
int[] arr1 = { 1, 2, 3 };

int[] arr2 = arr1;

arr2[1] = 100;

Console.WriteLine(arr1[1]);
Console.WriteLine(arr2[1]);
```

### Exercise 11: Find the Errors

Identify and correct the compilation errors.

```csharp
int age = "26";

var name;

const double pi;
pi = 3.14;

bool isActive = "true";
```

---

# Interview Questions

1. What is a variable in C#?
2. What are the different data types in C#?
3. What is the difference between value types and reference types?
4. What is the difference between `var` and `dynamic`?
5. What is the difference between `const` and `readonly`?
6. Why is decimal preferred for financial calculations?
7. What are nullable types?
8. What is the default value of an integer?


---

## C# Variables and Data Types – Interview Answers

1. What is a variable in C#?
A variable is a named storage location used to store data that can be accessed and modified during program execution.

Every variable has a data type that determines what kind of values it can store.

Example:
int age = 26;
string name = "Shreya";

Console.WriteLine(age);
Console.WriteLine(name);


Explanation:
- int is the data type.
- age is the variable name.
- 26 is the assigned value.
A variable's value can change during program execution.
int age = 26;
age = 27;


2. What are the different data types in C#?
C# data types are broadly classified into two categories:

1. Value Types

These store their values directly.

Examples:
- int
- float
- double
- decimal
- char
- bool
- struct
- enum
2. Reference Types

These store references to objects.

Examples:
- string
- object
- Arrays
- Classes
- Interfaces
- Delegates
Example:
int age = 26;                  // Value type
string name = "Shreya";        // Reference type
int[] marks = { 80, 90, 95 }; // Reference type


3. What is the difference between Value Types and Reference Types?
Value Types	Reference Types
Store the value directly	Store a reference to an object
Assignment copies the value	Assignment copies the reference
Independent copies after assignment	Both references can point to the same object
Examples: int, bool, char	Examples: string, arrays, classes

Example – Value Type:
int a = 10;
int b = a;

b = 20;

Console.WriteLine(a); // 10
Console.WriteLine(b); // 20


Here, b receives a copy of a. Changing b doesn't affect a.

Example – Reference Type:
int[] arr1 = { 10, 20, 30 };
int[] arr2 = arr1;

arr2[0] = 100;

Console.WriteLine(arr1[0]); // 100
Console.WriteLine(arr2[0]); // 100


Here, both variables reference the same array object. Therefore, modifying the array through one reference is visible through the other.


4. What is the difference between var and dynamic?
Both allow us to declare variables without explicitly specifying their types, but they behave differently.
var	dynamic
Type is inferred at compile time	Member binding and type checking happen at runtime
Type cannot change after declaration	Can hold values of different types
Compile-time type checking	Many errors appear at runtime
Must be initialized during declaration	Can be declared without initialization

Example – var:
var age = 26;

age = 27;         // Valid
// age = "Shreya"; // Compilation error


The compiler identifies age as an integer.

Example – dynamic:
dynamic value = 26;

Console.WriteLine(value);

value = "Shreya";

Console.WriteLine(value);


Output:
26
Shreya


The variable can hold different types of values.


5. What is the difference between const and readonly?
Both are used when we want values that cannot be changed freely, but they differ in initialization and assignment.
const	readonly
Value must be assigned at declaration	Can be assigned at declaration or in a constructor
Value must be known at compile time	Value can be determined at runtime
Implicitly static	Can be instance-level or static
Cannot be changed	Cannot be changed after permitted initialization

Example – const:
const double Pi = 3.14159;


The value must be known at compile time.

Example – readonly:
class Employee
{
    public readonly int EmployeeId;

    public Employee(int id)
    {
        EmployeeId = id;
    }
}


Here, EmployeeId can receive its value through the constructor.


6. Why is decimal preferred for financial calculations?
decimal is preferred for financial calculations because it provides higher decimal precision and represents many base-10 fractional values exactly, unlike binary floating-point types such as float and double.

Example:
double a = 0.1;
double b = 0.2;

Console.WriteLine(a + b);


Output:
0.30000000000000004


Using decimal:
decimal x = 0.1m;
decimal y = 0.2m;

Console.WriteLine(x + y);


Output:
0.3


Why?
- float and double use binary floating-point representation.
- decimal uses base-10 decimal representation.
- Decimal is useful for currency, prices, and financial calculations.

7. What are Nullable Types?
Nullable types allow value-type variables to store either a valid value or null.

By default, value types such as int, double, and bool cannot hold null.

We use the ? symbol to declare nullable value types.

Example:
int age = 26;

// int age = null; // Compilation error

int? employeeAge = null;

Console.WriteLine(employeeAge);


Later, we can assign a value:
employeeAge = 26;

Console.WriteLine(employeeAge);


Checking for null:
int? age = null;

if (age.HasValue)
{
    Console.WriteLine(age.Value);
}
else
{
    Console.WriteLine("Age is not available");
}


Output:
Age is not available


C# also supports nullable reference types:
string? name = null;


This allows the compiler to warn about potentially unsafe null usage when nullable reference types are enabled.
8. What is the default value of an integer?
The default value of an int is 0.

However, there is an important distinction:
- Class and struct fields of type int receive the default value 0.
- Local variables must be explicitly assigned before they are read.
Example – Field:
class Employee
{
    public int age;
}


The age field defaults to 0.

Example – Local variable:
int age;

Console.WriteLine(age); // Compilation error


You must assign a value first:
int age;
age = 26;

Console.WriteLine(age);