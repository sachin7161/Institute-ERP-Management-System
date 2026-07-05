namespace ERPSystem.ViewModel
{
    public class EmployeeListModel
    {
        public string Id { get; set; }
        public string UserName {  get; set; }
        public string EmailAddress { get; set; }
        public List<RoleModel> Roles { get; set; }
    }
}
