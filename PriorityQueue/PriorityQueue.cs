namespace PriorityQueue;

internal class PriorityQueue<T> : Array<SinglayArray<T>>
{
    private int _totalItems = 0; // Общее количество элементов в очереди

    public PriorityQueue(int maxPriority = 10) : base(maxPriority + 1)
    {
        Name = "PriorityQueue (List of Lists)";

        // Инициализируем каждый "бакет" — список для своего приоритета
        for (int i = 0; i <= maxPriority; i++)
        {
            Values[i] = new SinglayArray<T>(4); // начальный размер бакета
        }
    }

    /// Поместить элемент в очередь
    public void Enqueue(int priority, T item)
    {
        if (priority < 0 || priority >= Values.Length)
            throw new ArgumentOutOfRangeException(
                nameof(priority),
                $"Приоритет должен быть в диапазоне [0, {Values.Length - 1}]");

        Values[priority].Add(item);
        _totalItems++;
    }

    /// Извлечь элемент с наивысшим приоритетом
    public T Dequeue()
    {
        // Ищем первый непустой бакет (от приоритета 0 к максимальному)
        for (int priority = 0; priority < Values.Length; priority++)
        {
            if (Values[priority].Count > 0)
            {
                T item = Values[priority].RemoveAt(0); // FIFO: берём первый
                _totalItems--;
                return item;
            }
        }

        throw new InvalidOperationException("Очередь пуста");
    }

    /// Посмотреть элемент с наивысшим приоритетом (без удаления)
    public T Peek()
    {
        for (int priority = 0; priority < Values.Length; priority++)
        {
            if (Values[priority].Count > 0)
            {
                return Values[priority].First();
            }
        }
        throw new InvalidOperationException("Очередь пуста");
    }

    public bool IsEmpty() => _totalItems == 0;

    /// Общее количество элементов в очереди
    public int TotalCount => _totalItems;

    /// Очистить все бакеты
    public void Clear()
    {
        for (int i = 0; i < Values.Length; i++)
        {
            Values[i] = new SinglayArray<T>(4);
        }
        _totalItems = 0;
    }
}
