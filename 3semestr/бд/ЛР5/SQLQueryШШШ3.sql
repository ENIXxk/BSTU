use Ш_MyBase;
SELECT Фамилия_сотрудника, Имя, Отчество
FROM СОТРУДНИКИ
WHERE NOT EXISTS (SELECT * FROM ОТПУСКА WHERE СОТРУДНИКИ.ID = ОТПУСКА.ID_Сотрудник)