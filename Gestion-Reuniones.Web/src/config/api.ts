export const API_BASE_URL = import.meta.env.VITE_API_URL || "http://localhost:5000/api";

export interface ServiceResult<T> {
    success: boolean;
    message: string;
    data: T;
}

export async function apiFetch<T>(
    endpoint: string,
    options?: RequestInit
): Promise<ServiceResult<T>> {
    try {
        const res = await fetch(`${API_BASE_URL}${endpoint}`, {
            headers: {
                "Content-Type": "application/json",
                ...(options?.headers || {}),
            },
            ...options,
        });

        if (!res.ok) {
            let errorMsg = `Error HTTP ${res.status}`;
            try {
                const errJson = await res.json();
                errorMsg = errJson.message || errJson.title || errorMsg;
            } catch {
                // Ignorar si no hay cuerpo JSON
            }
            return { success: false, message: errorMsg, data: null as unknown as T };
        }

        if (res.status === 204) {
            return { success: true, message: "Operación completada.", data: null as unknown as T };
        }

        const json = await res.json();
        // Soporta tanto respuestas envueltas en ServiceResult como listas directas
        if (typeof json === "object" && json !== null && "success" in json) {
            return json as ServiceResult<T>;
        }
        return { success: true, message: "OK", data: json as T };
    } catch {
        return {
            success: false,
            message: "No se pudo conectar con la API (verifica que Gestion-Reuniones.API esté corriendo en el puerto 5000).",
            data: null as unknown as T,
        };
    }
}