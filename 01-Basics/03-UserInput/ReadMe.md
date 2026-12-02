User Input in C#

1. Understanding Console.ReadLine()
Console.ReadLine() accepts input from the user and returns it as a string.
Console.WriteLine("Enter your name:");

string name = Console.ReadLine();

Console.WriteLine($"Welcome, {name}!");


Even if the user enters a number, Console.ReadLine() returns a string.

For example, entering 25 gives you "25", not the integer 25.

2. Using Parse()
Parse() converts a string into a specified data type.

Integer parsing

Console.WriteLine("Enter your age:");

string input = Console.ReadLine();

int age = int.Parse(input);

Console.WriteLine($"Your age is {age}");

Important: Parse() behavior
Parse() works when the input is valid.

If the user enters invalid input, it throws an exception.

For example:
int age = int.Parse("twenty");


This throws a FormatException.

3. Using TryParse()
TryParse() attempts to convert a string into another data type without throwing an exception for invalid input.

It returns a Boolean:
- true – conversion succeeded.
- false – conversion failed.
It also provides the converted value through an out parameter.

Syntax
bool success = int.TryParse(input, out int result);

Example
Console.WriteLine("Enter your age:");

string input = Console.ReadLine();

bool isValid = int.TryParse(input, out int age);

Console.WriteLine(isValid);
Console.WriteLine(age);

If the user enters 26:
True
26


If the user enters hello:
False
0


When conversion fails, the out variable receives the default value for that type. For int, that is 0.

4. Parse() vs TryParse()
Feature	Parse()	TryParse()
Purpose	Converts string to a data type	Attempts conversion
Return value	Converted value	Boolean
Invalid input	Throws exception	Returns false
Output value	Directly returned	Provided through out
Best suited for	Input known to be valid	User input that may be invalid

5. Using the Convert class
The Convert class provides methods to convert values from one data type to another.

Common methods:
Method	Result type
Convert.ToInt32()	int
Convert.ToDouble()	double
Convert.ToDecimal()	decimal
Convert.ToBoolean()	bool
Convert.ToString()	string

Example
Console.WriteLine("Enter your age:");

string input = Console.ReadLine();

int age = Convert.ToInt32(input);

Console.WriteLine($"Your age is {age}");


More examples
string salaryInput = "45000.50";
decimal salary = Convert.ToDecimal(salaryInput);

string percentageInput = "85.5";
double percentage = Convert.ToDouble(percentageInput);

string statusInput = "true";
bool isActive = Convert.ToBoolean(statusInput);


Important: What happens with invalid input?
int age = Convert.ToInt32("hello");


This throws a FormatException.

However:
int age = Convert.ToInt32(null);
Console.WriteLine(age);


Output:
0


Convert.ToInt32(null) returns 0, whereas int.Parse(null) throws an exception.

6. Parse vs TryParse vs Convert
Feature	Parse	TryParse	Convert
Purpose	Convert a string	Safely attempt conversion	Convert between supported types
Invalid string	Exception	Returns false	Usually exception
Null input for integer	Exception	Returns false	Returns 0
Return value	Converted value	Boolean	Converted value

When should you use each?
- Parse() – when you expect valid input.
- TryParse() – when accepting potentially invalid user input.
- Convert – when you need conversion methods for different supported data types.

7. Practice exercises


Exercise 1 – Name Input

Accept the user's name using Console.ReadLine() and display a welcome message.

Exercise 2 – Age Input

Accept age as a string and convert it into an integer using int.Parse().

Exercise 3 – Salary Input

Accept salary and convert it into decimal using decimal.Parse().

Exercise 4 – Boolean Input

Accept whether the user is employed (true or false) and convert it using bool.Parse().

Exercise 5 – Safe Integer Input

Accept a number using int.TryParse().
- If valid, display the number.
- Otherwise, display an error message.
- 
Exercise 6 – Safe Decimal Input

Accept a product price using decimal.TryParse().
- If valid, display the price.
- Otherwise, display an appropriate error message.


8. Interview questions
1. What is Console.ReadLine() and what does it return?
2. Why do we need Parse()?
3. What happens when int.Parse() receives invalid input?
4. What is TryParse()?
5. What is the difference between Parse() and TryParse()?
6. What is an out parameter in TryParse()?
7. What value does TryParse() assign to the output variable when conversion fails?
---------------------------------------
1. What is Console.ReadLine() and what does it return?
Console.ReadLine() is used to read input entered by the user through the console.

It returns a string containing the user's input.
string name = Console.ReadLine();


Even if the user enters a number like 25, it is returned as "25" (string).

2. Why do we need Parse()?
Parse() converts a string representation of a value into a specified data type.

For example:
string input = "26";

int age = int.Parse(input);


Here, the string "26" is converted into the integer 26.

3. What happens when int.Parse() receives invalid input?
If int.Parse() receives a string that cannot be converted into an integer, it throws a FormatException.

Example:
int age = int.Parse("hello");


This causes a FormatException.

If the input is null, it throws an ArgumentNullException.

4. What is TryParse()?
TryParse() attempts to convert a string into a specified data type without throwing an exception for invalid input.

It returns:
- true if conversion succeeds.
- false if conversion fails.
Example:
string input = "25";

bool result = int.TryParse(input, out int age);

Console.WriteLine(result); // True
Console.WriteLine(age);    // 25

5. What is the difference between Parse() and TryParse()?
Parse()	TryParse()
Converts a string into a specified type.	Attempts to convert a string into a specified type.
Returns the converted value.	Returns a Boolean value.
Throws an exception for invalid input.	Returns false for invalid input.
Suitable when input is expected to be valid.	Suitable when input may be invalid.


6. What is an out parameter in TryParse()?
An out parameter is used to return a value from a method through a parameter.

In TryParse(), the converted value is assigned to the variable passed through the out parameter.

Example:
string input = "100";

bool success = int.TryParse(input, out int number);


Here:
- success stores whether conversion succeeded.
- number stores the converted integer.
The out variable must be assigned by the called method before it returns.

7. What value does TryParse() assign to the output variable when conversion fails?
When conversion fails, TryParse() assigns the default value of the target data type to the output variable.

Examples:
Data type	Default value
int	0
double	0.0
decimal	0.0
bool	false

8. What is the Convert class in C#?
The Convert class provides methods to convert values from one data type to another.

Examples:
int age = Convert.ToInt32("26");

double percentage = Convert.ToDouble("85.5");

decimal salary = Convert.ToDecimal("45000.50");

bool isActive = Convert.ToBoolean("true");


It is part of the System namespace.

9. What is the difference between Parse(), TryParse() and Convert?
Feature	Parse	TryParse	Convert
Purpose	Convert strings	Safely attempt conversion	Convert supported values
Return	Converted value	Boolean	Converted value
Invalid input	Throws exception	Returns false	Usually throws exception
Null to integer	Throws exception	Returns false	Returns 0

Example:
int a = int.Parse("25");

bool success = int.TryParse("25", out int b);

int c = Convert.ToInt32("25");


All three produce the integer 25 in this example.

10. What is the difference between Convert.ToInt32() and int.Parse()?
- int.Parse() converts a valid numeric string into an integer.
- Convert.ToInt32() can convert supported input types into an integer.
- Convert.ToInt32(null) returns 0.
- int.Parse(null) throws an ArgumentNullException.

Important interview revision
Remember these distinctions:
Expression	Result
int.Parse("25")	25
int.TryParse("25", out int n)	true, n = 25
Convert.ToInt32("25")	25
int.Parse("abc")	FormatException
int.TryParse("abc", out int n)	false, n = 0
Convert.ToInt32(null)	0