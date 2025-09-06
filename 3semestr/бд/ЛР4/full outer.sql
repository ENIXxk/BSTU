USE UNIVER;

SELECT * from PULPIT R left outer join TEACHER L
on R.PULPIT = L.PULPIT
where L.TEACHER IS NOT NULL

SELECT * from TEACHER L right outer join PULPIT R
on R.PULPIT = L.PULPIT
where L.TEACHER is null

SELECT * from PULPIT R full outer join TEACHER L
on L.PULPIT = R.PULPIT
where L.TEACHER is not null