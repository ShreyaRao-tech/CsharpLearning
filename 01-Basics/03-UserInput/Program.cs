//Exercise 1 – Name Input

//Accept the user's name using Console.ReadLine() and display a welcome message.
Console.WriteLine("Enter your name: ");
string name = Console.ReadLine();
Console.WriteLine($"Welcome {name}");

//Exercise 2 – Age Input

//Accept age as a string and convert it into an integer using int.Parse().

Console.WriteLine("Enter your age: ");
int age = int.Parse(Console.ReadLine());
Console.WriteLine("You are " + age + " years old.");

//Exercise 3 – Salary Input

//Accept salary and convert it into decimal using decimal.Parse().
Console.WriteLine("Enter your salary :");
double salary = double.Parse(Console.ReadLine());
Console.WriteLine("Your salary is " + salary);

//Exercise 4 – Boolean Input

//Accept whether the user is employed (true or false) and convert it using bool.Parse().

Console.WriteLine("Enter whether you are employed (true or false): ");
bool isEmployed = bool.Parse(Console.ReadLine());
Console.WriteLine("You are employed: " + isEmployed);

//Exercise 5 – Safe Integer Input

//Accept a number using int.TryParse().
//- If valid, display the number.
//- Otherwise, display an error message.

Console.WriteLine("Enter a number: ");
string input = Console.ReadLine();
if (int.TryParse(input, out int number)) 
{
    Console.WriteLine("You entered the number: " + number);
}
else
{
    Console.WriteLine("Invalid input. Please enter a valid integer.");
}


//Exercise 6 – Safe Decimal Input

//Accept a product price using decimal.TryParse().
//- If valid, display the price.
//- Otherwise, display an appropriate error message.

Console.WriteLine("Enter Product price: ");
string priceInput = Console.ReadLine();
if (decimal.TryParse(priceInput, out decimal price))
{
    Console.WriteLine($"The Price is : {price}");
}
else
{
    Console.WriteLine("Invalid input. Please enter a valid decimal number.");
}
   