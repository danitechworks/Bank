namespace Web.ViewModels.StaffUsers
{
    public class StaffUserSearchViewModel
    {
        public string SearchTerm { get; set; } = string.Empty;
        public List<StaffUserSearchResultViewModel> Results { get; set; } = new();
    }
}
