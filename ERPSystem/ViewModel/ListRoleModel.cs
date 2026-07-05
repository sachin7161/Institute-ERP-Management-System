namespace ERPSystem.ViewModel
{
    public class ListRoleModel
    {
        public string Id {  get; set; }
        public string Role { get; set; }
        public List<UserInRoleViewModel> users { get; set; }
    }
}
