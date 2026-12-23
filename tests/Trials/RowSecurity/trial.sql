-- Trial 2 (T010, T-05): the cost of row-level security on 5 million rows and 1,400 companies.
set nocount on;
use master;
if db_id('ErpTrial_Rls') is not null begin alter database ErpTrial_Rls set single_user with rollback immediate; drop database ErpTrial_Rls; end
create database ErpTrial_Rls;
go
alter database ErpTrial_Rls set recovery simple;
go
use ErpTrial_Rls;
go
create table dbo.Doc (TenantId int not null, Id bigint not null, BranchId bigint not null, Day date not null, Amount decimal(19,4) not null, Note nvarchar(100) not null,
  constraint PK_Doc primary key clustered (TenantId, Id));
go
insert dbo.Doc with (tablock)
select n % 1400 + 1, n, n % 7, dateadd(day, -(n % 365), '2026-12-01'), n % 9000, replicate(N'x', 60)
from (select top (5000000) row_number() over (order by (select 1)) n from sys.all_columns a cross join sys.all_columns b cross join sys.all_columns c) t;
create index IX_Doc_Day on dbo.Doc (TenantId, Day desc) include (Amount);
go
create schema sec;
go
create function sec.OwnCompany(@TenantId int) returns table with schemabinding as
return select 1 ok where @TenantId = cast(session_context(N'TenantId') as int) or user_name() = N'erp_reader';
go
create table #r (step varchar(20), what varchar(40), ms decimal(10,3));
go
create or alter procedure dbo.Measure @step varchar(20) as
begin
  set nocount on;
  declare @i int, @t datetime2, @x bigint, @s decimal(19,4), @tenant int;
  -- one record
  select @i = 0, @t = sysdatetime();
  while @i < 20000 begin set @tenant = 700; select @x = BranchId from dbo.Doc where TenantId = @tenant and Id = 699 + 1400 * (@i % 3500); set @i += 1; end
  insert #r values (@step, 'one record', datediff(microsecond, @t, sysdatetime()) / 1000.0 / 20000);
  -- a list of 50
  select @i = 0, @t = sysdatetime();
  while @i < 3000 begin select @s = sum(Amount) from (select top 50 Amount from dbo.Doc where TenantId = 700 order by Day desc) q; set @i += 1; end
  insert #r values (@step, 'list of 50', datediff(microsecond, @t, sysdatetime()) / 1000.0 / 3000);
  -- a sum over all rows of one company (about 3,570)
  select @i = 0, @t = sysdatetime();
  while @i < 500 begin select @s = sum(Amount) from dbo.Doc where TenantId = 700; set @i += 1; end
  insert #r values (@step, 'sum of one company', datediff(microsecond, @t, sysdatetime()) / 1000.0 / 500);
end
go
exec sp_set_session_context N'TenantId', 700;
exec dbo.Measure 'warm';
exec dbo.Measure 'without';
go
create security policy sec.Doc add filter predicate sec.OwnCompany(TenantId) on dbo.Doc, add block predicate sec.OwnCompany(TenantId) on dbo.Doc with (state = on);
go
exec dbo.Measure 'warm2';
exec dbo.Measure 'with';
-- the wall itself, with a query that forgets the company
select concat('rows seen without a company filter: ', count(*), ', companies: ', count(distinct TenantId)) from dbo.Doc;
select a.what, a.ms as without_ms, b.ms as with_ms, cast(b.ms / a.ms as decimal(6,2)) as times
from #r a join #r b on a.what = b.what and a.step = 'without' and b.step = 'with';
go
use master;
alter database ErpTrial_Rls set single_user with rollback immediate;
drop database ErpTrial_Rls;
