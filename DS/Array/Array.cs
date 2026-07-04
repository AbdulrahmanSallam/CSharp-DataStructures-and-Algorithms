namespace DataStructures_Algorithms.DS.Array;

public class Array
{

    private int[] _items = [];
    public int Length { get { return _items.Length; } }

    public int this[int index]
    {
        get
        {
            return GetAt(index);
        }
        set
        {
            InsertAt(index, value);
        }
    }

    public Array(int length)
    {
        _items = new int[length];
    }

    public int IndexOf(int item)
    {
        for (int i = 0; i < Length; i++)
        {
            if (item == _items[i]) return i;
        }
        return -1;
    }

    public int Max()
    {
        var max = _items[0];
        for (int i = 1; i < Length; i++)
        {
            if (max < _items[i]) max = _items[i];
        }

        return max;
    }

    public Array Reverse()
    {
        Array reversedItems = new(Length);

        for (int i = 0; i < Length; i++)
        {
            reversedItems[i] = _items[Length - 1 - i];
        }

        return reversedItems;
    }

    public void Print()
    {
        if (_items.Length <= 0) return;
        var result = "[";

        for (int i = 0; i < Length; i++)
        {
            result += $" {_items[i]},";
        }

        result = result.Remove(result.Length - 1);
        result += " ]";

        System.Console.WriteLine(result);
    }

    private int GetAt(int index)
    {
        if (index < 0 || index >= Length)
        {
            throw new ArgumentOutOfRangeException();
        }

        return _items[index];
    }

    private void InsertAt(int index, int item)
    {
        if (index < 0 || index >= Length)
        {
            throw new ArgumentOutOfRangeException();
        }

        _items[index] = item;
    }

}