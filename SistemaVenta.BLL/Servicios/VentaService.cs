using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using SistemaVenta.BLL.Servicios.Contrato;
using SistemaVenta.DAL.Repositorios.Contrato;
using SistemaVenta.Model;
using SistemaVenta.DTO;
using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace SistemaVenta.BLL.Servicios
{
    public class VentaService:IVentaService
    {
        private readonly IVentaRepository _ventaRepository;
        private readonly IGenericRepository<DetalleVenta> _DetalleVentaRepositorio;
        private readonly IMapper _Mapper;

        public VentaService(IVentaRepository ventaRepository, IGenericRepository<DetalleVenta> detalleVentaRepositorio, IMapper mapper)
        {
            _ventaRepository = ventaRepository;
            _DetalleVentaRepositorio = detalleVentaRepositorio;
            _Mapper = mapper;
        }

        public async Task<VentaDTO> Registrar(VentaDTO modelo)
        {
            try {
                var ventaGenerada = await _ventaRepository.Registrar(_Mapper.Map<Venta>(modelo));
                if (ventaGenerada.IdVenta == 0)
                    throw new TaskCanceledException("No se pudo crear");

                return _Mapper.Map<VentaDTO>(modelo);
            }
            catch {
                throw;
            }
        }

        public async Task<List<VentaDTO>> Historial(string buscarPor, string NumeroVenta, string fechaInicio, string fechaFin)
        {
            IQueryable<Venta> query = await _ventaRepository.Consultar();
            var listaResultado = new List<Venta>();
            try {
                if (buscarPor == "fecha")
                {
                    DateTime fech_inicio = DateTime.ParseExact(fechaInicio, "dd/MM/yyyy", new CultureInfo("en-PER"));
                    DateTime fecha_fin = DateTime.ParseExact(fechaFin, "dd/MM/yyyy", new CultureInfo("en-PER"));

                    listaResultado = await query.Where(v =>
                    v.FechaRegistro.Value.Date >= fech_inicio.Date
                    && v.FechaRegistro.Value.Date <= fecha_fin.Date)
                    .Include(dv=> dv.DetalleVenta)
                    .ThenInclude(p=>p.IdProductoNavigation)
                    .ToListAsync();


                }
                else {
                    listaResultado = await query.Where(v =>
                    v.NumeroDocumento == NumeroVenta)
                    .Include(dv => dv.DetalleVenta)
                    .ThenInclude(p => p.IdProductoNavigation)
                    .ToListAsync();
                }

            }
            catch {
                throw;
            }

            return _Mapper.Map<List<VentaDTO>>(listaResultado);
        }

        public async Task<List<ReporteDTO>> Reporte(string fechaInicio, string fechaFin)
        {
            IQueryable<DetalleVenta> query = await _DetalleVentaRepositorio.Consultar();
            var listaResultado = new List<DetalleVenta>();
            try {
                DateTime fech_inicio = DateTime.ParseExact(fechaInicio, "dd/MM/yyyy", new CultureInfo("en-PER"));
                DateTime fecha_fin = DateTime.ParseExact(fechaFin, "dd/MM/yyyy", new CultureInfo("en-PER"));

                listaResultado = await query
                    .Include(p => p.IdProductoNavigation)
                    .Include(v => v.IdVentaNavigation)
                    .Where(dv => dv.IdVentaNavigation.FechaRegistro.Value.Date >= fech_inicio &&
                    dv.IdVentaNavigation.FechaRegistro.Value.Date <= fecha_fin).ToListAsync();
            }
            catch {
                throw;
            }

            return _Mapper.Map < List < ReporteDTO >> (listaResultado);
        }
    }
}
