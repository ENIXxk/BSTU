declare @FacultyID varchar(5) = 'ИТ';

select 
    p.IDSTUDENT [Номер студента],
    p.NOTE [Оценка студента],
    case
        when NOTE >= 8 THEN 'Отлично'
        when NOTE >= 6 THEN 'Хорошо'
        when NOTE >= 4 THEN 'Удовлетворительно'
        ELSE 'Провал'
    end as [Оценки словесно]
FROM 
    PROGRESS p inner join STUDENT s on p.IDSTUDENT = s.IDSTUDENT
	inner join GROUPS g on g.IDGROUP = s.IDGROUP
	inner join FACULTY f on f.FACULTY = g.FACULTY 
WHERE 
    f.FACULTY = @FacultyID;