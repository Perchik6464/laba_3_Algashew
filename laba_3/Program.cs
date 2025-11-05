using System;
using System.Diagnostics;
using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace Program
{
    class Program
    {
        static void Main(string[] args)
        {
            bool programRunning = true;

            while (programRunning)
            {
                Console.WriteLine("Выберите вариант ответа цифрой:\n1. Отгадай ответ\n2. Об авторе\n3. Сортировка массива\n4. Выход");

                byte answerOption;
                while (!byte.TryParse(Console.ReadLine(), out answerOption) || answerOption > 4 || answerOption < 1)
                {
                    Console.WriteLine("Ошибка! Выберите вариант ответа цифрой:\n1. Отгадай ответ\n2. Об авторе\n3. Сортировка массива\n4. Выход");
                }

                switch (answerOption)
                {
                    case 1:
                        PlayGuessGame();
                        break;
                    case 2:
                        // Код для варианта 2 будет добавлен позже
                        Console.WriteLine("Быков Даниил Дмитриевич");
                        break;
                    case 3:
                        SortingAnArray();
                        break;
                    case 4:
                        programRunning = ConfirmExit();
                        break;
                }
            }
        }

        static void PlayGuessGame()
        {
            double aDouble, bDouble;

            // Ввод и проверка переменной a
            bool validA = false;
            while (!validA)
            {
                Console.WriteLine("Введите переменную a:");
                if (double.TryParse(Console.ReadLine(), out aDouble))
                {
                    double sinA = Math.Sin(aDouble);
                    if (Math.Abs(sinA + 1) >= 1e-10)
                    {
                        validA = true;

                        // Ввод и проверка переменной b
                        bool validB = false;
                        while (!validB)
                        {
                            Console.WriteLine("Введите переменную b:");
                            if (double.TryParse(Console.ReadLine(), out bDouble))
                            {
                                if (bDouble > 0)
                                {
                                    validB = true;
                                    StartGuessing(aDouble, bDouble);
                                }
                                else
                                {
                                    Console.WriteLine("Ошибка: b должен быть положительным числом!");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Ошибка! Введите корректное число для b.");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: знаменатель равен нулю! Введите другое значение a.");
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка! Введите корректное число для a.");
                }
            }
        }

        static void StartGuessing(double a, double b)
        {
            double answer = Math.PI * (Math.Pow(Math.Log(b), 5) / (Math.Sin(a) + 1));
            double roundedAnswer = Math.Round(answer, 2);

            int attemptsLeft = 3;
            bool correctAnswer = false;

            Console.WriteLine($"У вас есть {attemptsLeft} попытки чтобы отгадать ответ!");

            while (attemptsLeft > 0 && !correctAnswer)
            {
                Console.WriteLine($"Попытка #{4 - attemptsLeft}. Введите предполагаемый ответ:");

                double userAnswer;
                if (double.TryParse(Console.ReadLine(), out userAnswer))
                {
                    double roundedUserAnswer = Math.Round(userAnswer, 2);

                    if (Math.Abs(roundedUserAnswer - roundedAnswer) < 0.01) // Сравнение с допуском для double
                    {
                        Console.WriteLine("Ответ правильный! Поздравляем!");
                        correctAnswer = true;
                    }
                    else
                    {
                        attemptsLeft--;
                        if (attemptsLeft > 0)
                        {
                            Console.WriteLine($"Ответ неверен! Осталось попыток: {attemptsLeft}");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка! Введите число.");
                }
            }

            if (!correctAnswer)
            {
                Console.WriteLine($"Вы использовали все попытки. Правильный ответ: {roundedAnswer}");
            }

            Console.WriteLine("Нажмите любую клавишу чтобы вернуться в меню...");
            Console.ReadKey();
            Console.WriteLine();
        }

        static bool ConfirmExit()
        {
            Console.WriteLine("Вы уверены, что хотите выйти? (д/н)");
            string response = Console.ReadLine().ToLower();

            while (response != "д" && response != "н")
            {
                Console.WriteLine("Ошибка! Введите 'д' для выхода или 'н' для отмены:");
                response = Console.ReadLine().ToLower();
            }

            return response != "д";
        }

        static void SortingAnArray()
        {
            int[] array;
            Console.WriteLine("Введите величину массива");
            while (int.TryParse(Console.ReadLine(), out int arrayLenght))
            {
                array = new int[arrayLenght];
                Random rdn1 = new Random();
                for (int i = 0; i < arrayLenght; i++)
                {
                    array[i] = rdn1.Next();

                }
                //BubbleSotr(array, OriginalToUnsorted(array));
                //ShakeSort(array, OriginalToUnsorted(array));
                SortingTime(array);
                ArrayOutput(array);
            }
        }
        public delegate int[] DelegateSort(int[] unsortedArray);

        static public void SortingTime(int[] array)
        {
            // Создаем массив методов (делегатов)
            DelegateSort[] methodArray = new DelegateSort[]
            {
        BubbleSort,
        //ShakeSort,
        InsertionSort,
        //SelectionSort,
        //SheelSort,
        //BaseSort,
            };

            // Для каждого метода замеряем время выполнения
            foreach (var sortMethod in methodArray)
            {
                // Создаем копии массива для каждого теста
                int[] originalCopy = (int[])array.Clone();
                int[] unsortedCopy = (int[])array.Clone();

                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();

                // Вызываем метод сортировки
                int[] result = sortMethod(unsortedCopy);

                stopwatch.Stop();

                // Выводим время выполнения
                Console.WriteLine($"Метод {sortMethod.Method.Name}: {stopwatch.ElapsedMilliseconds} миллисекунд");
            }
        }
        static public int[] OriginalToUnsorted(int[] originalArray)
        {
            int[] unsortedArray = originalArray;
            return unsortedArray;
        }
        static public int[] UnsortedToSorted(int[] unsortedArray)
        {
            int[] sortedArray = unsortedArray;
            return sortedArray;
        }
        static public int[] BubbleSort(int[] unsortedArray)
        {

            //bool swapped;
            for (int i = 0; i < unsortedArray.Length; i++)
            {
                //swapped = false;
                for (int j = 0; j < unsortedArray.Length - i - 1; j++)
                {
                    if (unsortedArray[j] > unsortedArray[j + 1])
                    {
                        int temp = unsortedArray[j];
                        unsortedArray[j] = unsortedArray[j + 1];
                        unsortedArray[j + 1] = temp;
                        //swapped = true;
                    }
                }
            }

            //Console.WriteLine("Bubble");
            //Console.WriteLine(string.Join(", ", unsortedArray));
            return UnsortedToSorted(unsortedArray);
        }

        static public int[] ShakeSort(int[] unsortedArray)
        {
            bool swapped = true;
            int start = 0;
            int end = unsortedArray.Length - 1;

            while (swapped && start < end)
            {
                swapped = false;

                // Проход слева направо
                for (int i = start; i < end; i++)
                {
                    if (unsortedArray[i] > unsortedArray[i + 1])
                    {
                        // Обмен элементов
                        int temp = unsortedArray[i];
                        unsortedArray[i] = unsortedArray[i + 1];
                        unsortedArray[i + 1] = temp;
                        swapped = true;
                    }
                }

                // Если не было обменов, то массив уже отсортирован
                if (!swapped)
                    break;

                swapped = false;
                end--; // Уменьшаем end, так как самый большой элемент уже на месте

                // Проход справа налево
                for (int i = end; i > start; i--)
                {
                    if (unsortedArray[i] < unsortedArray[i - 1])
                    {
                        // Обмен элементов
                        int temp = unsortedArray[i];
                        unsortedArray[i] = unsortedArray[i - 1];
                        unsortedArray[i - 1] = temp;
                        swapped = true;
                    }
                }

                start++; // Увеличиваем start, так как самый маленький элемент уже на месте
            }

            //Console.WriteLine("Shake");
            //Console.WriteLine(string.Join(", ", unsortedArray));
            return unsortedArray; // Возвращаем отсортированный массив
        }
        static public int[] InsertionSort(int[] unsortedArray)
        {
            for (int i = 1; i < unsortedArray.Length; i++)
            {
                for (int j = i; j > 0 && unsortedArray[j - 1] > unsortedArray[j]; j--)
                {
                    int temp = unsortedArray[j];
                    unsortedArray[j] = unsortedArray[j - 1];
                    unsortedArray[j - 1] = temp;
                }
            }

            //Console.WriteLine("Insert");
            //Console.WriteLine(string.Join(", ", unsortedArray));
            return UnsortedToSorted(unsortedArray);
        }
        static public int[] SelectionSort(int[] unsortedArray)
        {
            for (int i = 0; i < unsortedArray.Length - 1; ++i)
            {
                int min = i;
                for (int j = i + 1; j < unsortedArray.Length; ++j)
                {
                    if (unsortedArray[j].CompareTo(unsortedArray[min]) < 0)
                    {
                        min = j;
                    }
                }

                var dummy = unsortedArray[i];
                unsortedArray[i] = unsortedArray[min];
                unsortedArray[min] = dummy;
            }
            Console.WriteLine("Selection");
            Console.WriteLine(string.Join(", ", unsortedArray));
            return UnsortedToSorted(unsortedArray);
        }
        static public int[] BaseSort(int[] unsortedArray){
            int[] orderedNumbers = (from i in unsortedArray
                                    orderby i descending
                                    select i).ToArray();
            return UnsortedToSorted(orderedNumbers);
        } 
        static public int[] SheelSort(int[] unsortedArray)
        {
            for (int i = unsortedArray.Length/2; i>0; i /=2)
            {
                for(int j = i; j< unsortedArray.Length; ++j)
                {
                    for(int k = j - i; k >= 0 && unsortedArray[k] > unsortedArray[k + i]; k -= i)
                    {
                        int temp = unsortedArray[k];
                        unsortedArray[k] = unsortedArray[k + i];
                        unsortedArray[k + i] = temp;
                    }
                }
            }
            Console.WriteLine("SheelSort");
            Console.WriteLine(string.Join(", ", unsortedArray));
            return UnsortedToSorted(unsortedArray);
        }
        static void ArrayOutput(int[] arrayOut)
        {
            if (arrayOut.Length < 11)
            {
                Console.WriteLine("Первоначальный массив");
                Console.WriteLine(string.Join(", ", arrayOut));
                
            }

            else
            {   
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
            }
        }

    }
}