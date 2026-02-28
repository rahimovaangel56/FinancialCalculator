using System;
using System.Globalization;

namespace FinancialCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("═══════════════════════════════════════");
                Console.WriteLine("         ФИНАНСОВЫЙ КАЛЬКУЛЯТОР        ");
                Console.WriteLine("═══════════════════════════════════════");
                Console.WriteLine("1. Расчет кредита");
                Console.WriteLine("2. Конвертер валют");
                Console.WriteLine("3. Калькулятор вкладов");
                Console.WriteLine("4. Выход");
                Console.WriteLine("───────────────────────────────────────");
                Console.Write("Выберите опцию: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreditCalculator();
                        break;
                    case "2":
                        CurrencyConverter();
                        break;
                    case "3":
                        DepositCalculator();
                        break;
                    case "4":
                        Console.WriteLine("Программа завершена. До свидания!");
                        return;
                    default:
                        Console.WriteLine("Ошибка: Неверный выбор. Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void CreditCalculator()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("           РАСЧЕТ КРЕДИТА              ");
            Console.WriteLine("═══════════════════════════════════════");

            try
            {
                Console.Write("Введите сумму кредита (руб): ");
                decimal amount = decimal.Parse(Console.ReadLine().Replace('.', ','));

                Console.Write("Введите срок кредита (месяцев): ");
                int months = int.Parse(Console.ReadLine());

                Console.Write("Введите процентную ставку (% годовых): ");
                decimal rate = decimal.Parse(Console.ReadLine().Replace('.', ','));

                if (amount <= 0 || months <= 0 || rate <= 0)
                {
                    Console.WriteLine("\nОшибка: Все значения должны быть положительными числами!");
                    Console.ReadKey();
                    return;
                }

                decimal monthlyRate = rate / 12 / 100;
                decimal annuityFactor = (decimal)(Math.Pow(1 + (double)monthlyRate, months) * (double)monthlyRate) /
                                       (decimal)(Math.Pow(1 + (double)monthlyRate, months) - 1);
                decimal monthlyPayment = amount * annuityFactor;
                decimal totalAmount = monthlyPayment * months;
                decimal overpayment = totalAmount - amount;

                Console.WriteLine("\n═══════════════════════════════════════");
                Console.WriteLine("            РЕЗУЛЬТАТЫ                  ");
                Console.WriteLine("───────────────────────────────────────");
                Console.WriteLine($"Ежемесячный платеж: {monthlyPayment:F2} руб.");
                Console.WriteLine($"Общая сумма выплат: {totalAmount:F2} руб.");
                Console.WriteLine($"Переплата по кредиту: {overpayment:F2} руб.");
                Console.WriteLine("═══════════════════════════════════════");
            }
            catch (FormatException)
            {
                Console.WriteLine("\nОшибка: Введены некорректные данные!");
            }

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        static void CurrencyConverter()
        {
            const decimal USD_to_RUB = 90.0m;
            const decimal EUR_to_RUB = 98.5m;
            const decimal EUR_to_USD = 1.09m;
            const decimal USD_to_EUR = 1 / EUR_to_USD;

            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("           КОНВЕРТЕР ВАЛЮТ             ");
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("Доступные валюты: RUB, USD, EUR");
            Console.WriteLine("───────────────────────────────────────");

            try
            {
                Console.Write("Введите исходную валюту (RUB/USD/EUR): ");
                string fromCurrency = Console.ReadLine().ToUpper();

                Console.Write("Введите целевую валюту (RUB/USD/EUR): ");
                string toCurrency = Console.ReadLine().ToUpper();

                Console.Write("Введите сумму для конвертации: ");
                decimal amount = decimal.Parse(Console.ReadLine().Replace('.', ','));

                if (amount <= 0)
                {
                    Console.WriteLine("\nОшибка: Сумма должна быть положительной!");
                    Console.ReadKey();
                    return;
                }

                decimal result = 0;
                string conversionPath = "";

                if (fromCurrency == toCurrency)
                {
                    result = amount;
                    conversionPath = $"{amount} {fromCurrency} = {amount} {toCurrency}";
                }
                else if (fromCurrency == "RUB" && toCurrency == "USD")
                {
                    result = amount / USD_to_RUB;
                    conversionPath = $"{amount} RUB = {result:F2} USD";
                }
                else if (fromCurrency == "RUB" && toCurrency == "EUR")
                {
                    result = amount / EUR_to_RUB;
                    conversionPath = $"{amount} RUB = {result:F2} EUR";
                }
                else if (fromCurrency == "USD" && toCurrency == "RUB")
                {
                    result = amount * USD_to_RUB;
                    conversionPath = $"{amount} USD = {result:F2} RUB";
                }
                else if (fromCurrency == "USD" && toCurrency == "EUR")
                {
                    result = amount * USD_to_EUR;
                    conversionPath = $"{amount} USD = {result:F2} EUR";
                }
                else if (fromCurrency == "EUR" && toCurrency == "RUB")
                {
                    result = amount * EUR_to_RUB;
                    conversionPath = $"{amount} EUR = {result:F2} RUB";
                }
                else if (fromCurrency == "EUR" && toCurrency == "USD")
                {
                    result = amount * EUR_to_USD;
                    conversionPath = $"{amount} EUR = {result:F2} USD";
                }
                else
                {
                    Console.WriteLine("\nОшибка: Неподдерживаемая пара валют!");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine("\n═══════════════════════════════════════");
                Console.WriteLine("            РЕЗУЛЬТАТ                   ");
                Console.WriteLine("───────────────────────────────────────");
                Console.WriteLine(conversionPath);
                Console.WriteLine("═══════════════════════════════════════");
            }
            catch (FormatException)
            {
                Console.WriteLine("\nОшибка: Введены некорректные данные!");
            }

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        static void DepositCalculator()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine("         КАЛЬКУЛЯТОР ВКЛАДОВ           ");
            Console.WriteLine("═══════════════════════════════════════");

            try
            {
                Console.Write("Введите сумму вклада (руб): ");
                decimal amount = decimal.Parse(Console.ReadLine().Replace('.', ','));

                Console.Write("Введите срок вклада (месяцев): ");
                int months = int.Parse(Console.ReadLine());

                Console.Write("Введите процентную ставку (% годовых): ");
                decimal rate = decimal.Parse(Console.ReadLine().Replace('.', ','));

                Console.Write("Тип вклада (1 - без капитализации, 2 - с капитализацией): ");
                string depositType = Console.ReadLine();

                if (amount <= 0 || months <= 0 || rate <= 0)
                {
                    Console.WriteLine("\nОшибка: Все значения должны быть положительными числами!");
                    Console.ReadKey();
                    return;
                }

                decimal income = 0;
                decimal totalAmount = 0;

                if (depositType == "1") 
                {
                    income = amount * rate * months / 12 / 100;
                    totalAmount = amount + income;

                    Console.WriteLine("\n═══════════════════════════════════════");
                    Console.WriteLine("     ВКЛАД БЕЗ КАПИТАЛИЗАЦИИ            ");
                }
                else if (depositType == "2") 
                {
                    decimal monthlyRate = rate / 12 / 100;
                    totalAmount = amount * (decimal)Math.Pow(1 + (double)monthlyRate, months);
                    income = totalAmount - amount;

                    Console.WriteLine("\n═══════════════════════════════════════");
                    Console.WriteLine("       ВКЛАД С КАПИТАЛИЗАЦИЕЙ           ");
                }
                else
                {
                    Console.WriteLine("\nОшибка: Неверный тип вклада!");
                    Console.ReadKey();
                    return;
                }

                Console.WriteLine("───────────────────────────────────────");
                Console.WriteLine($"Доход по вкладу: {income:F2} руб.");
                Console.WriteLine($"Итоговая сумма: {totalAmount:F2} руб.");
                Console.WriteLine("═══════════════════════════════════════");
            }
            catch (FormatException)
            {
                Console.WriteLine("\nОшибка: Введены некорректные данные!");
            }

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }
    }
}