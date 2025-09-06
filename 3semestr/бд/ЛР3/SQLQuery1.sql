use master
create database ÿ_MyBase
on primary
(name = N'MyBase_mdf', filename = N'D:\labs\3semestr\·‰\À–3\MyBase_mdf.mdf', size = 10240Kb, maxsize = UNLIMITED, filegrowth = 10240Kb),
filegroup My_BaseFG
(name = N'MyBase_fg', filename = N'D:\labs\3semestr\·‰\À–3\MyBase_ndf.ndf', size = 10240Kb, maxsize=1Gb, filegrowth=25%)
log on
(name = N'MyBase_log', filename = N'D:\labs\3semestr\·‰\À–3\MyBase_log.ldf', size =10240Kb, maxsize = 10Gb, filegrowth = 10%)