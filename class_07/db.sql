create database college
use college

create table students(
Id int  primary key identity(001,1),
Name varchar(30),
Age int,
Stdaddresss text
)