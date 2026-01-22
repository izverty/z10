using System;
using System.Collections;
using System.Collections.Generic;

public class MyVector<T> : IEnumerable<T>
{
    private T[] elementData;
    private int elementCount;
    private int capacityIncrement;

    private const int DEFAULT_CAPACITY = 10;
    private const int DEFAULT_INCREMENT = 0;
    public MyVector(int initialCapacity, int capacityIncrement)
    {
        if (initialCapacity < 0)
            throw new ArgumentOutOfRangeException(nameof(initialCapacity), "Начальная емкость не может быть отрицательной");

        if (capacityIncrement < 0)
            throw new ArgumentOutOfRangeException(nameof(capacityIncrement), "Приращение емкости не может быть отрицательным");

        this.elementData = new T[initialCapacity];
        this.elementCount = 0;
        this.capacityIncrement = capacityIncrement;
    }
    public MyVector(int initialCapacity) : this(initialCapacity, DEFAULT_INCREMENT)
    {
    }
    public MyVector() : this(DEFAULT_CAPACITY, DEFAULT_INCREMENT)
    {
    }
    public MyVector(T[] array) : this()
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array), "Массив не может быть null");

        AddAll(array);
    }
    public int Size => elementCount;
    public int Capacity => elementData.Length;
    public int CapacityIncrement => capacityIncrement;
    public T this[int index]
    {
        get => Get(index);
        set => Set(index, value);
    }
    private void CheckIndex(int index)
    {
        if (index < 0 || index >= elementCount)
            throw new IndexOutOfRangeException($"Индекс {index} выходит за пределы [0, {elementCount - 1}]");
    }
    private void EnsureCapacity(int minCapacity)
    {
        if (minCapacity > elementData.Length)
        {
            int newCapacity;
            if (capacityIncrement > 0)
            {
                newCapacity = elementData.Length + capacityIncrement;
            }
            else
            {
                newCapacity = elementData.Length * 2;
            }

            // Убедимся, что новая емкость не меньше требуемой
            if (newCapacity < minCapacity)
                newCapacity = minCapacity;

            T[] newArray = new T[newCapacity];
            Array.Copy(elementData, newArray, elementCount);
            elementData = newArray;
        }
    }
    public void Add(T element)
    {
        EnsureCapacity(elementCount + 1);
        elementData[elementCount++] = element;
    }
    public void AddAll(T[] array)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array), "Массив не может быть null");

        EnsureCapacity(elementCount + array.Length);
        Array.Copy(array, 0, elementData, elementCount, array.Length);
        elementCount += array.Length;
    }
    public void Clear()
    {
        // Для ссылочных типов очищаем ссылки для помощи GC
        Array.Clear(elementData, 0, elementCount);
        elementCount = 0;
    }
    public bool Contains(object obj)
    {
        if (obj == null)
        {
            for (int i = 0; i < elementCount; i++)
            {
                if (elementData[i] == null)
                    return true;
            }
        }
        else
        {
            for (int i = 0; i < elementCount; i++)
            {
                if (obj.Equals(elementData[i]))
                    return true;
            }
        }
        return false;
    }
    public bool ContainsAll(T[] array)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array), "Массив не может быть null");

        foreach (var item in array)
        {
            if (!Contains(item))
                return false;
        }
        return true;
    }
    public bool IsEmpty() => elementCount == 0;
    public bool Remove(object obj)
    {
        int index = IndexOf(obj);
        if (index >= 0)
        {
            RemoveAt(index);
            return true;
        }
        return false;
    }
    public void RemoveAll(T[] array)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array), "Массив не может быть null");

        foreach (var item in array)
        {
            while (Remove(item)) { }
        }
    }
    public void RetainAll(T[] array)
    {
        if (array == null)
            throw new ArgumentNullException(nameof(array), "Массив не может быть null");

        var newData = new T[elementData.Length];
        int newSize = 0;

        foreach (var item in array)
        {
            for (int i = 0; i < elementCount; i++)
            {
                if ((item == null && elementData[i] == null) ||
                    (item != null && item.Equals(elementData[i])))
                {
                    newData[newSize++] = elementData[i];
                }
            }
        }

        elementData = newData;
        elementCount = newSize;
    }
    public int SizeMethod() => elementCount;
    public T[] ToArray()
    {
        T[] result = new T[elementCount];
        Array.Copy(elementData, result, elementCount);
        return result;
    }
    public T[] ToArray(T[] array)
    {
        if (array == null)
            return ToArray();

        if (array.Length < elementCount)
            return ToArray();

        Array.Copy(elementData, array, elementCount);

        if (array.Length > elementCount)
            array[elementCount] = default(T);

        return array;
    }
    public void Add(int index, T element)
    {
        if (index < 0 || index > elementCount)
            throw new IndexOutOfRangeException($"Индекс {index} выходит за пределы [0, {elementCount}]");

        EnsureCapacity(elementCount + 1);
        if (index < elementCount)
        {
            Array.Copy(elementData, index, elementData, index + 1, elementCount - index);
        }
        elementData[index] = element;
        elementCount++;
    }
    public void AddAll(int index, T[] array)
    {
        if (index < 0 || index > elementCount)
            throw new IndexOutOfRangeException($"Индекс {index} выходит за пределы [0, {elementCount}]");

        if (array == null)
            throw new ArgumentNullException(nameof(array), "Массив не может быть null");

        EnsureCapacity(elementCount + array.Length);

        if (index < elementCount)
        {
            Array.Copy(elementData, index, elementData, index + array.Length, elementCount - index);
        }

        Array.Copy(array, 0, elementData, index, array.Length);
        elementCount += array.Length;
    }
    public T Get(int index)
    {
        CheckIndex(index);
        return elementData[index];
    }
    public int IndexOf(object obj)
    {
        if (obj == null)
        {
            for (int i = 0; i < elementCount; i++)
            {
                if (elementData[i] == null)
                    return i;
            }
        }
        else
        {
            for (int i = 0; i < elementCount; i++)
            {
                if (obj.Equals(elementData[i]))
                    return i;
            }
        }
        return -1;
    }
    public int LastIndexOf(object obj)
    {
        if (obj == null)
        {
            for (int i = elementCount - 1; i >= 0; i--)
            {
                if (elementData[i] == null)
                    return i;
            }
        }
        else
        {
            for (int i = elementCount - 1; i >= 0; i--)
            {
                if (obj.Equals(elementData[i]))
                    return i;
            }
        }
        return -1;
    }
    public T RemoveAt(int index)
    {
        CheckIndex(index);

        T oldValue = elementData[index];

        int numMoved = elementCount - index - 1;
        if (numMoved > 0)
        {
            Array.Copy(elementData, index + 1, elementData, index, numMoved);
        }

        elementData[--elementCount] = default(T);
        return oldValue;
    }
    public T Set(int index, T element)
    {
        CheckIndex(index);

        T oldValue = elementData[index];
        elementData[index] = element;
        return oldValue;
    }
    public MyVector<T> SubList(int fromIndex, int toIndex)
    {
        if (fromIndex < 0)
            throw new IndexOutOfRangeException($"Начальный индекс {fromIndex} < 0");
        if (toIndex > elementCount)
            throw new IndexOutOfRangeException($"Конечный индекс {toIndex} > {elementCount}");
        if (fromIndex > toIndex)
            throw new ArgumentException($"Начальный индекс {fromIndex} > конечного индекса {toIndex}");

        MyVector<T> subList = new MyVector<T>(toIndex - fromIndex);
        for (int i = fromIndex; i < toIndex; i++)
        {
            subList.Add(elementData[i]);
        }
        return subList;
    }
    public T FirstElement()
    {
        if (elementCount == 0)
            throw new InvalidOperationException("Вектор пуст");

        return elementData[0];
    }
    public T LastElement()
    {
        if (elementCount == 0)
            throw new InvalidOperationException("Вектор пуст");

        return elementData[elementCount - 1];
    }
    public void RemoveElementAt(int pos)
    {
        RemoveAt(pos);
    }
    public void RemoveRange(int begin, int end)
    {
        if (begin < 0)
            throw new IndexOutOfRangeException($"Начальный индекс {begin} < 0");
        if (end > elementCount)
            throw new IndexOutOfRangeException($"Конечный индекс {end} > {elementCount}");
        if (begin > end)
            throw new ArgumentException($"Начальный индекс {begin} > конечного индекса {end}");

        int numToRemove = end - begin;
        if (numToRemove <= 0)
            return;

        int numMoved = elementCount - end;
        if (numMoved > 0)
        {
            Array.Copy(elementData, end, elementData, begin, numMoved);
        }

        // Очищаем освободившиеся ячейки
        int newSize = elementCount - numToRemove;
        Array.Clear(elementData, newSize, numToRemove);
        elementCount = newSize;
    }
    public void TrimToSize()
    {
        if (elementCount < elementData.Length)
        {
            T[] newArray = new T[elementCount];
            Array.Copy(elementData, newArray, elementCount);
            elementData = newArray;
        }
    }
    public void SetCapacity(int newCapacity)
    {
        if (newCapacity < elementCount)
            throw new ArgumentOutOfRangeException(nameof(newCapacity), "Новая емкость не может быть меньше текущего количества элементов");

        if (newCapacity != elementData.Length)
        {
            T[] newArray = new T[newCapacity];
            Array.Copy(elementData, newArray, elementCount);
            elementData = newArray;
        }
    }
    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < elementCount; i++)
        {
            yield return elementData[i];
        }
    }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    public override string ToString()
    {
        if (elementCount == 0)
            return "[]";

        var result = new System.Text.StringBuilder("[");
        for (int i = 0; i < elementCount; i++)
        {
            result.Append(elementData[i]);
            if (i < elementCount - 1)
                result.Append(", ");
        }
        result.Append("]");
        return result.ToString();
    }
}
class Program
{
    static void Main(string[] args)
    {

        // 1. Тестирование конструкторов
        Console.WriteLine("1. Тестирование конструкторов:");

        // Конструктор по умолчанию
        var vector1 = new MyVector<int>();
        Console.WriteLine($"По умолчанию: Size = {vector1.Size}, Capacity = {vector1.Capacity}, Increment = {vector1.CapacityIncrement}");

        // Конструктор с начальной емкостью
        var vector2 = new MyVector<int>(5);
        Console.WriteLine($"С емкостью 5: Size = {vector2.Size}, Capacity = {vector2.Capacity}, Increment = {vector2.CapacityIncrement}");

        // Конструктор с емкостью и приращением
        var vector3 = new MyVector<int>(3, 5);
        Console.WriteLine($"С емкостью 3 и приращением 5: Size = {vector3.Size}, Capacity = {vector3.Capacity}, Increment = {vector3.CapacityIncrement}");

        // Конструктор с массивом
        int[] initialArray = { 1, 2, 3 };
        var vector4 = new MyVector<int>(initialArray);
        Console.WriteLine($"Из массива [1,2,3]: {vector4}, Size = {vector4.Size}");

        Console.WriteLine();

        // 2. Тестирование методов добавления с разными стратегиями увеличения
        Console.WriteLine("2. Тестирование стратегий увеличения емкости:");

        // Вектор с приращением 3
        var vectorInc = new MyVector<int>(3, 3);
        Console.WriteLine("Вектор с приращением 3:");
        for (int i = 1; i <= 10; i++)
        {
            vectorInc.Add(i * 10);
            Console.WriteLine($"  После добавления {i * 10}: Size = {vectorInc.Size}, Capacity = {vectorInc.Capacity}");
        }

        // Вектор с удвоением (приращение = 0)
        var vectorDouble = new MyVector<int>(3);
        Console.WriteLine("\nВектор с удвоением емкости:");
        for (int i = 1; i <= 10; i++)
        {
            vectorDouble.Add(i);
            Console.WriteLine($"  После добавления {i}: Size = {vectorDouble.Size}, Capacity = {vectorDouble.Capacity}");
        }

        Console.WriteLine();

        // 3. Тестирование специфичных методов вектора
        Console.WriteLine("3. Тестирование специфичных методов вектора:");

        var vector = new MyVector<int>(new int[] { 10, 20, 30, 40, 50 });
        Console.WriteLine($"Исходный вектор: {vector}");

        // FirstElement и LastElement
        Console.WriteLine($"FirstElement: {vector.FirstElement()}");
        Console.WriteLine($"LastElement: {vector.LastElement()}");

        // RemoveElementAt
        vector.RemoveElementAt(2);
        Console.WriteLine($"После RemoveElementAt(2): {vector}");

        // RemoveRange
        vector.RemoveRange(1, 3);
        Console.WriteLine($"После RemoveRange(1, 3): {vector}");

        Console.WriteLine();

        // 4. Тестирование базовых операций
        Console.WriteLine("4. Тестирование базовых операций:");

        vector = new MyVector<int>(new int[] { 1, 2, 3, 4, 5 });
        Console.WriteLine($"Новый вектор: {vector}");

        // Add с индексом
        vector.Add(2, 99);
        Console.WriteLine($"После Add(2, 99): {vector}");

        // Set
        vector.Set(4, 88);
        Console.WriteLine($"После Set(4, 88): {vector}");

        // Get
        Console.WriteLine($"Get(3): {vector.Get(3)}");

        // Remove по значению
        vector.Remove(3);
        Console.WriteLine($"После Remove(3): {vector}");

        // RemoveAt
        int removed = vector.RemoveAt(1);
        Console.WriteLine($"После RemoveAt(1) (удален {removed}): {vector}");

        Console.WriteLine();

        // 5. Тестирование методов поиска
        Console.WriteLine("5. Тестирование методов поиска:");

        vector = new MyVector<int>(new int[] { 10, 20, 30, 20, 40, 20, 50 });
        Console.WriteLine($"Вектор: {vector}");

        Console.WriteLine($"IndexOf(20): {vector.IndexOf(20)}");
        Console.WriteLine($"LastIndexOf(20): {vector.LastIndexOf(20)}");
        Console.WriteLine($"IndexOf(99): {vector.IndexOf(99)}");
        Console.WriteLine($"Contains(40): {vector.Contains(40)}");
        Console.WriteLine($"Contains(99): {vector.Contains(99)}");

        int[] checkArray = { 10, 30, 50 };
        Console.WriteLine($"ContainsAll([10,30,50]): {vector.ContainsAll(checkArray)}");

        Console.WriteLine();

        // 6. Тестирование массовых операций
        Console.WriteLine("6. Тестирование массовых операций:");

        vector = new MyVector<int>(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 });
        Console.WriteLine($"Исходный вектор: {vector}");

        // AddAll с массивом
        int[] addArray = { 11, 12, 13 };
        vector.AddAll(addArray);
        Console.WriteLine($"После AddAll([11,12,13]): {vector}");

        // AddAll с индексом
        int[] insertArray = { 21, 22, 23 };
        vector.AddAll(3, insertArray);
        Console.WriteLine($"После AddAll(3, [21,22,23]): {vector}");

        // RemoveAll
        int[] removeArray = { 2, 4, 6 };
        vector.RemoveAll(removeArray);
        Console.WriteLine($"После RemoveAll([2,4,6]): {vector}");

        // RetainAll
        int[] retainArray = { 1, 3, 5, 21 };
        vector.RetainAll(retainArray);
        Console.WriteLine($"После RetainAll([1,3,5,21]): {vector}");

        // SubList
        var subVector = vector.SubList(1, 3);
        Console.WriteLine($"SubList(1, 3): {subVector}");

        Console.WriteLine();

        // 7. Тестирование преобразований и служебных методов
        Console.WriteLine("7. Тестирование преобразований и служебных методов:");

        vector = new MyVector<int>(new int[] { 100, 200, 300 });
        Console.WriteLine($"Вектор: {vector}");
        Console.WriteLine($"IsEmpty: {vector.IsEmpty()}");
        Console.WriteLine($"Size: {vector.SizeMethod()}");

        // ToArray
        int[] array1 = vector.ToArray();
        Console.WriteLine($"ToArray: [{string.Join(", ", array1)}]");

        // ToArray с параметром
        int[] targetArray = new int[5];
        int[] array2 = vector.ToArray(targetArray);
        Console.WriteLine($"ToArray(массив[5]): [{string.Join(", ", array2)}]");

        // Clear
        vector.Clear();
        Console.WriteLine($"После Clear: {vector}, IsEmpty = {vector.IsEmpty()}");

        Console.WriteLine();

        // 8. Тестирование работы с разными типами
        Console.WriteLine("8. Тестирование работы с разными типами:");

        // Строковый вектор
        var strVector = new MyVector<string>(2, 2);
        strVector.Add("Hello");
        strVector.Add("World");
        strVector.Add("!");
        Console.WriteLine($"Строковый вектор: {strVector}, Capacity = {strVector.Capacity}");

        // Вектор с null значениями
        strVector.Add(null);
        Console.WriteLine($"После добавления null: {strVector}");
        Console.WriteLine($"Contains(null): {strVector.Contains(null)}");

        // Вектор объектов
        var personVector = new MyVector<Person>();
        personVector.Add(new Person("Alice", 25));
        personVector.Add(new Person("Bob", 30));

        Console.WriteLine("Вектор Person:");
        foreach (var person in personVector)
        {
            Console.WriteLine($"  {person}");
        }

        Console.WriteLine();

        // 9. Тестирование управления емкостью
        Console.WriteLine("9. Тестирование управления емкостью:");

        var testVector = new MyVector<int>(5);
        for (int i = 1; i <= 3; i++) testVector.Add(i * 100);

        Console.WriteLine($"Исходный: Size = {testVector.Size}, Capacity = {testVector.Capacity}");

        testVector.TrimToSize();
        Console.WriteLine($"После TrimToSize: Size = {testVector.Size}, Capacity = {testVector.Capacity}");

        testVector.SetCapacity(10);
        Console.WriteLine($"После SetCapacity(10): Size = {testVector.Size}, Capacity = {testVector.Capacity}");

        Console.WriteLine();

        // 10. Тестирование обработки ошибок
        Console.WriteLine("10. Тестирование обработки ошибок:");

        try
        {
            Console.WriteLine("Попытка FirstElement пустого вектора:");
            var emptyVector = new MyVector<int>();
            Console.WriteLine(emptyVector.FirstElement());
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  Поймано исключение: {ex.Message}");
        }

        try
        {
            Console.WriteLine("Попытка создать вектор с отрицательной емкостью:");
            var temp = new MyVector<int>(-5);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"  Поймано исключение: {ex.Message}");
        }

        try
        {
            Console.WriteLine("Попытка SetCapacity меньше текущего размера:");
            var temp = new MyVector<int>(new int[] { 1, 2, 3 });
            temp.SetCapacity(2);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"  Поймано исключение: {ex.Message}");
        }
    }
}
public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public override bool Equals(object obj)
    {
        if (obj is Person other)
        {
            return Name == other.Name && Age == other.Age;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Name, Age);
    }

    public override string ToString()
    {
        return $"{Name} ({Age})";
    }
}
