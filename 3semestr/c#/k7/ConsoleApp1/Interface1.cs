using System;
public interface Inter<T> where T : class
{
    void Add(T item);
    void Remove(T item);
    T View(int index);
}

