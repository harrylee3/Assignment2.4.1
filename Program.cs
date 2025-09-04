// Write a program in C# Sharp to find the sum of all array elements.

int sum = 0;
int elements;
int[] array;

Console.Write("Enter the number of elements in the array: ");

// Validate input for number of elements
while (!int.TryParse(Console.ReadLine(), out elements) || elements <= 0)
{
    Console.WriteLine("Please enter a positive integer for the number of elements in the array!.");
    Console.Write("Enter the number of elements in the array: ");
}

array = new int[elements];

for (int i = 0; i < elements; i++)
{
    // Validate input for each array element
    Console.Write($"Enter element {i}: ");
    if (!int.TryParse(Console.ReadLine(), out array[i]))
    {
        Console.WriteLine("Please enter a valid number!");
        i--; // Decrement i to repeat this iteration
    }
    else
    {
        sum += array[i];
    }
}

Console.WriteLine($"The sum of all array elements is: {sum}.");


