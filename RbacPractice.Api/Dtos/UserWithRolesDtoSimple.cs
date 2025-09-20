namespace RbacPractice.Api.Dtos
{
    public record UserWithRolesDtoSimple(
        Guid Id,
        Guid TenantId,
        string Email,
        string FirstName,
        string LastName,
        List<string> Roles, 
        List<string> Permissions);
}
