using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApp_Backend.DataAccess;
using WebApp_Backend.DTOs.MetodosPagosDTOs;
using WebApp_Backend.Models;

namespace WebApp_Backend.Services.MetodosPagos
{
    public class MetodoPagoService : IMetodoPagoService
    {
        private readonly WebAppContext _context;
        private readonly IMapper _mapper;

        public MetodoPagoService(WebAppContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<MetodoPagoDto> AddMetodoPagoAsync(int clienteId, MetodoPagoCreateDto createDto)
        {
            // Opcional: Verificar si el usuario existe
            var usuarioExiste = await _context.Usuarios.AnyAsync(u => u.Id == clienteId);
            if (!usuarioExiste) throw new ArgumentException("El usuario especificado no existe.");

            var metodoPago = _mapper.Map<MetodoPago>(createDto);
            metodoPago.UsuarioId = clienteId;

            _context.MetodosPago.Add(metodoPago);
            await _context.SaveChangesAsync();

            return _mapper.Map<MetodoPagoDto>(metodoPago);
        }

        public async Task<bool> DeleteMetodoPagoAsync(int clienteId, int metodoId)
        {
            var metodoPago = await _context.MetodosPago.FindAsync(metodoId);

            if (metodoPago == null || metodoPago.UsuarioId != clienteId)
            {
                // No se encontró o no pertenece al usuario
                return false;
            }

            _context.MetodosPago.Remove(metodoPago);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<MetodoPagoDto>> GetMetodosPagoAsync(int clienteId)
        {
            var metodosPago = await _context.MetodosPago
                .Where(mp => mp.UsuarioId == clienteId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<MetodoPagoDto>>(metodosPago);
        }
    }
}