using CoreIdentitiy_2.Models.Admins.AppRoles.ResponseModels;

namespace CoreIdentitiy_2.Models.Admins.AppRoles.PageVMs
{
    public class AssignRolePageVM
    {
        public List<AppRoleResponseModel> Roles { get; set; }

        public int UserID { get; set; }
    }
}
