use StudentManageDB
go
--插入数据
insert into Students (StudentName,Gender,Birthday,Age,StudentIdNo,PhoneNumber,StudentAddress,ClassId)
values('李小陆','女','1989-01-12',26,120229198901121314,'022-88997766','天津',1)

select * from Students  --查询Students数据表所有列
select StudentId,StudentName from Students  --查询表中的字段

--查询数据
use StudentManageDB
go
select StudentName,Gender,Age from Students where age <>22

--更新数据
use StudentManageDB
go
update Students set StudentName='张三',Gender='男',Age=28 where StudentId=10000
select * from Students

--删除数据(标识列继续增长)
use StudentManageDB
go
delete from Students where StudentId=10002
select * from Students

--删除数据(标识列重新编辑)
use StudentManageDB
go
truncate table Students
select * from Students




