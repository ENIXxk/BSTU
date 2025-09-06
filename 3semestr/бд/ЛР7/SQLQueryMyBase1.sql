USE Ш_MyBase;

SELECT 
    s.Должность AS [Должность], 
    AVG(o.Количество_дней_отпуска) AS [Среднее количество дней отпуска]
FROM 
    СОТРУДНИКИ s 
INNER JOIN 
    ОТПУСКА o ON s.ID = o.ID_Сотрудник
GROUP BY 
    CUBE(s.Должность);