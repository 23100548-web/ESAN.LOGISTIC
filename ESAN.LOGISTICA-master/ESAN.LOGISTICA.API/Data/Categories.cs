namespace ESAN.LOGISTICA.API.Data;

public partial class Categories
{
	public int Id { get; set; }
	public string Name { get; set; } = null!;

	// Propiedad de navegación: Una categoría tiene muchos productos
	public virtual ICollection<Products> Products { get; set; } = new List<Products>();
}