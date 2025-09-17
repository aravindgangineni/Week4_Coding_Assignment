using System;

namespace Answer6
{
    class Queuesll
    {
        private class Node
        {
            public int Data;
            public Node Next;
        }

        private Node front = null, rear = null;

        public void Insert(int data)
        {
            Node New = new Node { Data = data, Next = null };
            if (rear == null)
                front = rear = New;
            else
            {
                rear.Next = New;
                rear = New;
            }
            Console.WriteLine($"{data} inserted into queue");
        }

        public void Delete()
        {
            if (front == null)
            {
                Console.WriteLine("Queue is empty");
                return;
            }
            Console.WriteLine($"{front.Data} deleted from queue");
            front = front.Next;
            if (front == null) rear = null;
        }

        public void Display()
        {
            if (front == null)
            {
                Console.WriteLine("Queue is empty");
                return;
            }

            Console.WriteLine("Queue elements:");
            Node ptr = front;
            while (ptr != null)
            {
                Console.WriteLine(ptr.Data);
                ptr = ptr.Next;
            }
        }

        public void DisplayFrontRear()
        {
            if (front == null)
            {
                Console.WriteLine("Queue is empty");
                return;
            }
            Console.WriteLine($"Front: {front.Data}, Rear: {rear.Data}");
        }

        static void Main()
        {
            Queuesll q = new Queuesll();
            string choice = "y";

            while (choice?.ToLower() == "y")
            {
                int ch = GetMenu();
                switch (ch)
                {
                    case 1:
                        Console.Write("Enter element to insert: ");
                        if (int.TryParse(Console.ReadLine(), out int temp))
                            q.Insert(temp);
                        else
                            Console.WriteLine("Invalid integer. Try again.");
                        break;

                    case 2:
                        q.Delete();
                        break;

                    case 3:
                        q.Display();
                        break;

                    case 4:
                        q.DisplayFrontRear();
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please enter 1-4.");
                        break;
                }

                Console.Write("Repeat (y/n): ");
                choice = Console.ReadLine();
            }
        }

        // Moved out of Main for compatibility & clarity
        static int GetMenu()
        {
            Console.WriteLine("\nMenu:");
            Console.WriteLine("1. Insert Element");
            Console.WriteLine("2. Delete Element");
            Console.WriteLine("3. Display Elements");
            Console.WriteLine("4. Display Front & Rear");
            Console.Write("Enter your choice (1-4): ");

            if (int.TryParse(Console.ReadLine(), out int ch))
                return ch;

            return -1; // invalid
        }
    }
}
