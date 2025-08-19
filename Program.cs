Console.WriteLine("Привет! Я искуственный интеллект, созданный помочь тебе в разных делах.");

Console.Write("Enter your name: ");
string name_user = Console.ReadLine();
Console.WriteLine($"Hello, {name_user}!");

Console.Write("Enter your age: ");
int age_user = int.Parse(Console.ReadLine());

if (age_user < 18) {
    Console.WriteLine("Ты слишком юн еще!");
}
else if (age_user > 60) {
    Console.WriteLine("Ты слишком стар уже!");
}
else {
    Console.WriteLine("Ты нормальный сейчас!");
}

Console.WriteLine("Чем я могу помочь вам сегодня? Вы берите один из вариантов:\n1. Узнать погоду\n2. Рассказать анекдот\n3. Дать совет\n4. Попрощаться");

Console.Write("Введите номер варианта (1-4): ");

int answer = int.Parse(Console.ReadLine());
Console.WriteLine($"Ответ пользователя: {answer}");

switch (answer) {
    case 1:
        Console.WriteLine("Сегодня солнечная погода!");
        break;
    case 2:
        Console.WriteLine("Анектдот: \n-Дорогой, ты сегодня вынес мусор?\n— Нет, я же работаю удалённо!");
        break;
    case 3:
        Console.WriteLine("Совет дня: Всегда учись и ещё раз учись!");
        break;
    case 4:
        Console.WriteLine("Хорошо! Было приятно пообщаться!");
        break;
    default:
        Console.WriteLine("Ты ввёл не правильно значение!")
        break
}

Console.WriteLine("Спасибо, что работал нашим приложением!")