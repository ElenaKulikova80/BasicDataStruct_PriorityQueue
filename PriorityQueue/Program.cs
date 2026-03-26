namespace PriorityQueue;

class Program
{
    static void Main()
    {
        // Создаём очередь с приоритетами 0..5
        var pq = new PriorityQueue<string>(maxPriority: 5);

        Console.WriteLine($"Структура: {pq.Name}\n");

        // Добавляем задачи с разными приоритетами
        pq.Enqueue(2, "Написать отчёт");
        pq.Enqueue(0, "Сдача проекта!");      
        pq.Enqueue(1, "Ответить на письмо");
        pq.Enqueue(0, "Поломка сервера!");      
        pq.Enqueue(3, "Запланировать встречу");
        pq.Enqueue(2, "Проверить логи");

        Console.WriteLine($"В очереди: {pq.TotalCount} задач\n");

        // Обрабатываем задачи по приоритету
        Console.WriteLine("Обработка задач:");
        while (!pq.IsEmpty())
        {
            string task = pq.Dequeue();
            Console.WriteLine($"{task}");
        }

        // Попытка извлечь из пустой очереди
        try
        {
            pq.Dequeue();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"\n {ex.Message}");
        }
    }
}