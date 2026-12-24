using Erp.Kernel.Errors;

namespace Erp.Workspace.Contracts;

public static class ListErrors
{
    public static readonly ErrorCode TooManyRows = new("too_many_rows", 422, "الصفوف كتير على ملف واحد. ضيّق الفلاتر وجرّب تاني", "Too many rows for one file. Narrow the filters and try again");
    public static readonly ErrorCode NameUsed = new("name_used", 422, "عندك عرض محفوظ بنفس الاسم. اختار اسم تاني", "You already have a saved view with this name. Choose another name");
}
