string[] words = {"яблоко", "банан", "зебра", "автомобиль", "мотоцикл", "голубика", "нарцисс", "харуто", "кровля", "небоскрёб"};

Console.WriteLine("Добро пожаловать в игру Мемори!");
Console.WriteLine("В данной игре вам нужно запомнить слова, которые появятся на экране, после чего ввести их в правильном порядке.");
Console.Write("Сколько слов вы хотите запомнить? (1-10): ");

int wordsNumber;
while (!int.TryParse(Console.ReadLine(), out wordsNumber) || wordsNumber > words.Length || wordsNumber < 1)
{
    Console.WriteLine("Введите число от 1 до 10!");
}

Random random = new Random();

for (int i = words.Length - 1; i > 0; i--)
{
    int j = random.Next(0, i + 1);

    string temp = words[i];
    words[i] = words[j];
    words[j] = temp;
}

string[] choosedWords = new string[wordsNumber];

Array.Copy(words, choosedWords, wordsNumber);

Console.WriteLine("Приготовтесь! Слова появятся на экране через 3 секунды...");
Thread.Sleep(3000);

foreach (string word in choosedWords)
    {
        Console.WriteLine(word);
        Thread.Sleep(1000);
    }

Thread.Sleep(600);
Console.Clear();

Console.WriteLine("Теперь напишите слова в том порядке, в котором они были выведены");

string?[] inputedWords = new string[wordsNumber];

int rightWordsCount = 0;

for (int i = 0; i < wordsNumber; i++)
{
    Console.Write($"Слово {i + 1}: ");
    inputedWords[i] = Console.ReadLine();
}

for (int i = 0; i < inputedWords.Length; i++)
{
    if (inputedWords[i] == choosedWords[i])
    {
        rightWordsCount++;
    }
}

Console.WriteLine($"Вы правильно вспомнили {rightWordsCount} из {wordsNumber} слов");

int score = rightWordsCount * 10;
Console.WriteLine($"Ваш счёт: {score} очков!");

if (score > 9 & score < 21)
{
    Console.WriteLine("Ваш результат неплох, но можно лучше");
}
else if (score > 29 & score < 41)
{
    Console.WriteLine("Ваш результат неплох, но всё же ниже среднего");
}
else if (score > 49 & score < 71)
{
    Console.WriteLine("Ваша память лучше чем у среднестатистического человека. Продолжайте в том же духе!");
}
else
{
    Console.WriteLine("Ваш результат безупречен. Продолжайте тренировать память, это точно ваша стезя!");
}