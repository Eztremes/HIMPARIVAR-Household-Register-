using MyApp.Models;

public class ParivarViewModel
{
    public List<RegisterTable> RegisterTable { get; set; } = new List<RegisterTable>();
    public List<Member> Members { get; set; } = new List<Member>();
    public int? SelectedParivarId { get; set; }
}
