namespace PriorityQueue;

public class Array<T>
{
    public int Count { get; set; } // текущее количество элементов
    public T[] Values;
    public int realloc { get; set; } = 0; //количество выделенной памяти
    public string Name { get; set; } = "Фиксированный массив";

    public Array(int count = 1)
    {
        Count = 0;
        Values = new T[count];
    }

    virtual public void Add(T item)
    {
        Values[Count] = item;
        Count++;
    }

    virtual public T this[int index]
    {
        get { return Values[index]; }
        set { Values[index] = value; }
    }
}


