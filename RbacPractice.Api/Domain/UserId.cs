namespace RbacPractice.Api.Domain
{
    public record UserId(Guid Value)
    {
        public static UserId New() => new UserId(Guid.NewGuid());
    }
}
