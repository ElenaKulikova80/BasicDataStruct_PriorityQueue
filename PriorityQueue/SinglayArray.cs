namespace PriorityQueue;

internal class SinglayArray<T> : Array<T>
{
    public SinglayArray(int count = 1) : base(count) { Name = "Динамический массив + 1"; }

    //Добавить элемент с автоматическим расширением
    public override void Add(T item)
    {
        if (Count >= Values.Length)
        {
            int newSize = Values.Length == 0 ? 1 : Values.Length * 2;
            Array.Resize(ref Values, newSize);
        }
        Values[Count++] = item;
    }

    //Удалить элемент по индексу (со сдвигом элементов)
    public T RemoveAt(int index)
    {
        if (index < 0 || index >= Count)
            throw new IndexOutOfRangeException();
        T removed = Values[index];

        //сдвигаем элементы влево
        for (int i = index; i < Count - 1; i++)
        {
            Values[i] = Values[i + 1];
        }
        Values[--Count] = default; //очищаем ссылку
        return removed;
    }

    //Получить первый элемент (без удаления)
    public T First()
    {
        if (Count == 0) throw new InvalidOperationException("Массив пустой");
        return Values[0];
    }

    public override T this[int index]
    {
        get
        {
            if (index < 0 || index >= Count)
                throw new IndexOutOfRangeException();
            return Values[index];
        }
        set
        {
            if (index < 0 || index >= Count)
                throw new IndexOutOfRangeException();
            Values[index] = value;
        }
    }
}
