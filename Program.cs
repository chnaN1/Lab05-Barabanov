using System;
using System.Linq;

namespace Lab05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Шаг 1. Несколько значений в одном case:");

            int dayNumber = 5;
            switch (dayNumber)
            {
                case 5 or 6 or 7:
                    Console.WriteLine("Выходной");
                    break;
                default:
                    Console.WriteLine("Рабочий день");
                    break;
            }
            Console.WriteLine();

            Console.WriteLine("Шаг 2. Диапазоны через and:");

            int score = 85;
            switch (score)
            {
                case >= 80 and <= 100:
                    Console.WriteLine("Отлично");
                    break;
                case >= 60 and <= 79:
                    Console.WriteLine("Хорошо");
                    break;
                case >= 40 and <= 59:
                    Console.WriteLine("Удовлетворительно");
                    break;
                case >= 0 and <= 39:
                    Console.WriteLine("Неудовлетворительно");
                    break;
                default:
                    Console.WriteLine("Неверное значение");
                    break;
            }
            Console.WriteLine();

            Console.WriteLine("Шаг 3. switch expression:");

            int temperature = 22;
            string temperatureCategory = temperature switch
            {
                < 0 => "Мороз",
                >= 0 and <= 14 => "Прохладно",
                >= 15 and <= 24 => "Комфортно",
                >= 25 and <= 34 => "Жарко",
                _ => "Очень жарко"
            };
            Console.WriteLine($"Температура {temperature}: {temperatureCategory}");
            Console.WriteLine();

            Console.WriteLine("Шаг 4. not и when:");

            string role = "teacher";
            string access = role switch
            {
                "admin" => "Полный доступ",
                "teacher" => "Доступ преподавателя",
                not "admin" => "Ограниченный доступ"
            };
            Console.WriteLine($"Роль {role}: {access}");

            int visitorAge = 20;
            bool hasTicket = false;
            string entry = visitorAge switch
            {
                < 18 => "Возраст не подходит",
                >= 18 when hasTicket => "Вход разрешён",
                >= 18 => "Нет билета"
            };
            Console.WriteLine($"Возраст {visitorAge}, билет {hasTicket}: {entry}");
            Console.WriteLine();

            Console.WriteLine("Шаг 5. goto case:");

            int level = 2;
            switch (level)
            {
                case 3:
                    Console.WriteLine("Высокий уровень");
                    break;
                case 2:
                    Console.WriteLine("Средний уровень");
                    goto case 1;
                case 1:
                    Console.WriteLine("Базовый уровень");
                    break;
            }
            Console.WriteLine();

            Console.WriteLine("Задача А. Время года:");

            int month = 7;
            string season = month switch
            {
                12 or 1 or 2 => "Зима",
                3 or 4 or 5 => "Весна",
                6 or 7 or 8 => "Лето",
                9 or 10 or 11 => "Осень",
                _ => "Неверный месяц"
            };
            Console.WriteLine($"Месяц {month}: {season}");
            Console.WriteLine();

            Console.WriteLine("Задача Б. Категория возраста:");

            int personAge = 30;
            string ageCategory = personAge switch
            {
                < 0 => "Ошибка",
                >= 0 and <= 6 => "Ребёнок",
                >= 7 and <= 17 => "Подросток",
                >= 18 and <= 64 => "Взрослый",
                _ => "Пенсионер"
            };
            Console.WriteLine($"Возраст {personAge}: {ageCategory}");
            Console.WriteLine();

            Console.WriteLine("Дополнительное задание. Размер числа:");

            int number = 42;
            string numberSize = number switch
            {
                < 0 => "Отрицательное",
                1 or 2 or 3 => "Маленькое число",
                >= 0 and <= 9 => "Однозначное",
                >= 10 and <= 99 => "Двузначное",
                _ => "Трёхзначное или больше"
            };
            Console.WriteLine($"Число {number}: {numberSize}");
            Console.WriteLine();

            Console.WriteLine("Индивидуальный вариант:");

            Console.Write("Введите свою фамилию: ");
            string surname = Console.ReadLine()!.Trim();

            if (string.IsNullOrEmpty(surname))
            {
                Console.WriteLine("Фамилия не введена. Завершение работы.");
                return;
            }

            Random rnd = new(surname.Sum(c => c) + DateTime.Now.DayOfYear);

            var assigned = Enumerable.Range(1, 10)
                .OrderBy(_ => rnd.Next())
                .Take(2)
                .OrderBy(x => x)
                .ToList();

            Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");
            Console.WriteLine();

            RunVariant(assigned[0]);
            RunVariant(assigned[1]);
        }

        static void RunVariant(int number)
        {
            switch (number)
            {
                case 1:
                    Variant1();
                    break;
                case 2:
                    Variant2();
                    break;
                case 3:
                    Variant3();
                    break;
                case 4:
                    Variant4();
                    break;
                case 5:
                    Variant5();
                    break;
                case 6:
                    Variant6();
                    break;
                case 7:
                    Variant7();
                    break;
                case 8:
                    Variant8();
                    break;
                case 9:
                    Variant9();
                    break;
                case 10:
                    Variant10();
                    break;
            }
        }

        static void Variant1()
        {
            Console.WriteLine("Вариант 1. Время года по месяцу:");

            Console.Write("Введите номер месяца (1-12): ");
            int month = int.Parse(Console.ReadLine() ?? "");

            string season = month switch
            {
                12 or 1 or 2 => "Зима",
                3 or 4 or 5 => "Весна",
                6 or 7 or 8 => "Лето",
                9 or 10 or 11 => "Осень",
                _ => "Неверный месяц"
            };

            Console.WriteLine(season);
            Console.WriteLine();
        }

        static void Variant2()
        {
            Console.WriteLine("Вариант 2. Категория результата:");

            Console.Write("Введите число от 0 до 100: ");
            int score = int.Parse(Console.ReadLine() ?? "");

            string category = score switch
            {
                >= 0 and <= 39 => "Неудовлетворительно",
                >= 40 and <= 59 => "Удовлетворительно",
                >= 60 and <= 79 => "Хорошо",
                >= 80 and <= 100 => "Отлично",
                _ => "Ошибка"
            };

            Console.WriteLine(category);
            Console.WriteLine();
        }

        static void Variant3()
        {
            Console.WriteLine("Вариант 3. Режим работы магазина:");

            Console.Write("Введите день недели: ");
            string day = (Console.ReadLine() ?? "").Trim().ToLower();

            string schedule = day switch
            {
                "понедельник" or "вторник" or "среда" or "четверг" or "пятница"
                    or "monday" or "tuesday" or "wednesday" or "thursday" or "friday"
                    or "ponedelnik" or "vtornik" or "sreda" or "chetverg" or "pyatnitsa"
                    or "mon" or "tue" or "wed" or "thu" or "fri" => "9:00-21:00",
                "суббота" or "saturday" or "subbota" or "sat" or "sb" => "10:00-20:00",
                "воскресенье" or "sunday" or "voskresenye" or "sun" or "vs" => "10:00-18:00",
                _ => "День не распознан"
            };

            Console.WriteLine(schedule);
            Console.WriteLine();
        }

        static void Variant4()
        {
            Console.WriteLine("Вариант 4. Стоимость напитка:");

            Console.Write("Размер напитка (S, M, L): ");
            string size = (Console.ReadLine() ?? "").Trim().ToUpper();

            int price = size switch
            {
                "S" => 150,
                "M" => 200,
                "L" => 250,
                _ => 0
            };

            if (price == 0)
            {
                Console.WriteLine("Неизвестный размер");
            }
            else
            {
                Console.Write("Есть студенческая скидка (1 - да, 0 - нет): ");
                int discountInput = int.Parse(Console.ReadLine() ?? "");

                if (discountInput == 1)
                {
                    price = price - price / 10;
                    Console.WriteLine($"Цена со скидкой 10%: {price} руб.");
                }
                else
                {
                    Console.WriteLine($"Цена: {price} руб.");
                }
            }

            Console.WriteLine();
        }

        static void Variant5()
        {
            Console.WriteLine("Вариант 5. Рекомендация по температуре:");

            Console.Write("Введите температуру: ");
            int temperature = int.Parse(Console.ReadLine() ?? "");

            string advice = temperature switch
            {
                < 0 => "Мороз",
                >= 0 and <= 9 => "Прохладно",
                >= 10 and <= 19 => "Комфортно",
                >= 20 and <= 29 => "Тепло",
                _ => "Жарко"
            };

            Console.WriteLine(advice);
            Console.WriteLine();
        }

        static void Variant6()
        {
            Console.WriteLine("Вариант 6. Доступ в систему:");

            Console.Write("Введите роль (admin, teacher, user): ");
            string role = (Console.ReadLine() ?? "").Trim().ToLower();

            Console.Write("Аккаунт подтверждён (1 - да, 0 - нет): ");
            int confirmInput = int.Parse(Console.ReadLine() ?? "");
            bool isConfirmed = confirmInput == 1;

            string access = role switch
            {
                "admin" => "Полный доступ",
                "teacher" when !isConfirmed => "Требуется подтверждение",
                "teacher" => "Доступ преподавателя",
                "user" => "Ограниченный доступ",
                _ => "Доступ запрещён"
            };

            Console.WriteLine(access);
            Console.WriteLine();
        }

        static void Variant7()
        {
            Console.WriteLine("Вариант 7. Уровень игрока:");

            Console.Write("Введите количество очков: ");
            int points = int.Parse(Console.ReadLine() ?? "");

            string rank = points switch
            {
                < 0 => "Ошибка",
                >= 0 and <= 999 => "Новичок",
                >= 1000 and <= 4999 => "Опытный",
                >= 5000 and <= 9999 => "Продвинутый",
                _ => "Мастер"
            };

            Console.WriteLine(rank);
            Console.WriteLine();
        }

        static void Variant8()
        {
            Console.WriteLine("Вариант 8. Тип транспорта:");

            Console.Write("Введите транспорт (автобус, метро, такси): ");
            string transport = (Console.ReadLine() ?? "").Trim().ToLower();

            string kind = transport switch
            {
                "автобус" or "bus" or "avtobus" => "Наземный транспорт",
                "метро" or "metro" => "Подземный транспорт",
                "такси" or "taxi" or "taksi" => "Индивидуальный транспорт",
                _ => "Неизвестный транспорт"
            };

            Console.WriteLine(kind);
            Console.WriteLine();
        }

        static void Variant9()
        {
            Console.WriteLine("Вариант 9. Тариф по времени:");

            Console.Write("Введите час (0-23): ");
            int hour = int.Parse(Console.ReadLine() ?? "");

            string tariff = hour switch
            {
                >= 0 and <= 5 => "Ночной тариф",
                >= 6 and <= 9 => "Утренний тариф",
                >= 10 and <= 17 => "Дневной тариф",
                >= 18 and <= 23 => "Вечерний тариф",
                _ => "Неверный час"
            };

            Console.WriteLine(tariff);
            Console.WriteLine();
        }

        static void Variant10()
        {
            Console.WriteLine("Вариант 10. Проверка билета:");

            Console.Write("Введите возраст: ");
            int age = int.Parse(Console.ReadLine() ?? "");

            Console.Write("Есть билет (1 - да, 0 - нет): ");
            int ticketInput = int.Parse(Console.ReadLine() ?? "");
            bool hasTicket = ticketInput == 1;

            string result = age switch
            {
                < 18 => "Возраст не подходит",
                >= 18 when hasTicket => "Вход разрешён",
                >= 18 => "Нет билета"
            };

            Console.WriteLine(result);
            Console.WriteLine();
        }
    }
}
