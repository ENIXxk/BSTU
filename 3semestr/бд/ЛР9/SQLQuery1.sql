declare @first char(1) = 'f',
@second varchar(20) = 'some string',
@date datetime,
@leakedtime time,
@normal int,
@small smallint,
@tiny tinyint,
@numrc numeric(12, 5)
set @date = '2024-11-28T23:43:00';
set @leakedtime = '23:30:00';
set @normal = 124567;
set @small = 12345;
select @tiny = 123;
set @numrc = 1234.56789;
select @first первая, @second вторая, @date дата;
print 'время = ' + cast(@leakedtime as varchar(20));
print 'маленький инт = ' + cast(@small as varchar(30));
print 'очень маленький инт = ' + cast(@tiny as varchar(30));

