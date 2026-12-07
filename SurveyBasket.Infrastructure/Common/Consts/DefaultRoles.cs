namespace SurveyBasket.Infrastructure.Common.Consts;

public static class DefaultRoles
{
    public partial class Admin
    {
        public const string Name = nameof(Admin);
        public const string Id = "01a1e48b-3d28-773d-9710-77a362969017";
        public const string ConcurrencyStamp = "01a1e48d-2cb3-74af-99a9-71e87e748840";

    }

    public partial class Member
    {
        public const string Name = nameof(Member);
        public const string Id = "01a1e48b-6481-7c4b-b15d-cb4c476d450b";
        public const string ConcurrencyStamp = "01a1e48d-9def-73b5-815c-1453985070e9";
    }



}
