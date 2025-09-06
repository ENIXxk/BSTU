use UNIVER;
Select p1.SUBJECT as [предмет], p1.NOTE as [оценка],
(Select count(IDSTUDENT) as [количество студентов]
from PROGRESS p2
where p2.SUBJECT = p1.SUBJECT
and p2.NOTE = p1.NOTE)
from PROGRESS p1
group by SUBJECT, NOTE
having NOTE = 8 or NOTE = 9
