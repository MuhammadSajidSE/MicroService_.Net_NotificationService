using NotificationService.Return_Data;

namespace NotificationService.Common_Repository
{
    public interface CommonRepoInterface<Tentity, TDTO>
    {
        Task<CommonReturn> AddNotification(TDTO dto);
        Task<CommonReturn> GetAllNotification();
    }
}
