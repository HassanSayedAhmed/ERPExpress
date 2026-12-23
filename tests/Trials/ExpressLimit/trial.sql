-- Trial 1 (T009, S-02): how large can one database be on this server?
-- It asks for a file over each limit. The server refuses at once when the limit is lower.
-- Run: set the environment variable Folder to a folder on the database server with 12 GB free, ending with a slash, then sqlcmd -S <server> -E -C -i trial.sql
set nocount on;
select concat(cast(serverproperty('Edition') as varchar(60)), ' ', cast(serverproperty('ProductVersion') as varchar(30)), ' on ', (select host_platform from sys.dm_os_host_info));
create database ErpTrial_Limit on (name = d, filename = '$(Folder)ErpTrial_Limit.mdf', size = 64MB) log on (name = l, filename = '$(Folder)ErpTrial_Limit.ldf', size = 16MB);
go
declare @gb int, @t datetime2, @sql nvarchar(300);
declare sizes cursor local for select gb from (values (51), (11)) v(gb) order by gb desc;
open sizes; fetch sizes into @gb;
while @@fetch_status = 0
begin
  set @t = sysdatetime();
  set @sql = concat('alter database ErpTrial_Limit modify file (name = d, size = ', @gb, 'GB)');
  begin try
    exec (@sql);
    select concat(@gb, ' GB: ACCEPTED in ', datediff(second, @t, sysdatetime()), ' s');
  end try
  begin catch
    select concat(@gb, ' GB: REFUSED, error ', error_number(), ': ', error_message());
  end catch
  fetch sizes into @gb;
end
go
drop database ErpTrial_Limit;
