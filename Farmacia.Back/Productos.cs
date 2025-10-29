using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farmacia.Back
{
    public class ControlProductos
    {
        public DataTable Lista { get; set; }

        public ControlProductos()
        {
            Lista = new DataTable();
            Lista.TableName = "Productos";
            Lista.Columns.Add("Codigo");
            Lista.Columns.Add("Nombre");
            Lista.Columns.Add("Precio", typeof(double));
            Lista.Columns.Add("Stock", typeof(int));

            LeerArchivo();
        }

        private void LeerArchivo()
        {
            if (File.Exists("Productos.xml"))
                Lista.ReadXml("Productos.xml");
        }

        private void GuardarArchivo()
        {
            Lista.WriteXml("Productos.xml");
        }

        public void Insertar(Producto p)
        {
            Lista.Rows.Add(p.Codigo, p.Nombre, p.Precio, p.Stock);
            GuardarArchivo();
        }

        public bool Eliminar(string codigo)
        {
            for (int i = 0; i < Lista.Rows.Count; i++)
            {
                if (Lista.Rows[i]["Codigo"].ToString() == codigo)
                {
                    Lista.Rows.RemoveAt(i);
                    GuardarArchivo();
                    return true;
                }
            }
            return false;
        }

        public DataRow Buscar(string codigo)
        {
            foreach (DataRow fila in Lista.Rows)
                if (fila["Codigo"].ToString() == codigo)
                    return fila;
            return null;
        }

        public void Actualizar(Producto p)
        {
            DataRow fila = Buscar(p.Codigo);
            if (fila != null)
            {
                fila["Nombre"] = p.Nombre;
                fila["Precio"] = p.Precio;
                fila["Stock"] = p.Stock;
                GuardarArchivo();
            }
        }
    }
}