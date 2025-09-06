use UNIVER;
SELECT 
    [Диапазоны оценок], 
    [Количество]
FROM (
    SELECT
        CASE
            WHEN NOTE BETWEEN 1 AND 3 THEN 'Оценка ниже 4'
            WHEN NOTE BETWEEN 3 AND 6 THEN 'Оценка от 4 до 6'
			WHEN NOTE BETWEEN 6 and 10 THEN 'Оценка от 7 до 10'
            ELSE 'Другие оценки'
        END AS [Диапазоны оценок],
        COUNT(*) AS [Количество]
    FROM PROGRESS
    GROUP BY
        CASE
            WHEN NOTE BETWEEN 1 AND 3 THEN 'Оценка ниже 4'
            WHEN NOTE BETWEEN 3 AND 6 THEN 'Оценка от 4 до 6'
			WHEN NOTE BETWEEN 6 and 10 THEN 'Оценка от 7 до 10'
            ELSE 'Другие оценки'
        END
) AS A
ORDER BY
    CASE [Диапазоны оценок]
        WHEN 'Оценка от 7 до 10' THEN 1
		WHEN 'Оценка от 4 до 6' THEN 2
        WHEN 'Оценка ниже 4' THEN 3
        ELSE 4
    END DESC;