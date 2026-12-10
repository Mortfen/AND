// AND-перцептрон: один нейрон Розенблатта, обучается правилу «И»


using System;


        // Таблица истинности AND: каждая строка {x1, x2, правильный ответ}
        int[,] data = {
            { 0, 0, 0 },
            { 0, 1, 0 },
            { 1, 0, 0 },
            { 1, 1, 1 }
        };

        double w1 = 0, w2 = 0, b = 0;   // веса и смещение — стартуем с нуля
        double eta = 0.1;               // скорость обучения

        // Внешний цикл: эпохи — полные проходы по всей таблице
        for (int epoch = 1; epoch <= 20; epoch++)
        {
            int errors = 0;

            // Внутренний цикл: строки таблицы по одной
            for (int i = 0; i < 4; i++)
            {
                double x1 = data[i, 0];
                double x2 = data[i, 1];
                double t = data[i, 2];          // target — правильный ответ

                double z = w1 * x1 + w2 * x2 + b; // 1) взвешенная сумма
                int y = (z > 0) ? 1 : 0;         // 2) порог: ответ нейрона

                int err = (int)(t - y);          // 3) ошибка: 0 / +1 / -1
                if (err != 0) errors++;

                w1 += eta * err * x1;             // 4) правило Розенблатта
                w2 += eta * err * x2;
                b += eta * err;
            }

            Console.WriteLine($"эпоха {epoch}: ошибок {errors}, w1={w1:F2}, w2={w2:F2}, b={b:F2}");

            if (errors == 0) break;// остановка обучения 
        }

        // Проверка на тех же данных: что отвечает обученный нейрон
        Console.WriteLine();
        Console.WriteLine("Проверка:");
        for (int i = 0; i < 4; i++)
        {
            double z = w1 * data[i, 0] + w2 * data[i, 1] + b;
            int y = (z > 0) ? 1 : 0;
            Console.WriteLine($"{data[i, 0]} И {data[i, 1]} = {y} (верно: {data[i, 2]})");
        }
 
