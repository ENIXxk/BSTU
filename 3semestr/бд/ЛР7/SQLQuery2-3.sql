use UNIVER;
Select g.PROFESSION as [Специальность], p.SUBJECT as [Предмет], AVG(p.NOTE) as [Средняя оценка]
FROM FACULTY f inner join GROUPS g on f.FACULTY = g.FACULTY
inner join STUDENT s on s.IDGROUP = g.IDGROUP
inner join PROGRESS p on p.IDSTUDENT = s.IDSTUDENT
where f.FACULTY = 'ТОВ'
GROUP BY CUBE(g.PROFESSION, p.SUBJECT);--ROLLUP
