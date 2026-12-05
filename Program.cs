// string path = "notes.txt";
// string text = "Моя первая программа для работы с файлами.";

// File.WriteAllText(path,text);
// Console.WriteLine("Данные записаны в файл.");

// string path = "notes.txt";

// string text = File.ReadAllText(path);

// Console.WriteLine("Содержимое файла:");
// Console.WriteLine(text);
// Console.WriteLine($"Количество символов: {text.Length}");

// string path = "notes.txt";
// string newNote = "Выполнена практическая работа № 26 ";
// File.AppendAllText(
//     path,
//     newNote + Environment.NewLine
// );
// Console.WriteLine("Запись добавлена.");

// string path = "students.txt";

// string[] students =
// {
//     "Анна",
//     "Иван",
//     "Олег",
//     "Мария"
// };

// File.WriteAllLines(path, students);

// Console.WriteLine("Список сохранён.");

// string path = "products.txt";

// string[] products =
// {
//     "Хлеб",
//     "Молоко",
//     "Сыр",
//     "Яблоки",
//     "Вода"
// };

// File.WriteAllLines(path, products);

// Console.WriteLine("Список продуктов сохранен в файл.");

// string path = "students.txt";
// string[] students = File.ReadAllLines(path);
// Console.WriteLine($"Количество записей: {students.Length}");
// for (int i = 0; i < students.Length; i++)
// {
//     Console.WriteLine($"{i + 1}. {students[i]}");
// }

// string path = "report.txt";
// if (File.Exists(path)){
//     string text = File.ReadAllText(path);
//     Console.WriteLine("Файл найден.");
//      Console.WriteLine(text);
// }
// else{
//     Console.WriteLine("Файл не найден.");
// }

// string path = "missing.txt";
// try{
//     string text = File.ReadAllText(path);
//     Console.WriteLine("Содержимое файла:");
//     Console.WriteLine(text);
// }
// catch(FileNotFoundException){
//     Console.WriteLine("Ошибка: файл не найден.");
// }
// catch (IOException){
//     Console.WriteLine("Ошибка при чтении файла.");
// }

// string path = "students.txt";
// try{
//     string text = File.ReadAllText(path);
//     Console.WriteLine("Содержимое файла:");
//     Console.WriteLine(text);
// }
// catch(FileNotFoundException){
//     Console.WriteLine("Ошибка: файл не найден.");
// }
// catch (IOException){
//     Console.WriteLine("Ошибка при чтении файла.");
// }

// string path = "journal.txt";
// Console.Write("Введите заметку: ");
// string note = Console.ReadLine() ?? "";
// if (string.IsNullOrWhiteSpace(note)){
//     Console.WriteLine("Заметка не введена.");
//     return;
// }
// File.AppendAllText(
//     path,
//     note + Environment.NewLine
// );
// Console.WriteLine("Заметка сохранена.");
// Console.WriteLine($"Количество символов в заметке: {note.Length}");
// Console.WriteLine();
// Console.WriteLine("Все заметки:");
// string content = File.ReadAllText(path);
// Console.WriteLine(content);

// Console.WriteLine("задача Б");
// string path = "shopping.txt";
// string[] products =
// {
//     "Хлеб",
//     "Молоко",
//     "Сыр",
//     "Яблоки"
// };
// File.WriteAllLines(path, products);
// string content = File.ReadAllText(path);
// Console.WriteLine("Список покупок:");
// Console.WriteLine(content);

// Console.WriteLine("Вариант 8");

// string path = "notes.txt";
// string startText = "Привет" + Environment.NewLine;
// File.WriteAllText(path, startText);

// string note1 = "Как дела?";
// string note2 = "Что делаешь?";
        
// File.AppendAllText(path, note1 + Environment.NewLine);
// File.AppendAllText(path, note2 + Environment.NewLine);

// string content = File.ReadAllText(path);
// Console.WriteLine(content);