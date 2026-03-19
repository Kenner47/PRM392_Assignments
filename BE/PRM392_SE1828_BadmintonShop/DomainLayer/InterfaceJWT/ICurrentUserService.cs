using System;

namespace DomainLayer.InterfaceJWT
{
    public interface ICurrentUserService
    {
        Guid GetUserId();
        string GetUserEmail();
        string GetUserRole();
        bool IsAuthenticated();
    }
}
