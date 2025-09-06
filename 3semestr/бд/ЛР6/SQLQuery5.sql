use UNIVER;
SELECT f.FACULTY as [факультет], g.PROFESSION as [специальность], p.SUBJECT as [предмет], ROUND(AVG(CAST(p.NOTE as decimal(10,2))), 2) as [средн€€ оценка]
from FACULTY f inner join GROUPS g on g.FACULTY = f.FACULTY
inner join STUDENT s on s.IDGROUP = g.IDGROUP
inner join PROGRESS p on p.IDSTUDENT = s.IDSTUDENT
where f.FACULTY in ('“ќ¬')
group by g.PROFESSION, p.SUBJECT, f.FACULTY
order by [средн€€ оценка] desc;