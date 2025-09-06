USE UNIVER;

SELECT 
    f.FACULTY AS [факультет], 
    g.PROFESSION AS [специальность], 
    g.YEAR_FIRST AS [год поступлени€], 
	p.SUBJECT AS [предмет], 
    ROUND(AVG(CAST(p.NOTE AS DECIMAL(10, 2))), 2) AS [средн€€ оценка]
FROM 
    FACULTY f 
INNER JOIN 
    GROUPS g ON g.FACULTY = f.FACULTY
INNER JOIN 
    STUDENT s ON g.IDGROUP = s.IDGROUP
INNER JOIN 
    PROGRESS p ON s.IDSTUDENT = p.IDSTUDENT
	WHERE p.SUBJECT in ('ќјиѕ','—”Ѕƒ')
GROUP BY 
    f.FACULTY, g.PROFESSION, g.YEAR_FIRST, p.SUBJECT
ORDER BY 
    [средн€€ оценка] DESC;