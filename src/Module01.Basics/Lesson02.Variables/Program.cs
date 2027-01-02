string playerName = "Posibos";
int score = 100;
float speed = 3.5f;
bool isAlive = true;

Console.WriteLine($"Имя игрока: {playerName}");
Console.WriteLine($"Очки: {score}");
Console.WriteLine($"Скорость: {speed}");
Console.WriteLine($"Жизнь: {isAlive}");

score += score;
Console.WriteLine($"Очки: {score}");
