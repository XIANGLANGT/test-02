use StudentManageDB
go

--示例（查询基本语法构成）
select StudentId,StudentName,Gender  --查询内容
from Students                        --查询对象
where Gender='男'                    --过滤条件
order by StudentId DESC              --结果排序


select * from Students            --查询全部行和列

--查询部分行（条件：性别男，年龄大于22岁）
select StudentId,StudentName,Gender,Age 
from Students where Gender='男' and  Age>22   --多个条件使用and连接

--使用as或=重新命名字段
select StudentName as 姓名,Gender as 性别,年龄=Age 
from Students where Gender='男'  


--使用as或=重新命名字段
select 姓名=StudentName,地址和电话=StudentAddress+'('+PhoneNumber+')' 
from Students where Gender='女'


--插入空列
insert into StudentList(CSharp,SQLServer) values(10000,1)

--查询空列
select * from Students where StudentAddress is null


--使用常量列(查询结果会增加一列，只会显示在查询结果中，不会影响实际数据)
select StudentName as 姓名,Gender as 性别,年龄=Age,所在大学='天津大学'   --常量列为自定义内容
from Students where Gender='男' 


--查询时限制固定行数
select top 5 StudentName,Gender,Birthday from Students

--查询时按百分比返回行数
select top 20 percent StudentName,Gender,Birthday from Students

--查询结果 升序 排列
select StudentId,StudentName as 姓名,Age 
from Students where Age>22
order by StudentId ASC

--查询结果  降序  排列
select StudentId,StudentName as 姓名,Age 
from Students where Age>22
order by StudentId DESC  --后续还可以接不同的条件排序 ,Age DESC

--查询结果 多列-升降序 排列(当前一个条件相等时，自动按下一个条件排序)
select StudentId,StudentName as 姓名,Age 
from Students where Age>22
order by StudentId DESC,Age DESC

--模糊查询
select StudentId,StudentName,StudentAddress from Students
where StudentName like '%小%'

select StudentId,StudentName,StudentAddress from Students
where StudentAddress like '天津%'


--把某一字段中的值 在特定范围内 的记录查询出来
select * from Students
where Birthday between '1990-3-15' and '1991-5-16'

select StudentId,StudentName,Age from Students
where Age between 23 and 26


--把某一字段中内容与所列出的查询内容列表匹配的记录查询出来
select StudentName,Birthday,Age from Students
where Age in (23,26)

select StudentName,Birthday,Age from Students
where StudentName in ('李小明','李小陆')

--对某一列求总和
select SUM(Age) as 年龄求和 from Students


--对满足条件的记录总数求和
select 总人数=COUNT(*) from Students

--求最大值、最小值、平均值
select MAX(Age) as 年龄最大值,MIN(Age) as 年龄最小值 from Students
select 平均年龄=AVG(Age) from Students


--insert into StudentList (StudentId,CSharp,SQLServer,UpdateTime)
--values(10002,75,77,'2018-06-06')

select * from StudentClass
select * from Students
select * from StudentList
--内连接查询(类比于求两个数据表的交集)
select Students.StudentId,成绩=CSharp,StudentName,班级名=StudentClass.ClassName  
from Students 
inner join StudentClass on Students.ClassId=StudentClass.ClassId
inner join StudentList on Students.StudentId=StudentList.StudentId
where CSharp>89


--左连接 查询(以代码from后的数据表为主体进行查询)
select Students.StudentId,StudentName,Gender,成绩=CSharp from Students
left outer join StudentList on Students.StudentId=StudentList.StudentId
----where Gender='男'


--右 连接 查询(以代码join后的数据表为主体进行查询)
select Students.StudentId,StudentName,Gender,成绩=CSharp from Students
right outer join StudentList on Students.StudentId=StudentList.StudentId
----where Gender='男'


--分组汇总查询(group by分组)
select 班级=StudentClass.ClassName,人数=COUNT(*)
from Students
inner join StudentClass on Students.ClassId=StudentClass.ClassId
group by ClassName

select 班级=StudentClass.ClassName,人数=COUNT(*),最高成绩=MAX(CSharp)
from Students
inner join StudentClass on Students.ClassId=StudentClass.ClassId
inner join StudentList on Students.StudentId=StudentList.StudentId
group by ClassName


select * from StudentList
--分组统计筛选(having)
select 班级=StudentClass.ClassName,人数=COUNT(*),最高成绩=MAX(CSharp)
from Students
inner join StudentClass on Students.ClassId=StudentClass.ClassId
inner join StudentList on Students.StudentId=StudentList.StudentId
group by ClassName
having AVG(CSharp)>=85


--在知道哪个字段重复的情况
select StudentId,人数=COUNT(*) from StudentList group by StudentId having COUNT(*)>1
--查询所有重复的记录
----方法一
select * from StudentList
where StudentId in(select StudentId from StudentList group by StudentId having COUNT(*)>1)
order by StudentId
----方法二
select * from StudentList
where (select COUNT(*) from StudentList s where s.StudentId=StudentList.StudentId)>1
order by StudentId









