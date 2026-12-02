using System;

public class CircularBuffer<T>
{
    private readonly T[] _buffer;
    private int _readIndex;
    private int _writeIndex;
    private int _count;

    public CircularBuffer(int capacity)
    {
        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be greater than zero.");
        }

        _buffer = new T[capacity];
        _readIndex = 0;
        _writeIndex = 0;
        _count = 0;
    }

    public T Read()
    {
        if (_count == 0)
        {
            throw new InvalidOperationException("Buffer is empty.");
        }

        T value = _buffer[_readIndex];
        _buffer[_readIndex] = default!;
        _readIndex = (_readIndex + 1) % _buffer.Length;
        _count--;

        return value;
    }

    public void Write(T value)
    {
        if (_count == _buffer.Length)
        {
            throw new InvalidOperationException("Buffer is full.");
        }

        _buffer[_writeIndex] = value;
        _writeIndex = (_writeIndex + 1) % _buffer.Length;
        _count++;
    }

    public void Overwrite(T value)
    {
        if (_count < _buffer.Length)
        {
            Write(value);
            return;
        }

        _buffer[_readIndex] = value;
        _readIndex = (_readIndex + 1) % _buffer.Length;
        _writeIndex = _readIndex;
    }

    public void Clear()
    {
        Array.Clear(_buffer, 0, _buffer.Length);
        _readIndex = 0;
        _writeIndex = 0;
        _count = 0;
    }
}