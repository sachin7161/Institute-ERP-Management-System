create database hospital;

use hospital;

create table patients(
patientId int primary key,
name varchar(50),
age int,
gender varchar(50),
adminssiondate date);

create table doctor(
id int primary key,
name varchar (50),
specilization varchar(50));

create table appointment (
appointmentid int primary key,
patientid int,
doctorid int,
appintmentdate date,
diagnosis varchar(100),
FOREIGN key (patientid) REFERENCES patients(patientid));

insert into patients values (1, 'sachin kalel', 28,'male','2025-07-10');
insert into patients values (2, 'sneha patil', 25 , 'female', '2025-04-10');

insert into doctor values ( 101, 'dr deshmukha', 'caredologist');
insert into doctor values (102, 'dr joshi', 'nurologist');
insert into appointment values (201, 1, 101,'2025-07-10','chest pain');
insert into appointment values (202,2, 102, '2025-04-10', 'headache');

select * from patients;
select *from doctor;
select *from appointment;

select name, specilization from doctor;

select p.name as patient, d.name as doctor,
a.diagnosis
from appointment a 
join patients p on a.patientid= p.patientId
join doctor d on a.doctorid=d.id;