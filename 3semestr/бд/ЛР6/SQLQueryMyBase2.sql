USE Ш_MyBase;

SELECT 
    [Диапазоны отпусков], 
    [Количество]
FROM (
    SELECT
        CASE
            WHEN Количество_дней_отпуска BETWEEN 1 AND 3 THEN 'Короткий отпуск'
            WHEN Количество_дней_отпуска BETWEEN 4 AND 10 THEN 'Средний отпуск'
            WHEN Количество_дней_отпуска > 10 THEN 'Долгий отпуск'
            ELSE 'Без отпуска'
        END AS [Диапазоны отпусков],
        COUNT(*) AS [Количество]
    FROM 
        ОТПУСКА
    GROUP BY
        CASE
            WHEN Количество_дней_отпуска BETWEEN 1 AND 3 THEN 'Короткий отпуск'
            WHEN Количество_дней_отпуска BETWEEN 4 AND 10 THEN 'Средний отпуск'
            WHEN Количество_дней_отпуска > 10 THEN 'Долгий отпуск'
            ELSE 'Без отпуска'
        END
) AS A
ORDER BY
    CASE [Диапазоны отпусков]
        WHEN 'Долгий отпуск' THEN 1
        WHEN 'Средний отпуск' THEN 2
        WHEN 'Короткий отпуск' THEN 3
        ELSE 4
    END;