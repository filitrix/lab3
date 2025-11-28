
class Program
{
    static void Main()
    {
        int count = 0;

        for (int ticketNumber = 0; ticketNumber <= 999999; ticketNumber++)
        {
            // Преобразуем номер билета в строку с ведущими нулями
            string ticketStr = ticketNumber.ToString("D6");

            // Получаем цифры
            int digit1 = ticketStr[0] - '0';
            int digit2 = ticketStr[1] - '0';
            int digit3 = ticketStr[2] - '0';
            int digit4 = ticketStr[3] - '0';
            int digit5 = ticketStr[4] - '0';
            int digit6 = ticketStr[5] - '0';

            int sumFirstThree = digit1 + digit2 + digit3;
            int sumLastThree = digit4 + digit5 + digit6;

            // Проверяем условие
            if (sumFirstThree == sumLastThree && sumFirstThree == 13)
            {
                count++;
            }
        }

        Console.WriteLine($"Количество счастливых билетов, сумма цифр которых равна 13: {count}");
    }
}
