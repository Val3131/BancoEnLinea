using BancoEnLinea.BC.Modelos;
using BancoEnLinea.BW.Interfaces.DA;
using BancoEnLinea.DA.Config;
using Microsoft.EntityFrameworkCore;

namespace BancoEnLinea.DA.Acciones
{
    public class ProveedorDA : IProveedorDA
    {
        private readonly BancoContext _context;

        public ProveedorDA(BancoContext context)
        {
            _context = context;
        }

        public Task<Proveedor?> ObtenerPorIdAsync(int id)
        {
            return _context.Proveedores.FirstOrDefaultAsync(p => p.Id == id);
        }

        public Task<List<Proveedor>> ObtenerTodosAsync()
        {
            return _context.Proveedores.ToListAsync();
        }

        public async Task<Proveedor> CrearAsync(Proveedor p)
        {
            _context.Proveedores.Add(p);
            await _context.SaveChangesAsync();
            return p;
        }
    }
}
