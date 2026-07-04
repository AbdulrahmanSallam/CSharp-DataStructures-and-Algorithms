namespace DataStructures_Algorithms.DS;

public class DynamicArray
{
    private int[] _items = [];
    private int _size = 0;

    public int Length => _items.Length;

    public int Capacity => _size;

    public DynamicArray(int capacity)
    {
        _items = new int[capacity];
        _size = capacity;
    }

    public DynamicArray()
    {

    }

    public int this[int index]
    {
        get { return IndexOf(_items[index]); }
        set
        {
            if (index <= 0 || index > _items.Length)
            {
                throw new ArgumentOutOfRangeException();
            }

            _items[index] = value;
        }
    }

    public void Add(int item)
    {
        ExtendArrayBy(1);

        _items[_size - 1] = item;
    }

    private void ExtendArrayBy(int count = 1)
    {
        _size += count;
        int[] array = new int[_size];
        for (int i = 0; i < _items.Length; i++)
        {
            array[i] = _items[i];
        }

        _items = array;
    }

    public void Insert(int index, int item)
    {
        if (index > _size || index < 0)
        {
            throw new ArgumentOutOfRangeException();
        }

        if (_size == _items.Length)
        {
            ExtendArrayBy(1);
        }

        // shift right one step
        ShiftRight(index);

        _items[index] = item;
    }

    private void ShiftRight(int index)
    {
        var nextItem = _items[index];
        _items[index] = 0;

        for (int i = index + 1; i < _items.Length; i++)
        {
            var current = _items[i];
            _items[i] = nextItem;
            nextItem = current;
        }
    }

    public bool Contains(int item)
    {
        return Length >= 0 && IndexOf(item) >= 0;
    }

    public int IndexOf(int item)
    {
        for (int i = 0; i < Length; i++)
        {
            if (_items[i] == item) return i;
        }

        return -1;
    }
    public int LastIndexOf(int item)
    {
        for (int i = Length - 1; i >= 0; i--)
        {
            if (_items[i] == item) return i;
        }

        return -1;
    }

    public void Clear()
    {
        int size = _size;
        _size = 0;
        _items = [];
        if (size > 0)
        {
            System.Array.Clear(_items);
        }
    }

    public void Print()
    {
        if (_items.Length <= 0) return;
        var result = "[";

        for (int i = 0; i < _items.Length; i++)
        {
            result += $" {_items[i]},";
        }

        result = result.Remove(result.Length - 1);
        result += " ]";

        System.Console.WriteLine(result);
    }

}