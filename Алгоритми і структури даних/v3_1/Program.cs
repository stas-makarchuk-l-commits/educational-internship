namespace v3_1
{
    public class CSLL
    {
        private class Node
        {
            public int Data;
            public Node Next;

            public Node(int data)
            {
                Data = data;
            }
        }

        private Node tail;
        private int size;
        public int Count => size;

        public CSLL()
        {
            tail = null;
            size = 0;
        }
        private void AddLast(int value)
        {
            Node newNode = new Node(value);

            if (tail == null)
            {
                newNode.Next = newNode;
                tail = newNode;
            }
            else
            {
                newNode.Next = tail.Next;
                tail.Next = newNode;
                tail = newNode;
            }
            size += 1;
        }
        public void CreateByCount(int count)
        {
            if (count <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count));
            }
            tail = null; size = 0;

            for (int i = 0; i < count; i++)
            {
                Console.Write($"Введiть елемент {i + 1}: ");
                int value = int.Parse(Console.ReadLine());

                AddLast(value);
            }
        }
        public void CreateByCondition()
        {
            tail = null; size = 0;
            string answer;

            do
            {
                Console.Write("Введiть значення: ");
                int value = int.Parse(Console.ReadLine());

                AddLast(value);
                
                Console.Write("Продовжити формування? (так/нi): ");
                answer = Console.ReadLine().ToLower();
            } while (answer == "так");
        }
        public void Display()
        {
            if (tail == null)
            {
                Console.WriteLine("Список порожнiй.");
                return;
            }

            Node current = tail.Next;

            do
            {
                Console.Write(current.Data + " ");
                current = current.Next;

            } while (current != tail.Next);

            Console.WriteLine();
        }

        public int GetByIndex(int index)
        {
            if (index < 0 || index >= size)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            Node current = tail.Next;

            for (int i = 0; i < index; i++)
            {
                current = current.Next;
            }

            return current.Data;
        }

        public void InsertByIndex(int index, int value)
        {
            if (index < 0 || index > size)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            if (size == 0 || index == size)
            {
                AddLast(value);
            }
            else
            {
                Node current = tail;

                for (int i = 0; i < index; i++)
                {
                    current = current.Next;
                }
                Node next = current.Next;

                Node newNode = new Node(value);
                current.Next = newNode;
                newNode.Next = next;
                size += 1;
            }
        }

        public void DeleteByIndex(int index)
        {
            if (index < 0 || index >= size)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            if (size == 1)
            {
                tail = null;
                size = 0;
            }
            else
            {
                Node current = tail;

                for (int i = 0; i < index; i++)
                {
                    current = current.Next;
                }
                current.Next = current.Next.Next;
                if (index == size-1)
                {
                    tail = current;
                }
                size -= 1;
            }
        }

        public void Sort()
        {
            if (size <= 1)
            {
                return;
            }

            bool swapped;
            do
            {
                swapped = false;
                Node current = tail.Next; 

                for (int i = 0; i < size - 1; i++)
                {
                    if (current.Data > current.Next.Data)
                    {
                        int temp = current.Data;
                        current.Data = current.Next.Data;
                        current.Next.Data = temp;
                        swapped = true;
                    }
                    current = current.Next;
                }
            } while (swapped);
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            CSLL list = new CSLL();
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n=== МЕНЮ ЦИКЛIЧНОГО ОДНОЗВ'ЯЗНОГО СПИСКУ ===");
                Console.WriteLine("1. Створити список за заданою кiлькiстю елементiв");
                Console.WriteLine("2. Створити список за умовою (до вiдмови)");
                Console.WriteLine("3. Вивести список на екран");
                Console.WriteLine("4. Отримати елемент за iндексом");
                Console.WriteLine("5. Вставити елемент за iндексом");
                Console.WriteLine("6. Видалити елемент за iндексом");
                Console.WriteLine("7. Вiдсортувати список за зростанням");
                Console.WriteLine("0. Вихiд");
                Console.Write($"Поточний розмiр списку: {list.Count}. Оберiть дiю: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Введiть кiлькiсть елементiв: ");
                            int count = int.Parse(Console.ReadLine());
                            list.CreateByCount(count);
                            Console.Write("Сформований список: ");
                            list.Display();
                            break;

                        case "2":
                            list.CreateByCondition();
                            Console.Write("Сформований список: ");
                            list.Display();
                            break;

                        case "3":
                            Console.Write("Елементи списку: ");
                            list.Display();
                            break;

                        case "4":
                            Console.Write("Введiть iндекс елемента: ");
                            int getIndex = int.Parse(Console.ReadLine());
                            int foundValue = list.GetByIndex(getIndex);
                            Console.WriteLine($"Елемент на позицiї {getIndex}: {foundValue}");
                            break;

                        case "5":
                            Console.Write("Введiть iндекс для вставки: ");
                            int insertIndex = int.Parse(Console.ReadLine());
                            Console.Write("Введiть значення нового елемента: ");
                            int insertValue = int.Parse(Console.ReadLine());
                            list.InsertByIndex(insertIndex, insertValue);
                            Console.Write("Оновлений список: ");
                            list.Display();
                            break;

                        case "6":
                            Console.Write("Введiть iндекс для видалення: ");
                            int deleteIndex = int.Parse(Console.ReadLine());
                            list.DeleteByIndex(deleteIndex);
                            Console.Write("Оновлений список: ");
                            list.Display();
                            break;

                        case "7":
                            Console.Write("Список до сортування: ");
                            list.Display();
                            list.Sort();
                            Console.Write("Список пiсля сортування: ");
                            list.Display();
                            break;

                        case "0":
                            isRunning = false;
                            Console.WriteLine("Роботу завершено.");
                            break;

                        default:
                            Console.WriteLine("Невiрна команда. Оберiть пункт вiд 0 до 7.");
                            break;
                    }
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"Помилка дiапазону: {ex.Message}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Помилка вводу: потрiбно ввести цiле число.");
                }
            }
        }
    }
}
