using WebApp_Backend.DTOs.CategoriasDTOs;
using WebApp_Backend.DTOs.NegociosDTOs;
using WebApp_Backend.DTOs.PedidosDTOs;
using WebApp_Backend.DTOs.PedidosItemsDTOs;
using WebApp_Backend.DTOs.PedidosNegocioDTOs;
using WebApp_Backend.DTOs.ProductosDTOs;
using WebApp_Backend.DTOs.ResenasDTOs;
using WebApp_Backend.DTOs.MetodosPagosDTOs;

namespace WebApp_Backend.Mapper
{
    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<RegisterDto, Usuario>();

            // Productos
            CreateMap<Producto, ProductoDto>()
                .ForMember(dest => dest.NombreNegocio, opt => opt.MapFrom(src => src.Negocio.Nombre))
                .ForMember(dest => dest.NombreCategoria, opt => opt.MapFrom(src => src.Categoria.Nombre));

            CreateMap<ProductoCreateDto, Producto>()
                .ForMember(dest => dest.ImagenUrl, opt => opt.Ignore()); // Se manejará manualmente en el controlador

            CreateMap<ProductoUpdateDto, Producto>()
                .ForMember(dest => dest.ImagenUrl, opt => opt.Ignore()); // Se manejará manualmente en el controlador

            // Categorias
            CreateMap<Categoria, CategoriaDto>();
            CreateMap<CategoriaCreateDto, Categoria>()
                .ForMember(dest => dest.ImagenUrl, opt => opt.Ignore()); // Se manejará manualmente en el controlador

            // Negocios
            CreateMap<Negocio, NegocioDto>()
                .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => src.Estado.ToString()));
            CreateMap<NegocioCreateDto, Negocio>()
                .ForMember(dest => dest.ImagenPerfilUrl, opt => opt.Ignore()); // Se manejará manualmente

            // Pedidos para el negocio
            CreateMap<Usuario, ClienteDto>()
                .ForMember(dest => dest.NombreCompleto, opt => opt.MapFrom(src => $"{src.Nombre} {src.Apellido}"));

            CreateMap<PedidoItem, PedidoItemNegocioDto>()
                .ForMember(dest => dest.NombreProducto, opt => opt.MapFrom(src => src.Producto.Nombre));

            CreateMap<PedidoNegocio, PedidoNegocioDto>()
                .ForMember(dest => dest.PedidoNegocioId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.PedidoId, opt => opt.MapFrom(src => src.Pedido.Id))
                .ForMember(dest => dest.FechaPedido, opt => opt.MapFrom(src => src.Pedido.FechaPedido))
                .ForMember(dest => dest.Cliente, opt => opt.MapFrom(src => src.Pedido.Usuario))
                .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => src.Estado.ToString()))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.PedidoItems));

            // Pedidos para el cliente
            CreateMap<Pedido, PedidoHistorialDto>()
                .ForMember(dest => dest.PedidoId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.EstadoGeneral, opt => opt.MapFrom(src => src.EstadoGeneral.ToString()))
                .ForMember(dest => dest.CantidadNegocios, opt => opt.MapFrom(src => src.PedidoNegocios.Count()))
                .ForMember(dest => dest.CantidadItems, opt => opt.MapFrom(src => src.PedidoNegocios.SelectMany(pn => pn.PedidoItems).Count()));

            CreateMap<Pedido, PedidoDetalleDto>()
                .ForMember(dest => dest.PedidoId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.EstadoGeneral, opt => opt.MapFrom(src => src.EstadoGeneral.ToString()))
                .ForMember(dest => dest.MetodoPago, opt => opt.MapFrom(src => src.MetodoPago.ToString()))
                .ForMember(dest => dest.PaquetesPorNegocio, opt => opt.MapFrom(src => src.PedidoNegocios));

            CreateMap<PedidoNegocio, PedidoNegocioDetalleDto>()
                .ForMember(dest => dest.NombreNegocio, opt => opt.MapFrom(src => src.Negocio.Nombre))
                .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => src.Estado.ToString()))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.PedidoItems));

            CreateMap<PedidoItem, PedidoItemDetalleDto>()
                .ForMember(dest => dest.NombreProducto, opt => opt.MapFrom(src => src.Producto.Nombre))
                .ForMember(dest => dest.ImagenUrl, opt => opt.MapFrom(src => src.Producto.ImagenUrl));

            CreateMap<Usuario, UsuarioAdminDto>()
                .ForMember(dest => dest.Roles, opt => opt.MapFrom(src => src.UsuarioRoles.Select(ur => ur.Rol.Nombre).ToList()));

            // Reseñas
            CreateMap<ResenaCreateDto, Resena>();
            CreateMap<Resena, ResenaDto>()
                .ForMember(dest => dest.NombreUsuario, opt => opt.MapFrom(src => src.Usuario.Nombre));

            // Métodos de Pago
            CreateMap<MetodoPagoCreateDto, MetodoPago>();
            CreateMap<MetodoPago, MetodoPagoDto>()
                .ForMember(dest => dest.NumeroTarjetaEnmascarado, opt => opt.MapFrom(src => MaskCardNumber(src.NumeroTarjeta)))
                .ForMember(dest => dest.TipoTarjeta, opt => opt.MapFrom(src => GetCardType(src.NumeroTarjeta)));
        }

        private static string MaskCardNumber(string cardNumber)
        {
            if (string.IsNullOrEmpty(cardNumber) || cardNumber.Length <= 4)
                return cardNumber;
            
            var lastFour = cardNumber.Substring(cardNumber.Length - 4);
            return $"**** **** **** {lastFour}";
        }

        private static string GetCardType(string cardNumber)
        {
            if (string.IsNullOrEmpty(cardNumber)) return "Desconocido";

            // Lógica simple para detectar tipo de tarjeta
            if (cardNumber.StartsWith("4")) return "Visa";
            if (cardNumber.StartsWith("5")) return "MasterCard";
            if (cardNumber.StartsWith("3")) return "American Express";
            // Añadir más reglas si es necesario

            return "Otro";
        }
    }
}
