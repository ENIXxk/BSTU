using System;
using System.Collections;
using System.Collections.Generic;

public class AutomobileCol : IList<Automobile>
{
    private Dictionary<int, Automobile> automobilesL = new Dictionary<int, Automobile>();
    private int idNxt = 1;

    public Automobile this[int index]
    {
        get => automobilesL[index];
        set => automobilesL[index] = value;
    }

    public int Count => automobilesL.Count;
    public bool IsReadOnly => false;

    public void Add(Automobile item)
    {
        automobilesL[idNxt++] = item;
    }

    public void Clear()
    {
        automobilesL.Clear();
        idNxt = 1;
    }

    public bool Contains(Automobile item)
    {
        return automobilesL.ContainsValue(item);
    }

    public void CopyTo(Automobile[] array, int arrayInd)
    {
        foreach (var item in automobilesL.Values)
        {
            array[arrayInd++] = item;
        }
    }

    public IEnumerator<Automobile> GetEnumerator()
    {
        return automobilesL.Values.GetEnumerator();
    }

    public int IndexOf(Automobile item)
    {
        foreach (var pair in automobilesL)
        {
            if (pair.Value.Equals(item))
                return pair.Key;
        }
        return -1;
    }

    public void Insert(int index, Automobile item)
    {
        if (automobilesL.ContainsKey(index))
            throw new InvalidOperationException("Automobile с таким ID уже существует.");
        automobilesL[index] = item;
    }

    public bool Remove(Automobile item)
    {
        var key = IndexOf(item);
        if (key != -1)
        {
            automobilesL.Remove(key);
            return true;
        }
        return false;
    }

    public void RemoveAt(int index)
    {
        automobilesL.Remove(index);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}