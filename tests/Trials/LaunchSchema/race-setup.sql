set nocount on;
exec sp_set_session_context N'TenantId', 1;
insert web.Discount (TenantId, Id, Code, Kind, Value, StartsAt, MaxUses, OncePerPhone, State) values (1, 50, 'SAIF15', 'Percent', 15, sysutcdatetime(), 50, 0, 'Active');
drop table if exists dbo.Won; create table dbo.Won (Spid int, Kind varchar(10));
-- The company that moves: an old and a new place for one table, and its gate.
insert cfg.StoreGate values (1, 'Open');
drop table if exists dbo.OldPlace; drop table if exists dbo.NewPlace; drop table if exists dbo.Wrote; drop table if exists dbo.MoveLog;
create table dbo.OldPlace (Id bigint not null primary key, Value int not null, V rowversion);
create table dbo.NewPlace (Id bigint not null primary key, Value int not null, V rowversion);
create table dbo.Wrote (Id bigint not null primary key, Place varchar(3) not null);
create table dbo.MoveLog (Step varchar(60) not null, Value bigint not null);
with n as (select top (100000) row_number() over (order by (select 1)) i from sys.all_columns a cross join sys.all_columns b) insert dbo.OldPlace (Id, Value) select i, 1 from n;
