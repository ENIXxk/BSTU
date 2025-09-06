use Ш_MyBase;
create table СОТРУДНИКИ(
ID int primary key,
Фамилия_сотрудника nvarchar(30),
Имя nvarchar(30),
Отчество nvarchar(30),
Семейное_положение nvarchar(20),
Дата_рождения Date,
Пол nvarchar(10),
Отдел nvarchar(25),
Должность nvarchar(30)) on My_BaseFG;

create table ОТПУСКА(
ID_Опуска int primary key,
ID_Сотрудник int foreign key references СОТРУДНИКИ (ID),
Период_отпуска date,
Вид_отпуска nvarchar(40),
Количество_дней_отпуска int
) on My_BaseFG;

create table Адреса(
ID_Сотрудник int primary key foreign key references СОТРУДНИКИ (ID),
Город nvarchar(20),
Улица nvarchar(20),
Номер_дома int,
Квартира nvarchar(5)
) on My_BaseFG
