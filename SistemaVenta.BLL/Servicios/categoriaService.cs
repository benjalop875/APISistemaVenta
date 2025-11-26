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



namespace SistemaVenta.BLL.Servicios
{
    public class categoriaService: IcategoriaService
    {
        private readonly IGenericRepository<Categoria> _categoriaRepositorio;
        private readonly IMapper _Mapper;

        public categoriaService(IGenericRepository<Categoria> categoriaRepositorio, IMapper mapper)
        {
            _categoriaRepositorio = categoriaRepositorio;
            _Mapper = mapper;
        }

        public async Task<List<CategoriaDTO>> lista()
        {
            try {
                var listaCategorias = await _categoriaRepositorio.Consultar();
                return _Mapper.Map<List<CategoriaDTO>>(listaCategorias).ToList();
            }
            catch {
                throw;
            }
        }
    }
}
