export interface RegisterNegocioDto {
  nombre: string;
  descripcion: string;
  direccion: string;
  telefono: string;
  // La imagen se manejará como FormData, no aquí.
}

export type Business = {
  id: number;
  nombre: string;
  imagenPerfilUrl: string;
};

export interface Negocio {
  negocioId: number;
  usuarioId: number;
  nombre: string;
  descripcion: string;
  telefono: string;
  direccion: string;
  logoUrl: string;
  bannerUrl: string;
  fechaRegistro: string;
  estado: string; // e.g., 'pendiente', 'aprobado'
}
