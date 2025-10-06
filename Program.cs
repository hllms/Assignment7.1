namespace Assignment7._1
{
    internal class Program
    {
        static void SelectSortArray(double[] array)
        {
            int arrayLength = array.Length;

            for (int i = 0; i < arrayLength - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < arrayLength; j++)
                       if (array[j] < array[minIndex])
                        minIndex = j;
                double temp = array[minIndex];
                array[minIndex] = array[i];
                array[i] = temp;
            }
            Console.WriteLine(string.Join(", ", array));
        }
        static void Main(string[] args)
        {
            double[] array = { 90.5, 88, 65, 75, 98, 0, };
            SelectSortArray(array);
        }
    }
}
