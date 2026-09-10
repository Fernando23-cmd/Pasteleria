using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Pasteleria.Tienda.Domain.BL.BE.Entities;

namespace Pasteleria.Tienda.PL.GUI.Helpers
{
    public static class CarritoSesion
    {
        private const string Clave = "Carrito";

        public static List<CarritoItem> Obtener(HttpContext context)
        {
            var json = context.Session.GetString(Clave);
            if (string.IsNullOrEmpty(json))
                return new List<CarritoItem>();

            return JsonSerializer.Deserialize<List<CarritoItem>>(json) ?? new List<CarritoItem>();
        }

        private static void Guardar(HttpContext context, List<CarritoItem> items)
        {
            context.Session.SetString(Clave, JsonSerializer.Serialize(items));
        }

        public static List<CarritoItem> Agregar(HttpContext context, CarritoItem nuevo)
        {
            var items = Obtener(context);
            var existente = items.FirstOrDefault(i => i.Clave == nuevo.Clave);

            if (existente != null)
                existente.Cantidad = System.Math.Min(existente.Cantidad + nuevo.Cantidad, existente.StockDisponible > 0 ? existente.StockDisponible : existente.Cantidad + nuevo.Cantidad);
            else
                items.Add(nuevo);

            Guardar(context, items);
            return items;
        }

        public static List<CarritoItem> ActualizarCantidad(HttpContext context, string clave, int cantidad)
        {
            var items = Obtener(context);
            var item = items.FirstOrDefault(i => i.Clave == clave);

            if (item != null)
            {
                if (cantidad <= 0)
                    items.Remove(item);
                else
                    item.Cantidad = item.StockDisponible > 0 ? System.Math.Min(cantidad, item.StockDisponible) : cantidad;
            }

            Guardar(context, items);
            return items;
        }

        public static List<CarritoItem> Eliminar(HttpContext context, string clave)
        {
            var items = Obtener(context);
            items.RemoveAll(i => i.Clave == clave);
            Guardar(context, items);
            return items;
        }

        public static void Vaciar(HttpContext context) => context.Session.Remove(Clave);

        public static int CantidadTotal(HttpContext context) => Obtener(context).Sum(i => i.Cantidad);

        public static decimal Subtotal(HttpContext context) => Obtener(context).Sum(i => i.Subtotal);
    }
}