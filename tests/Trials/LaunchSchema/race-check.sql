set nocount on;
exec sp_set_session_context N'TenantId', 1;
select concat('code: ', (select count(*) from dbo.Won where Kind = 'code'), ' of 100 orders got it, counter ', UsedCount, ', lines ', (select count(*) from web.DiscountUse where TenantId = 1 and DiscountId = 50), ' (expected 50)') from web.Discount where TenantId = 1 and Id = 50;
select concat('link: ', count(*), ' of 20 stores got it (expected 1)') from dbo.Won where Kind = 'link';
select concat('move, ', Step, ': ', Value) from dbo.MoveLog;
select concat('move: ', count(*), ' writes, ', sum(iif(Place = 'old', 1, 0)), ' before and ', sum(iif(Place = 'new', 1, 0)), ' after the switch') from dbo.Wrote;
select concat('move: writes that are not in the new place: ', count(*)) from dbo.Wrote w where not exists (select 1 from dbo.NewPlace n where n.Id = w.Id);
select concat('move: value in the new place ', sum(cast(Value as bigint)), ', expected ', 100000 + 2 * (select count(*) from dbo.Wrote)) from dbo.NewPlace;
select concat('move: writes in the old place after the switch: ', count(*)) from dbo.Wrote w join dbo.OldPlace o on o.Id = w.Id where w.Place = 'new';
