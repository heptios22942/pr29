using System.Text;
using Microsoft.VisualBasic.FileIO;
class Program
{
   static void Main()
   {
        string path = "students.csv";
        using (FileStream file = new FileStream(path, FileMode.Create))
        using (StreamWriter writer = new StreamWriter(file, Encoding.UTF8))
        {
            writer.WriteLine("Иванов Иван,18,П - 21");
            writer.WriteLine("Петров Петр,19,П - 22");
            writer.WriteLine("Сидорова Анна,18,П - 21");
        }
        Console.WriteLine("Файл students.csv успешно создан!");

        using (StreamReader fs = new StreamReader("students.csv"))
        {
            string line;
            while ((line = fs.ReadLine()) != null)
            {
                line.Split(",");
               string[] parts = line.Split(',');
                Console.WriteLine($"Имя: {parts[0]}, Возраст: {parts[1]}, Группа: {parts[2]}");
            }
        }
        Console.WriteLine("Напишите Имя,Возраст,Группа через запятую по порядку как тут указаны поля");
        string r = Console.ReadLine();
        using (StreamWriter writer = new StreamWriter(path))
        {
            writer.WriteLine(r);
        }
        Console.WriteLine();
        Console.WriteLine("Нппишите группу (П-21)");
        string gruppa = Console.ReadLine();
        using (StreamReader fs = new StreamReader("students.csv"))
        {
            string
                line;
            while ((line = fs.ReadLine()) != null)
            {
                line.Split(",");
                string[] parts = line.Split(',');
                if (parts[2] == gruppa)
                {
                    Console.WriteLine($"Имя: {parts[0]}, Возраст: {parts[1]}, Группа: {parts[2]}");
                }
               ;
            }
        }

    }
}

