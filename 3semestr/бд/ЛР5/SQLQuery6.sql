use UNIVER;
SELECT top 1 (select avg(NOTE) from PROGRESS
where PROGRESS.SUBJECT like '%нюХо%')[нюХо], 
(select avg(NOTE) from PROGRESS 
where PROGRESS.SUBJECT like '%ад%')[ад],
(select avg(NOTE) from PROGRESS
where PROGRESS.SUBJECT like '%ясад%')[ясад] from PROGRESS