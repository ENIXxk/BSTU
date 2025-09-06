use UNIVER;
go
Create view [Преподаватель]
as select t.TEACHER_NAME [Имя], t.TEACHER[Код преподавателя], t.PULPIT[Кафедра], t.GENDER[Пол] from TEACHER t
go
Select * from [Преподаватель]

