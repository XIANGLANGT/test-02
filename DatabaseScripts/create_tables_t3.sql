--创建学院信息数据表
use StudentManageDB
go
if exists(select * from sysobjects where name = 'Students')
drop table Students
go
create table Students
(
  StudentId int identity(10000,1),--这是标识列--学号(从10000开始,递增1)[identity表示系统会自动生成，所以不会为空]
  StudentName varchar(20) not null,--姓名(20个字符)[not null表示不能为空]
  Gender char(2) not null,--性别(2个字符)
  Birthday datetime not null,--出生日期
  StudentIdNo numeric(18,0) not null,--身份证号(18位数字,小数点位数0)
  Age int not null,--年龄
  PhoneNumber varchar(50),--电话号码(50个字符)[没有写not null表示可以为空]
  StudentAddress varchar(500),--地址(500个字符)
  ClassId int not null   --班级外键
)
go

--创建班级表
if exists(select * from sysobjects where name='StudentClass')
drop table StudentClass
go
create table StudenClass
(
  ClassId int primary key,--主键--班级编号
  ClassName varchar(20) not null
)
go
--创建成绩表
if exists(select * from sysobjects where name='StudentList')
drop table StudentList
go
create table StudentList
(
  Id int identity(1,1)primary key,--这是标识列也是主键
  StudentId int not null,--学号外键
  CSharp int null,
  SQLServer int null,
  UpdateTime datetime not null --更新时间
)
go
--创建管理员表
if exists(select * from sysobjects where name='Admins')
drop table Admins
go
create table Admins
(
  LoignId int identity(1,1)primary key,--这是标识列也是主键
  LoginPwd varchar(20) not null,--登录密码
  AdminName varchar(20) not null
)
go

--添加相关约束(先加约束再加数据)
use StudentManageDB
go

----创建主键约束
if exists(select * from sysobjects where name='pk_StudentId')
alter table Students drop constraint pk_StudentId
alter table Students add constraint pk_StudentId primary key(StudentId)

----创建唯一约束
if exists(select * from sysobjects where name='up_StudentIdNo')
alter table Students drop constraint up_StudentIdNo
alter table Students
add constraint up_StudentIdNo unique (StudentIdNo)

----创建检查约束
if exists(select * from sysobjects where name='ck_Age')
alter table Students drop constraint ck_Age
alter table Students add constraint ck_Age check(Age between 18 and 30)  --将Age的范围约束在18到25之间

if exists(select * from sysobjects where name='ck_PhoneNumber')
alter table Students drop constraint ck_PhoneNumber
alter table Students add constraint ck_PhoneNumber check(len(PhoneNumber)=11)  --将PhoneNumber的长度约束为11位

--update Students set PhoneNumber='13099012876' where StudentId=10000   --将数据库已有数据进行更新，使其长度符合约束定义的11位

insert into Students (StudentName,Gender,Birthday,Age,StudentIdNo,PhoneNumber,StudentAddress,ClassId)
values('王梅','女','1991-05-16',22,120229199105160236,'13183122132',default,1)  
                 --StudentAddress添加默认约束后，不写StudentAddress列，或将StudentAddress的值写为default，都会显示默认的约束内容


----创建默认约束
if exists(select * from sysobjects where name='df_StudentAddress')
alter table Students drop constraint df_StudentAddress
alter table Students add constraint df_StudentAddress default('地址不详')for StudentAddress  --将PhoneNumber的长度约束为11位

insert into StudentClass (ClassId,ClassName) values (1,'软件1班')
----创建外键约束
if exists(select * from sysobjects where name='fk_classId')
alter table Students drop constraint fk_classId
alter table Students add constraint fk_classId foreign key(ClassId) references StudentClass(ClassId)


select * from Students
select * from StudentClass

