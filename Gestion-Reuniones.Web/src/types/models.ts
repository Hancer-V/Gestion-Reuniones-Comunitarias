export interface Residente {
	id: number;
	nombreCompleto: string;
	documentoIdentidad: string;
	telefono: string;
	correo: string;
	unidadVivienda: string;
	activo: boolean;
}

export interface Reunion {
	id: number;
	titulo: string;
	descripcion: string;
	fechaHora: string;
	lugar: string;
	estado: string;
}

export interface Acuerdo {
	id: number;
	reunionId: number;
	residenteResponsableId: number | null;
	titulo: string;
	descripcion: string;
	fechaLimite: string;
	estadoSeguimiento: string;
}

export interface Asistencia {
	id: number;
	reunionId: number;
	residenteId: number;
	asistio: boolean;
	horaLlegada: string | null;
	observaciones: string;
}