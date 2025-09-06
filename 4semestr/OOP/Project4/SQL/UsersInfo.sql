use GameStoreWPF;
create table UsersInfo(UserId int foreign key references Users(IdU),
Name varchar(30),
Second_Name varchar(30),
Phone_Number varchar(12))
select * from Users;
insert into UsersInfo(UserId, Name, Second_Name, Phone_Number) 
values (1, 'High', 'Five', '80337216736');
