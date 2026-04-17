using System;

namespace Lab1_LinearStructures
{
    public class VectorStack
    {
        private double[] _array;
        private int _top;

        public VectorStack(int capacity)
        {
            _array = new double[capacity];
            _top = -1;
        }

        public bool IsFull()
        {
            return _top == _array.Length - 1;
        }

        public bool IsEmpty()
        {
            return _top == -1;
        }

        public bool Push(double item)
        {
            if (IsFull())
            {
                return false;
            }
            _array[++_top] = item;
            return true;
        }

        public double Pop()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("Помилка: Стек порожній, неможливо видалити елемент.");
            }
            return _array[_top--];
        }

        public void Print()
        {
            Console.Write("Векторний Стек (від вершини до дна): ");
            if (IsEmpty())
            {
                Console.WriteLine("[Порожній]");
                return;
            }
            for (int i = _top; i >= 0; i--)
            {
                Console.Write($"{_array[i]} ");
            }
            Console.WriteLine();
        }
    }

    public class Node
    {
        public string Data;
        public Node Next;

        public Node(string data)
        {
            Data = data;
            Next = null;
        }
    }

    public class LinkedQueue
    {
        private Node _head;
        private Node _tail;

        public bool IsEmpty()
        {
            return _head == null;
        }

        public void Enqueue(string item)
        {
            Node newNode = new Node(item);
            if (IsEmpty())
            {
                _head = _tail = newNode;
            }
            else
            {
                _tail.Next = newNode;
                _tail = newNode;
            }
        }

        public string Dequeue()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("Помилка: Черга порожня, неможливо видалити елемент.");
            }
            
            string data = _head.Data;
            _head = _head.Next;
            
            if (_head == null)
            {
                _tail = null;
            }
            return data;
        }

        public void Print()
        {
            Console.Write("Зв'язна Черга (від голови до хвоста): ");
            if (IsEmpty())
            {
                Console.WriteLine("[Порожня]");
                return;
            }
            Node current = _head;
            while (current != null)
            {
                Console.Write($"{current.Data} ");
                current = current.Next;
            }
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("--- РІВЕНЬ 1: Векторний стек ---");
            VectorStack stack1 = new VectorStack(5);
            stack1.Push(1.5);
            stack1.Push(3.14);
            stack1.Push(2.71);
            stack1.Print();
            
            Console.WriteLine($"Видалено елемент: {stack1.Pop()}");
            stack1.Print();

            Console.WriteLine("\n--- РІВЕНЬ 2: Зв'язна черга ---");
            LinkedQueue queue2 = new LinkedQueue();
            queue2.Enqueue("10");
            queue2.Enqueue("350");
            queue2.Enqueue("77");
            queue2.Print();

            Console.WriteLine($"Видалено елемент: {queue2.Dequeue()}");
            queue2.Print();

            Console.WriteLine("\n--- РІВЕНЬ 3: Взаємодія структур ---");
            LinkedQueue sourceQueue = new LinkedQueue();
            
            sourceQueue.Enqueue("100");
            sourceQueue.Enqueue("400");
            sourceQueue.Enqueue("350");
            sourceQueue.Enqueue("20");

            Console.WriteLine("Початкова черга перед переміщенням:");
            sourceQueue.Print();

            VectorStack resultStack = new VectorStack(10);

            while (!sourceQueue.IsEmpty())
            {
                string octalStr = sourceQueue.Dequeue();
                
                int decValue = Convert.ToInt32(octalStr, 8);
                double newValue;

                if (decValue > 200)
                {
                    newValue = decValue / 2.0;
                }
                else
                {
                    newValue = decValue * 2.0;
                }

                resultStack.Push(newValue);
            }

            Console.WriteLine("\nРезультат переміщення:");
            sourceQueue.Print();
            
            resultStack.Print(); 
        }
    }
}