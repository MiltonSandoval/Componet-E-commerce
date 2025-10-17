using WebApp_Backend.DTOs.PedidosDTOs;
using WebApp_Backend.DTOs.PedidosNegocioDTOs;

namespace WebApp_Backend.Services.Pedidos
{
    public class PedidoService : IPedidoService
    {
        private readonly WebAppContext _context;
        private readonly IMapper _mapper;
        private const decimal COMISION_TASA = 0.10m; // 10% de comisión

        public PedidoService(WebAppContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PedidoCreadoDto> CheckoutAsync(CheckoutDto checkoutDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Validar Carrito y Stock
                var carrito = await _context.Carritos
                    .Include(c => c.CarritoItems)
                    .ThenInclude(ci => ci.Producto)
                    .ThenInclude(p => p.Negocio) // Asegurarse de incluir el Negocio
                    .FirstOrDefaultAsync(c => c.Id == checkoutDto.CarritoId);

                if (carrito == null) throw new InvalidOperationException("El carrito no existe.");
                if (carrito.Estado != EstadoCarrito.Activo) throw new ArgumentException("El carrito no está activo.");
                if (!carrito.CarritoItems.Any()) throw new ArgumentException("El carrito está vacío.");

                // Validar que todos los productos pertenecen a negocios activos
                foreach (var item in carrito.CarritoItems)
                {
                    if (item.Producto.Negocio.Estado != EstadoNegocio.Activo)
                    {
                        throw new InvalidOperationException($"El producto '{item.Producto.Nombre}' pertenece a un negocio que no está activo. No se puede proceder con la compra.");
                    }
                }

                foreach (var item in carrito.CarritoItems)
                {
                    if (item.Producto.CantidadStock < item.Cantidad)
                    {
                        throw new ArgumentException($"No hay suficiente stock para el producto: {item.Producto.Nombre}. Disponible: {item.Producto.CantidadStock}, Solicitado: {item.Cantidad}");
                    }
                }

                // 2. Buscar o Crear Usuario
                var usuario = await ObtenerOCrearUsuarioAsync(checkoutDto);

                // 3. Crear Pago
                var pago = new Pago
                {
                    CarritoId = carrito.Id,
                    UsuarioId = usuario.Id,
                    MetodoPago = checkoutDto.MetodoPago,
                    EstadoPago = EstadoPago.Confirmado, // Asumimos pago exitoso
                    FechaPago = DateTime.UtcNow
                };
                _context.Pagos.Add(pago);
                await _context.SaveChangesAsync(); // Guardar para obtener el ID del pago

                // 4. Agrupar items por negocio y calcular totales
                var itemsPorNegocio = carrito.CarritoItems.GroupBy(ci => ci.Producto.NegocioId);
                var montoTotal = carrito.CarritoItems.Sum(ci => ci.Cantidad * ci.Producto.Precio);

                // 5. Crear Pedido principal
                var pedido = new Pedido
                {
                    UsuarioId = usuario.Id,
                    PagoId = pago.Id,
                    FechaPedido = DateTime.UtcNow,
                    MontoTotal = montoTotal,
                    DireccionEnvio = checkoutDto.DireccionEntrega,
                    MetodoPago = checkoutDto.MetodoPago,
                    EstadoGeneral = EstadoPedido.Pendiente
                };
                _context.Pedidos.Add(pedido);
                await _context.SaveChangesAsync(); // Guardar para obtener el ID del pedido

                // 6. Crear Pedidos por Negocio (PedidoNegocio y PedidoItem)
                foreach (var grupo in itemsPorNegocio)
                {
                    var negocioId = grupo.Key;
                    var totalNegocio = grupo.Sum(ci => ci.Cantidad * ci.Producto.Precio);
                    var comision = totalNegocio * COMISION_TASA;

                    var pedidoNegocio = new PedidoNegocio
                    {
                        PedidoId = pedido.Id,
                        NegocioId = negocioId,
                        TotalNegocio = totalNegocio,
                        ComisionPlataforma = comision,
                        Estado = EstadoPedidoNegocio.Pendiente
                    };
                    _context.PedidoNegocios.Add(pedidoNegocio);
                    await _context.SaveChangesAsync(); // Guardar para obtener el ID

                    foreach (var item in grupo)
                    {
                        var pedidoItem = new PedidoItem
                        {
                            PedidoNegocioId = pedidoNegocio.Id,
                            ProductoId = item.ProductoId,
                            Cantidad = item.Cantidad,
                            PrecioCompra = item.Producto.Precio
                        };
                        _context.PedidoItems.Add(pedidoItem);

                        // 7. Actualizar Stock
                        var producto = await _context.Productos.FindAsync(item.ProductoId);
                        producto.CantidadStock -= item.Cantidad;
                    }
                }

                // 8. Crear Factura
                var factura = new Factura
                {
                    PedidoId = pedido.Id,
                    NumeroFactura = $"F-{pedido.Id.ToString().PadLeft(8, '0')}", // Lógica simple para nro de factura
                    NombreFacturacion = checkoutDto.DatosFactura.Nombre,
                    CiNitFacturacion = checkoutDto.DatosFactura.CiNit,
                    EmailFacturacion = checkoutDto.DatosFactura.Correo,
                    TelefonoFacturacion = checkoutDto.DatosFactura.Numero,
                    FechaEmision = DateTime.UtcNow
                };
                _context.Facturas.Add(factura);

                // 9. Actualizar estado del carrito
                carrito.Estado = EstadoCarrito.Pagado;

                // 10. Guardar todos los cambios y confirmar transacción
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new PedidoCreadoDto
                {
                    PedidoId = pedido.Id,
                    Estado = pedido.EstadoGeneral.ToString(),
                    MontoTotal = pedido.MontoTotal,
                    Mensaje = "Pedido creado exitosamente."
                };
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw; // Re-lanzar la excepción para que el controlador la maneje
            }
        }

        public async Task<bool> UpdatePedidoNegocioEstadoAsync(int pedidoNegocioId, string nuevoEstado)
        {
            var pedidoNegocio = await _context.PedidoNegocios
                .Include(pn => pn.Pedido)
                .ThenInclude(p => p.PedidoNegocios)
                .FirstOrDefaultAsync(pn => pn.Id == pedidoNegocioId);

            if (pedidoNegocio == null)
            {
                return false; // O lanzar una excepción
            }

            if (!Enum.TryParse<EstadoPedidoNegocio>(nuevoEstado, true, out var estadoEnum))
            {
                // Esto no debería ocurrir si el validador funciona, pero es una buena defensa
                throw new ArgumentException("El estado proporcionado no es válido.");
            }

            pedidoNegocio.Estado = estadoEnum;

            // Actualizar el estado general del pedido principal
            ActualizarEstadoGeneralPedidoAsync(pedidoNegocio.Pedido);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PedidoDetalleDto> GetPedidoDetalleAsync(int pedidoId)
        {
            var pedido = await _context.Pedidos
                .Where(p => p.Id == pedidoId)
                .Include(p => p.PedidoNegocios)
                    .ThenInclude(pn => pn.Negocio)
                .Include(p => p.PedidoNegocios)
                    .ThenInclude(pn => pn.PedidoItems)
                    .ThenInclude(pi => pi.Producto)
                .FirstOrDefaultAsync();

            if (pedido == null) return null;

            return _mapper.Map<PedidoDetalleDto>(pedido);
        }

        public async Task<IEnumerable<PedidoHistorialDto>> GetPedidosPorUsuarioAsync(int usuarioId)
        {
            var pedidos = await _context.Pedidos
                .Where(p => p.UsuarioId == usuarioId)
                .Include(p => p.PedidoNegocios)
                .ThenInclude(pn => pn.PedidoItems)
                .OrderByDescending(p => p.FechaPedido)
                .ToListAsync();

            return _mapper.Map<IEnumerable<PedidoHistorialDto>>(pedidos);
        }

        private void ActualizarEstadoGeneralPedidoAsync(Pedido pedido)
        {
            var estadosHijos = pedido.PedidoNegocios.Select(pn => pn.Estado).ToList();

            if (estadosHijos.All(e => e == EstadoPedidoNegocio.Entregado))
            {
                pedido.EstadoGeneral = EstadoPedido.Recibido;
            }
            else if (estadosHijos.All(e => e == EstadoPedidoNegocio.Rechazado))
            {
                pedido.EstadoGeneral = EstadoPedido.Cancelado;
            }
            else if (estadosHijos.Any(e => e == EstadoPedidoNegocio.Enviado))
            {
                pedido.EstadoGeneral = EstadoPedido.Enviado;
            }
            else if (estadosHijos.Any(e => e == EstadoPedidoNegocio.Confirmado))
            {
                pedido.EstadoGeneral = EstadoPedido.Confirmado;
            }
            else
            {
                pedido.EstadoGeneral = EstadoPedido.Pendiente;
            }
        }

        public async Task<IEnumerable<PedidoNegocioDto>> GetPedidosPorNegocioAsync(int negocioId)
        {
            var pedidosNegocio = await _context.PedidoNegocios
                .Where(pn => pn.NegocioId == negocioId)
                .Include(pn => pn.Pedido)
                    .ThenInclude(p => p.Usuario)
                .Include(pn => pn.PedidoItems)
                    .ThenInclude(pi => pi.Producto)
                .OrderByDescending(pn => pn.Pedido.FechaPedido)
                .ToListAsync();

            return _mapper.Map<IEnumerable<PedidoNegocioDto>>(pedidosNegocio);
        }

        private async Task<Usuario> ObtenerOCrearUsuarioAsync(CheckoutDto dto)
        {
            if (dto.UsuarioId.HasValue)
            {
                var usuarioExistente = await _context.Usuarios.FindAsync(dto.UsuarioId.Value);
                if (usuarioExistente == null) throw new ArgumentException("El UsuarioId proporcionado no es válido.");
                return usuarioExistente;
            }

            var email = dto.DatosFactura.Correo;
            var usuarioInvitado = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

            if (usuarioInvitado != null)
            {
                return usuarioInvitado; // Ya sea un invitado existente o un usuario registrado
            }

            // Crear nuevo usuario invitado
            var nuevoUsuario = new Usuario
            {
                Nombre = dto.DatosFactura.Nombre.Split(' ')[0], // Tomar la primera palabra como nombre
                Apellido = string.Join(" ", dto.DatosFactura.Nombre.Split(' ').Skip(1)), // El resto como apellido
                Email = email,
                Telefono = dto.DatosFactura.Numero,
                FechaCreacion = DateTime.UtcNow,
                ContrasenaHash = null, // Marcador de invitado
                GoogleId = null
            };
            _context.Usuarios.Add(nuevoUsuario);
            await _context.SaveChangesAsync(); // Guardar para obtener ID

            // Asignar rol de Cliente
            var rolCliente = await _context.Roles.FirstAsync(r => r.Nombre == "Cliente");
            _context.UsuarioRoles.Add(new UsuarioRol { UsuarioId = nuevoUsuario.Id, RolId = rolCliente.Id });
            await _context.SaveChangesAsync();

            return nuevoUsuario;
        }
    }
}

