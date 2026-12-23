-- Trial 4 (T012, T-19): full-text search on cleaned Arabic words. Needs a server with full-text search.
set nocount on;
use master;
if db_id('ErpTrial_Arabic') is not null drop database ErpTrial_Arabic;
create database ErpTrial_Arabic;
go
use ErpTrial_Arabic;
go
-- The app cleans the text before it saves it. This is the same cleaning in SQL, for the trial only.
create function dbo.Clean(@t nvarchar(400)) returns nvarchar(400) with schemabinding as
begin
  set @t = translate(@t collate Arabic_100_BIN2, N'أإآٱةى٠١٢٣٤٥٦٧٨٩', N'ااااهي0123456789');
  declare @i int = 1611; while @i <= 1618 begin set @t = replace(@t, nchar(@i), N''); set @i += 1; end
  return lower(replace(@t, nchar(1600), N''));
end
go
create table dbo.SearchEntry (Id bigint not null constraint PK_SearchEntry primary key, TenantId int not null, Title nvarchar(200) not null, Clean nvarchar(400) not null);
insert dbo.SearchEntry
-- A word that starts with «ال» is saved twice, with it and without it. «معادي» must find «المعادي».
select n, n % 1399 + 1, t, concat(dbo.Clean(t), N' ', replace(concat(N' ', dbo.Clean(t)), N' ال', N' ')) from (
  select n, concat(choose(n % 8 + 1, N'المندوب أحمد', N'فرع المعادي', N'شحنة القاهرة', N'مخزن الإسكندرية', N'فاتورة مبيعات', N'أمر شراء', N'مندوب إسلام', N'طلب هدى'), N' ', n) t
  from (select top (50000) row_number() over (order by (select 1)) n from sys.all_columns a cross join sys.all_columns b) x) y;
create fulltext catalog c as default;
create fulltext index on dbo.SearchEntry (Clean language 0) key index PK_SearchEntry with stoplist = off;
go
declare @n int = 0;
while @n < 100 and (fulltextcatalogproperty('c', 'PopulateStatus') <> 0 or fulltextcatalogproperty('c', 'ItemCount') < 50000) begin waitfor delay '00:00:00.3'; set @n += 1; end
select concat('indexed: ', fulltextcatalogproperty('c', 'ItemCount'));
declare @q table (typed nvarchar(100));
insert @q values (N'احمد'), (N'أحمد'), (N'إسكندريه'), (N'الاسكندرية'), (N'معادي'), (N'المعا'), (N'شراء'), (N'مندوب');
declare @typed nvarchar(100), @c nvarchar(200), @hits int, @t datetime2;
declare q cursor local for select typed from @q; open q; fetch q into @typed;
while @@fetch_status = 0
begin
  set @c = concat(N'"', ltrim(replace(concat(N' ', dbo.Clean(@typed)), N' ال', N' ')), N'*"'); set @t = sysdatetime();
  select @hits = count(*) from (select top 20 e.Id from containstable(dbo.SearchEntry, Clean, @c) k join dbo.SearchEntry e on e.Id = k.[Key] where e.TenantId = 9 order by e.Id desc) z;
  select concat(@typed, N' -> hits in one company: ', @hits, N', ms: ', datediff(millisecond, @t, sysdatetime()));
  fetch q into @typed;
end
go
use master;
alter database ErpTrial_Arabic set single_user with rollback immediate;
drop database ErpTrial_Arabic;
