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
using Microsoft.EntityFrameworkCore;

namespace SistemaVenta.BLL.Servicios
{
    public class ProductoService: IProductoService
    {
        private readonly IGenericRepository<Producto> _ProductoRepositorio;
        private readonly IMapper _Mapper;

        public ProductoService(IGenericRepository<Producto> productoRepositorio, IMapper mapper)
        {
            _ProductoRepositorio = productoRepositorio;
            _Mapper = mapper;
        }
        public async Task<List<ProductoDTO>> Lista()
        {
            try {
                var queryProducto = await _ProductoRepositorio.Consultar();
                var listaProducto = queryProducto.Include(cat => cat.IdCategoriaNavigation).ToList();
                return _Mapper.Map<List<ProductoDTO>>(listaProducto).ToList();
            }
            catch {
                throw;
             }
        }

        public async Task<ProductoDTO> Crear(ProductoDTO modelo)
        {
            try
            {
                var productoCreado = await _ProductoRepositorio.Crear(_Mapper.Map<Producto>(modelo));
                if(productoCreado.IdProducto == 0) 
                    throw new Exception("No se pudo Crear");
                    
                return _Mapper.Map<ProductoDTO>(productoCreado); 
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Editar(ProductoDTO modelo)
        {
            try
            {
                var productoModelo = _Mapper.Map<Producto>(modelo);
                var productoEncontrado = await _ProductoRepositorio.Obtener(u=> u.IdProducto == productoModelo.IdProducto);
                if (productoEncontrado.IdProducto == 0)
                    throw new Exception("El producto no existe");

                productoEncontrado.Nombre = productoModelo.Nombre;
                productoEncontrado.IdCategoria = productoModelo.IdCategoria;
                productoEncontrado.Stock = productoModelo.Stock;
                productoEncontrado.Precio= productoModelo.Precio;
                productoEncontrado.EsActivo = productoModelo.EsActivo;

                bool respuesta = await _ProductoRepositorio.Editar(productoEncontrado);

                if (!respuesta)
                    throw new TaskCanceledException("No se pudo encontrar");
                return respuesta;
            }
            catch
            {
                throw;
            }
        }

        public async Task<bool> Eliminar(int id)
        {
            try
            {
                var productoEncontrando = await _ProductoRepositorio.Obtener(p=>p.IdProducto == id);
                if (productoEncontrando == null)
                    throw new TaskCanceledException("No se pudo encontrar");

                bool respuesta = await _ProductoRepositorio.Eliminar(productoEncontrando);

                if (!respuesta)
                    throw new TaskCanceledException("No se pudo eliminar");

                return respuesta;
            }
            catch
            {
                throw;
            }
        }

       
    }
}
