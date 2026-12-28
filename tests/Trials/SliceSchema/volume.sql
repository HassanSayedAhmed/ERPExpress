-- 300,000 orders of 300 companies with two lines each and a contact as long as the encrypted one.
set nocount on;
declare @s nvarchar(max) = N''; select @s += concat('drop security policy sec.', quotename(name), ';') from sys.security_policies; exec (@s);
delete ord.OrderFee; delete ord.OrderConfirmation; delete ord.OrderContact; delete ord.OrderLine; delete ord.[Order];
drop table if exists #n;
select top (300000) cast(row_number() over (order by (select 1)) as bigint) n into #n from sys.all_columns a cross join sys.all_columns b;
insert ord.[Order] with (tablock) (TenantId, Id, LegalEntityId, BranchId, StorefrontId, Number, Channel, State, StateAt, PlacedAt, NeedsConfirmation, ConfirmedAt, ChargeMoment, ChargedAt, CancelledAt, CancelledByKind, PhoneHash, ItemsHash,
  PlaceCode, Currency, ProductsTotal, DiscountTotal, ShippingPrice, ChargesTotal, TaxTotal, PaymentMethod, PaymentState, PaidAmount, ReturnedAmount, StockState, DataMode, OpenFields, Language, Voice, TrackingKey, ConfigAt, Custom, CreatedAt)
select n % 300 + 1, n, 1, 1, 1, n, 'Storefront', case when n % 10 < 7 then 'Confirmed' when n % 10 < 9 then 'Cancelled' else 'WaitingConfirmation' end, d, d, 1, iif(n % 10 < 7, d, null), iif(n % 10 < 7, 'Customer', null), iif(n % 10 < 7, d, null),
  iif(n % 10 in (7, 8), d, null), iif(n % 10 in (7, 8), 'System', null), hashbytes('SHA2_256', cast(n % 90000 as varchar)), hashbytes('SHA2_256', cast(n as varchar)),
  'EG-C', 'EGP', 799, 0, 50, 0, 0, 'Cash', 'Unpaid', 0, 0, 'None', 'Hidden', '', 'ar', 'Friendly', left(replace(cast(newid() as varchar(36)), '-', ''), 32), d, '{}', d
from #n cross apply (select dateadd(second, -(300000 - n) * 60, sysutcdatetime()) d) t;
insert ord.OrderLine with (tablock) (TenantId, Id, OrderId, LineNumber, ProductId, VariantId, NameAr, ChoiceAr, Sku, Quantity, ListPrice, UnitPrice, PriceSource, Discount, LineTotal, Custom, CreatedAt)
select n % 300 + 1, n * 10 + l, n, l, n % 50, n % 200, N'قميص قطن بأكمام طويلة', N'أزرق · M', 'LN-MD-BG-S', 1, 399.5, 399.5, 'Product', 0, 399.5, '{}', sysutcdatetime() from #n cross join (values (1), (2)) v(l);
insert ord.OrderContact with (tablock) (TenantId, OrderId, Name, Phone, Street, Landmark, CreatedAt)
select n % 300 + 1, n, replicate('x', 180), replicate('x', 160), replicate('x', 260), replicate('x', 200), sysutcdatetime() from #n;
insert ord.OrderConfirmation with (tablock) (TenantId, OrderId, State, SentAt, DeliveredAt, NextStep, NextStepAt, Sends, CreatedAt)
select n % 300 + 1, n, iif(n % 10 < 9, 'Answered', 'Delivered'), sysutcdatetime(), sysutcdatetime(), iif(n % 10 < 9, null, 'Remind'), iif(n % 10 < 9, null, dateadd(minute, n % 7200 - 100, sysutcdatetime())), 1, sysutcdatetime() from #n;
update statistics ord.[Order]; update statistics ord.OrderConfirmation; update statistics ord.OrderLine;
exec dbo.BuildWall;
select concat('KB for one order (order, two lines, contact, confirmation): ', cast(sum(a.used_pages) * 8.0 / 300000 as decimal(9, 2)))
from sys.tables t join sys.partitions p on p.object_id = t.object_id join sys.allocation_units a on a.container_id = p.partition_id where t.name in ('Order', 'OrderLine', 'OrderContact', 'OrderConfirmation');
exec sp_set_session_context N'TenantId', 7;
declare @i int, @t datetime2, @x int, @k int, @h binary(32) = (select top 1 PhoneHash from ord.[Order] where TenantId = 7);
declare @r table (what varchar(70), ms decimal(9, 3));
select @i = 0, @t = sysdatetime(); while @i < 500 begin select @x = sum(Number) from (select top 50 Number from ord.[Order] where TenantId = 7 and State = 'WaitingConfirmation' order by Id desc) q; set @i += 1; end
insert @r values ('first page of waiting orders', datediff(microsecond, @t, sysdatetime()) / 500000.0);
select @i = 0, @t = sysdatetime(); while @i < 500 begin select @x = count(*) from ord.[Order] where TenantId = 7 and PhoneHash = @h and PlacedAt > dateadd(hour, -1, sysutcdatetime()); set @i += 1; end
insert @r values ('orders of one phone in the last hour', datediff(microsecond, @t, sysdatetime()) / 500000.0);
select @i = 0, @t = sysdatetime(); while @i < 500 begin select @x = count(*) from ord.OrderConfirmation where TenantId = 7 and NextStepAt <= sysutcdatetime(); set @i += 1; end
insert @r values ('timers of one company that are due', datediff(microsecond, @t, sysdatetime()) / 500000.0);
select @i = 0, @t = sysdatetime(); while @i < 200 begin select @x = sum(c) from (select State, count(*) c from ord.[Order] where TenantId = 7 group by State) q; set @i += 1; end
insert @r values ('counts for the tabs', datediff(microsecond, @t, sysdatetime()) / 200000.0);
-- What the worker asks across all companies, as the read-only user would.
drop user if exists erp_reader; create user erp_reader without login; grant select to erp_reader;
execute as user = 'erp_reader';
select @i = 0, @t = sysdatetime(); while @i < 50 begin select @x = count(*) from (select distinct TenantId from ord.OrderConfirmation where NextStepAt <= sysutcdatetime()) q; set @i += 1; end
revert;
insert @r values (concat('companies with a due timer (', @x, ' of 300)'), datediff(microsecond, @t, sysdatetime()) / 50000.0);
select concat(what, ': ', ms, ' ms') from @r;
