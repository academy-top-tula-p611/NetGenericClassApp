Random random = new Random();

List<int> numbers = new List<int>();

for (int i = 0; i < 10; i++)
    numbers.Add(random.Next(100));

foreach(int item in numbers)
    Console.Write($"{item} ");
Console.WriteLine();



Array<int> array = new Array<int>(10);
Array<string> names = new Array<string>(10);

class Array<T>
{
    T[] array;
    public int Length { get; private set; }

    public Array(int length = 0)
    {
        Length = length;
        array = new T[length];
    }

    public void Add(T value)
    {
        T[] arrayNew = new T[Length + 1];

        for (int i = 0; i < Length; i++)
            arrayNew[i] = array[i];
        arrayNew[Length] = value;

        Length++;
        array = arrayNew;
    }
}



