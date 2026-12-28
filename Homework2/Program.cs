internal class Program
{
    static void Main(string[] args) 
    {

        Console.WriteLine("Enter the number of students: ");
        int students = int.Parse(Console.ReadLine());

        while (students <= 0) {

            Console.WriteLine("Wrong input enter a valid number");
            students = int.Parse(Console.ReadLine());

        }

        string[] names = new string[students];

        List<int> grades = new List<int> { };

        for (int i = 0; i < names.Length; i++) 
        {
            Console.WriteLine($"Enter name of student number {i+1}: ");
            names[i] = Console.ReadLine();

            Console.WriteLine($"Enter grade of {names[i]}: ");
            grades.Add(int.Parse(Console.ReadLine()));
        }



        int sum = 0;
        foreach (int score in grades) {
            sum += score;
        }

        double average = (double)sum / grades.Count;

        Console.WriteLine($"The average score is {average:F2}");

        int highest = grades[0];

        foreach (int i in grades) {

            if (i > highest) {
                highest = i;
            }

        }

        int bestIndex = grades.IndexOf(highest);

        Console.WriteLine($"{names[bestIndex]} has the highest score of {highest}");

        int lowest = grades[0];

        foreach (int i in grades) {
            if (i < lowest) {
                lowest = i;
            }
        }

        int lowIndex = grades.IndexOf(lowest);

        Console.WriteLine($"{names[lowIndex]} has the lowest score of {lowest}");

        Console.WriteLine("Passed Students: ");
            
        for (int i = 0; i < names.Length; i++) {

            if (grades[i] >= 60) {

                Console.WriteLine($"{names[i]} passed with a score of {grades[i]}");

            }

        }
    
    }
}