using Microsoft.Data.Sqlite;
using Presupuestos;
using Productos;


public interface IProductoRepository
{
    void Insertar(Producto producto);
    void Update(Producto producto);
    List<Producto> GetAll();
    Producto GetById(int id);
    void Delete(int id);
}



public class ProductoRepository : IProductoRepository
{
    string cadenaConexion = "Data Source=Tienda_final.db";

    public void Delete(int id)
    {
        using var conexion = new SqliteConnection(cadenaConexion);
        conexion.Open();
        string sql = "DELETE FROM Producto WHERE idProducto = @Id";
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.Add(new SqliteParameter("@Id", id));
        comando.ExecuteNonQuery();
    }

    public List<Producto> GetAll()
    {
        List<Producto> productos = new List<Producto>();
        using var conexion = new SqliteConnection(cadenaConexion);
        conexion.Open();
        string sql = "SELECT * FROM productos";
        using var comando = new SqliteCommand(sql, conexion);
        using var lector = comando.ExecuteReader();
        while (lector.Read())
        {
            var p = new Producto
            {
                IdProducto = Convert.ToInt32(lector["idProducto"]),
                Descripcion = lector["Descripcion"].ToString(),
                Precio = Convert.ToInt32(lector["Precio"])
            };
            productos.Add(p);
        }
        return productos;
    }

    public Producto GetById(int id)
    {
        using var conexion = new SqliteConnection(cadenaConexion);
        string sql = "SELECT * FROM Productos WHERE idProducto = @Id";
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.Add(new SqliteParameter("@id", id));
        using var lector = comando.ExecuteReader();
        Producto producto = new Producto
        {
            IdProducto = Convert.ToInt32(lector["idProducto"]),
            Descripcion = lector["Descripcion"].ToString(),
            Precio = Convert.ToInt32(lector["Precio"])
        };
        return producto;   
    }

    public void Insertar(Producto producto)
    {
        using var conexion = new SqliteConnection(cadenaConexion);
        string sql = "INSERT INTO Productos (idProducto,Descripcion,Precio) VALUES (@id,@descripcion,@precio)";
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.Add(new SqliteParameter("@id", producto.IdProducto));
        comando.Parameters.Add(new SqliteParameter("@descripcion", producto.Descripcion));
        comando.Parameters.Add(new SqliteParameter("@precio", producto.Precio));
        comando.ExecuteNonQuery();
    }

    public void Update(Producto producto)
    {
        using var conexion = new SqliteConnection(cadenaConexion);
        string sql = "UPDATE Productos SET Descripcion = @descripcion , Precio = @precio WHERE idProducto = @id";
        using var comando = new SqliteCommand(sql, conexion);
        comando.Parameters.Add(new SqliteParameter("@descripcion", producto.Descripcion));
        comando.Parameters.Add(new SqliteParameter("@precio", producto.Precio));
        comando.Parameters.Add(new SqliteParameter("@id", producto.IdProducto));
        comando.ExecuteNonQuery();
    }
}