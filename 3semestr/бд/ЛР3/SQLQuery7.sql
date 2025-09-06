use Ш_MyBase;
create table ОТПУСКА(
ID_Сотрудник int primary key,
Период_отпуска date,
Вид_отпуска nvarchar(40),
Количество_дней_отпуска int
);