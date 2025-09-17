using System;

namespace Answer10

{
    class Node
    {
        public int Data;
        public Node NextNode;
    }

    internal class Stacksll
    {
        Node top = null;

        public void Push(int data)
        {
            Node New = new Node();
            New.Data = data;
            New.NextNode = top;
            top = New;
            Console.WriteLine($"Data {data} is pushed to stack");
        }

        public void Pop()
        {
            if (top == null)
            {
                Console.WriteLine("Stack is empty");
            }
            else
            {
                Console.WriteLine($"Data {top.Data} is popped from stack");
                top = top.NextNode;
            }
        }

        public void Display()
        {
            if (top == null)
            {
                Console.WriteLine("Stack is empty");
                return;
            }

            Console.WriteLine("Stack elements are:");
            Node current = top;
            while (current != null)
            {
                Console.WriteLine(current.Data);
                current = current.NextNode;
            }
        }

        public void DisplayTop()
        {
            if (top == null)
                Console.WriteLine("Stack is empty");
            else
                Console.WriteLine($"Top element is: {top.Data}");
        }

        static void Main()
        {
            Stacksll s = new Stacksll();
            string choice = "y";

            while (choice.ToLower() == "y")
            {
                int ch = GetMenu();
                switch (ch)
                {
                    case 1:
                        Console.Write("Enter element to push: ");
                        if (int.TryParse(Console.ReadLine(), out int temp))
                            s.Push(temp);
                        else
                            Console.WriteLine("Invalid input. Please enter a number.");
                        break;

                    case 2:
                        s.Pop();
                        break;

                    case 3:
                        s.Display();
                        break;

                    case 4:
                        s.DisplayTop();
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please enter 1-4.");
                        break;
                }

                Console.Write("\nDo you want to continue? (y/n): ");
                choice = Console.ReadLine();
            }
        }

        static int GetMenu()
        {
            Console.WriteLine("\nMenu:");
            Console.WriteLine("1. Push Element");
            Console.WriteLine("2. Pop Element");
            Console.WriteLine("3. Display Elements");
            Console.WriteLine("4. Display Top Element");
            Console.Write("Enter your choice: ");

            if (int.TryParse(Console.ReadLine(), out int ch))
                return ch;
            return -1; // invalid input
        }
    }
}
