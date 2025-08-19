use master
go
--判断当前数据库是否存在(使用drop删除后数据库将不可恢复，谨慎使用)
if exists(select * from sysdatabases where name = 'StudentManageDB')
drop database StudentManageDB
go
--创建数据库
create database StudentManageDB
on primary
(
  name = 'StudentManageDB_data',--数据库文件的逻辑名
  filename = 'D:\Microsoft Visual Studio\DB\StudentManageDB_data.mdf',--数据库物理文件名（绝对路径）
  size = 10MB,--数据库文件初始大小
  filegrowth = 5MB --数据文件增长量
)
,
(
  name = 'StudentManageDB_data1',--数据库文件的逻辑名
  filename = 'D:\Microsoft Visual Studio\DB\StudentManageDB_data1.ndf',--数据库物理文件名（绝对路径）
  size = 10MB,--数据库文件初始大小
  filegrowth = 5MB --数据文件增长量
)
--创建日志文件
Log on
(
  name = 'StudentManageDB_log',
  filename = 'D:\Microsoft Visual Studio\DB\StudentManageDB_log.ldf',
  size = 5MB,
  filegrowth = 2MB
)
,
(
  name = 'StudentManageDB_log1',
  filename = 'D:\Microsoft Visual Studio\DB\StudentManageDB_log1.ldf',
  size = 5MB,
  filegrowth = 2MB
)
go