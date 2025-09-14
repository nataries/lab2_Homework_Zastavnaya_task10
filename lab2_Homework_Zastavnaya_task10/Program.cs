namespace Program
{
    internal class Program
    {
        static int health = 100; //объявление переменной
        static void Main(string[] args)
        {
            Console.WriteLine($"Здоровье персонажа: {health}");
            TakeDamage(30); //создание метода с аргументом 30
        }
        static void TakeDamage(int damage) //обращение к методу и вызов параметра со значением 30
        {
            health -= damage; //уменьшение здоровья
            Console.WriteLine($"Персонаж получил {damage} урона. Текущее здоровье: {health}.");
        }
    }
}
