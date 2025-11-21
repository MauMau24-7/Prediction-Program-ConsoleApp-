
List<double> double_numbers = new List<double>();
List<double> differences = new List<double>();
List<double> ratios = new List<double>();
string sequence;
string[] str_numbers;
double next_number = 0;
double eps = 1e-9;
bool isArithmeticSequence = false;
bool isGeometricSequence = false;
bool isFibonacciSequence = false;


Console.WriteLine("Give me a number sequence");

//Get the number sequence
sequence = Console.ReadLine();

//Split the sequence into each number
str_numbers = sequence.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);

//Convert every number to int and add them to double_numbers
foreach (string str in str_numbers)
{
    if (int.TryParse(str, out int temp))
    {
        double_numbers.Add(temp);
    }
}

//Get the difference between each number
for (int i = 0; i <  double_numbers.Count - 1; i++)
{
    differences.Add(double_numbers[i + 1] - double_numbers[i]);
    if (double_numbers[i] != 0) ratios.Add(double_numbers[i + 1] / double_numbers[i]);
    else ratios.Add(double_numbers[i]);

}

//Test arithmetic sequence
foreach (int difference in differences)
{
    isArithmeticSequence = true;
    if (difference != differences[0])
    {
        isArithmeticSequence = false;
        break;
    }
}

//Test geometric sequence
foreach (int ratio in ratios)
{
    isGeometricSequence = true;
    if (Math.Abs(ratio - ratios[0]) > 0.0001)
    {
        isGeometricSequence = false;
        break;
    }
}

//Test fibonacci sequence
if (double_numbers.Count >= 3)
{
    isFibonacciSequence = true;
    for (int i = 2; i < double_numbers.Count; i++)
    {
        if (Math.Abs(double_numbers[i] - (double_numbers[i - 1] + double_numbers[i - 2])) > eps)
        {
            isFibonacciSequence = false;
            break;
        }
    }
}

//Predict the next 5 numbers in the sequence
for (int i = 0; i < 5; i++)
{
    if (isArithmeticSequence)
    {
        next_number = double_numbers[double_numbers.Count - 1] + differences[0];
        double_numbers.Add(next_number);
        Console.WriteLine(Convert.ToString(next_number));
    }
    else if (isGeometricSequence)
    {
        next_number = double_numbers[double_numbers.Count - 1] * ratios[0];
        double_numbers.Add(next_number);
        Console.WriteLine(Convert.ToString(next_number));
    }
    else if (isFibonacciSequence)
    {
        next_number = double_numbers[double_numbers.Count - 1] + double_numbers[double_numbers.Count - 2];
        double_numbers.Add(next_number);
        Console.WriteLine(Convert.ToString(next_number));
    }
    else
    {
        Console.WriteLine("There is no sequence...");
        break;
    }
}

Console.ReadKey();
