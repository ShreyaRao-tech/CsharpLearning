
//Exercise 1: Personal Information

using Microsoft.VisualBasic;

string name = "Shreya";
int age = 26;
string city = "Hyderabad";
double salary = 70000.50;
bool isEmployed = true;
Console.WriteLine($"My name is {name}, I am {age} years old, I stay in {city} ,My salary is {salary} and I am employed: {isEmployed}");

//Exercise 2: Different Data Types
int number = 10;
long bigNumber = 1000000L;
float floatValue = 3.14f;
double doubleValue = 3.14159;
decimal decimalValue = 123.45m;
char character = 'A';
bool isTrue = true;
string text = "Hello, World!";
Console.WriteLine($"Integer: {number}, Long: {bigNumber}, Float: {floatValue}, Double: {doubleValue}, Decimal: {decimalValue}, Char: {character}, Boolean: {isTrue}, String: {text}");

//Exercise 3: Variable Reassignment

//Declare an integer variable with value 100.

//Assign it to another variable.

//Change the second variable to 200.

//Print both variables.

int firstVariable = 100;
int secondVariable = firstVariable;
secondVariable = 200;
Console.WriteLine($"First variable: {firstVariable}");
Console.WriteLine($"Second variable: {secondVariable}");

//Exercise 4: Swap Two Variables

//Declare:

//int a = 10;
//int b = 20;

//Swap their values without directly assigning one value over the other.

int a = 10;
int b = 20;
int temp = a;
a = b;
b = temp;
Console.WriteLine($"After swapping: a = {a}, b = {b}");

//Exercise 5: Value Type vs Reference Type

//Create two examples:

//Assign one integer variable to another.

//Assign one integer array to another.

//Modify the second variable in each example.

//Observe how the original values behave.

//Explain the difference.

int originalValue = 50;
int copiedValue = originalValue;
copiedValue = 100;

int[] originalArray = { 1, 2, 3 };
int[] copiedArray = originalArray;
copiedArray[0] = 10;
Console.WriteLine($"Original Value: {originalValue}, Copied Value: {copiedValue}");
Console.WriteLine($"Original Array: {string.Join(", ", originalArray)}");
Console.WriteLine($"Copied Array: {string.Join(", ", copiedArray)}");


//Exercise 6: var vs dynamic

//Create variables using both var and dynamic.

//Assign integer values.

//Try assigning string values.

//Observe which assignments compile successfully.

//Explain why.

var varVariable = 42; // var infers the type as int
dynamic dynamicVariable = 42; // dynamic allows any type
//varVariable = "Hello"; // This will cause a compile-time error because var infers the type as int
dynamicVariable = "Hello"; // This will compile successfully because dynamic allows any type

//Exercise 7: Constants

//Create a program to calculate the area of a circle.

//Use:

//A constant for PI.

//A variable for radius.

//The formula: Area = PI × Radius × Radius.

const double PI = 3.14159;
int radius = 5;
double area = PI * radius * radius;
Console.WriteLine("Area of the circle: " + area);


//Exercise 8: Nullable Variables

//Create nullable variables for:

//Age

//Salary

//Employee ID

//Initially assign null values.

//Later assign actual values and print them using null checks.

int? nullableAge = null;
double? nullableSalary = null;
int? nullableEmployeeID = null;
nullableAge = 26;
nullableSalary = 70000.50;
nullableEmployeeID = 12345;
Console.WriteLine($"The age is: {nullableAge ?? 0}");
Console.WriteLine($"The salary is: {nullableSalary ?? 0}");
Console.WriteLine($"The employee ID is: {nullableEmployeeID ?? 0}");

