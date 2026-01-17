using System;
using SingleList;
class Stack
{
    private List list;
    public Stack()
    {
        list = new List();
    }

    public void Push(object value)
    {
        list.InsertFront(value);
    }

    public object Pop()
    {
        if (list.IsEmpty())
        {
            throw new InvalidOperationException("Stack is empty.");
        }

        return list.RemoveFront();
    }

    public bool IsEmpty()
    {
        return list.IsEmpty();
    }

    public void Display()
    {
        list.Display();
    }
}
