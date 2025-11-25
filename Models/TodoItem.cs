namespace MyProject.Models  // 👈 change MyProject to your real project name if different
{
	public class TodoItem
	{
		public int Id { get; set; }
		public string? Title { get; set; }
		public bool IsDone { get; set; }
	}
}
