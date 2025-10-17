using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WebApp_Backend.DataAccess;
using WebApp_Backend.DTOs.CategoriasDTOs;
using WebApp_Backend.Models;

namespace WebApp_Backend.Services.Categorias
{
    public class CategoriaService : ICategoriaService
    {
        private readonly WebAppContext _context;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public CategoriaService(WebAppContext context, IMapper mapper, IWebHostEnvironment env)
        {
            _context = context;
            _mapper = mapper;
            _env = env;
        }

        public async Task<IEnumerable<CategoriaDto>> GetAllAsync()
        {
            var categorias = await _context.Categorias.Where(c => c.EstaActiva).ToListAsync();
            return _mapper.Map<IEnumerable<CategoriaDto>>(categorias);
        }

        public async Task<CategoriaDto> CreateAsync(CategoriaCreateDto categoriaDto, string imageUrl)
        {
            var categoria = _mapper.Map<Categoria>(categoriaDto);
            categoria.ImagenUrl = imageUrl;

            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();

            return _mapper.Map<CategoriaDto>(categoria);
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null)
            {
                return false;
            }

            categoria.EstaActiva = false;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<CategoriaDto> UpdateAsync(int id, CategoriaUpdateDto categoriaDto, string? newImageUrl)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria == null)
            {
                return null; // O lanzar excepción
            }

            // Guardar la URL de la imagen antigua
            var oldImageUrl = categoria.ImagenUrl;

            // Actualizar el nombre
            categoria.Nombre = categoriaDto.Nombre;

            // Si se proporciona una nueva imagen, actualizar la URL y borrar la antigua
            if (!string.IsNullOrEmpty(newImageUrl))
            {
                categoria.ImagenUrl = newImageUrl;

                if (!string.IsNullOrEmpty(oldImageUrl))
                {
                    var oldImagePath = Path.Combine(_env.WebRootPath, oldImageUrl.TrimStart('/'));
                    if (File.Exists(oldImagePath))
                    {
                        File.Delete(oldImagePath);
                    }
                }
            }

            await _context.SaveChangesAsync();
            return _mapper.Map<CategoriaDto>(categoria);
        }

        public async Task<IEnumerable<CategoriaDto>> GetPrincipalesCategoriasAsync()
        {
            var categorias = await _context.Categorias
                .Where(c => c.EstaActiva)
                .OrderBy(c => c.Id) // O cualquier otro criterio que prefieras
                .Take(6)
                .ToListAsync();

            return _mapper.Map<IEnumerable<CategoriaDto>>(categorias);
        }
    }
}
