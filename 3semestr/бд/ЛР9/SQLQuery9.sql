use UNIVER;
begin try
update PROGRESS set NOTE = 'удовлетворительно' where NOTE between 4 and 6
end try
begin catch
print ERROR_NUMBER() -- код
print ERROR_MESSAGE() -- сообщение
print ERROR_LINE() -- строка
print ERROR_PROCEDURE() -- имя 
print ERROR_SEVERITY() -- серьезность
print ERROR_STATE() -- метка
end catch