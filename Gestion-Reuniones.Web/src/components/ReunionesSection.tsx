import { useEffect, useState } from "react";
import { apiFetch } from "../config/api";
import type { Reunion } from "../types/models";

export function ReunionesSection({ onDataChanged }: { onDataChanged?: () => void }) {
    const [reuniones, setReuniones] = useState<Reunion[]>([]);
    const [filtroEstado, setFiltroEstado] = useState("");
    const [cargando, setCargando] = useState(false);
    const [mensaje, setMensaje] = useState<{ texto: string; error: boolean } | null>(null);

    const [form, setForm] = useState({
        titulo: "",
        descripcion: "",
        fechaHora: "",
        lugar: "",
        estado: "Programada",
    });

    const cargar = async () => {
        setCargando(true);
        const res = await apiFetch<Reunion[]>("/Reunion");
        if (res.success && Array.isArray(res.data)) {
            setReuniones(res.data);
        } else if (!res.success) {
            setMensaje({ texto: res.message, error: true });
        }
        setCargando(false);
    };

    useEffect(() => {
        cargar();
    }, []);

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setMensaje(null);

        const res = await apiFetch<Reunion>("/Reunion", {
            method: "POST",
            body: JSON.stringify(form),
        });

        setMensaje({
            texto: res.success ? "Reunión convocada exitosamente." : res.message,
            error: !res.success,
        });

        if (res.success) {
            setForm({ titulo: "", descripcion: "", fechaHora: "", lugar: "", estado: "Programada" });
            await cargar();
            onDataChanged?.();
        }
    };

    const cambiarEstado = async (reunion: Reunion, nuevoEstado: string) => {
        const res = await apiFetch<Reunion>(`/Reunion/${reunion.id}`, {
            method: "PUT",
            body: JSON.stringify({ ...reunion, estado: nuevoEstado }),
        });
        if (res.success) {
            await cargar();
            onDataChanged?.();
        } else {
            setMensaje({ texto: res.message, error: true });
        }
    };

    const eliminar = async (id: number) => {
        if (!confirm("¿Eliminar esta reunión y sus registros asociados?")) return;
        const res = await apiFetch<void>(`/Reunion/${id}`, { method: "DELETE" });
        if (res.success) {
            await cargar();
            onDataChanged?.();
        }
    };

    const filtradas = filtroEstado
        ? reuniones.filter((r) => r.estado.toLowerCase() === filtroEstado.toLowerCase())
        : reuniones;

    const badgeClase = (estado: string) => {
        switch (estado) {
            case "Finalizada":
                return "badge-success";
            case "En Curso":
                return "badge-warning";
            case "Cancelada":
                return "badge-danger";
            default:
                return "badge-info";
        }
    };

    return (
        <div className="section-grid">
            <div className="card">
                <div className="card-header">
                    <h2>Convocar Nueva Reunión</h2>
                </div>

                {mensaje && (
                    <div className={`alert ${mensaje.error ? "alert-error" : "alert-success"}`}>
                        {mensaje.texto}
                    </div>
                )}

                <form onSubmit={handleSubmit} className="form-grid">
                    <div className="form-group">
                        <label>Título de la reunión *</label>
                        <input
                            required
                            placeholder="Ej. Asamblea Ordinaria de Condominio"
                            value={form.titulo}
                            onChange={(e) => setForm({ ...form, titulo: e.target.value })}
                        />
                    </div>
                    <div className="form-group">
                        <label>Fecha y hora *</label>
                        <input
                            type="datetime-local"
                            required
                            value={form.fechaHora}
                            onChange={(e) => setForm({ ...form, fechaHora: e.target.value })}
                        />
                    </div>
                    <div className="form-group">
                        <label>Lugar *</label>
                        <input
                            required
                            placeholder="Ej. Casa Club / Salón Comunal"
                            value={form.lugar}
                            onChange={(e) => setForm({ ...form, lugar: e.target.value })}
                        />
                    </div>
                    <div className="form-group">
                        <label>Estado inicial</label>
                        <select
                            value={form.estado}
                            onChange={(e) => setForm({ ...form, estado: e.target.value })}
                        >
                            <option value="Programada">Programada</option>
                            <option value="En Curso">En Curso</option>
                            <option value="Finalizada">Finalizada</option>
                            <option value="Cancelada">Cancelada</option>
                        </select>
                    </div>
                    <div className="form-group full-width">
                        <label>Agenda / Descripción</label>
                        <textarea
                            rows={2}
                            placeholder="Puntos a tratar durante la sesión..."
                            value={form.descripcion}
                            onChange={(e) => setForm({ ...form, descripcion: e.target.value })}
                        />
                    </div>
                    <div className="form-actions">
                        <button type="submit" className="btn-primary">
                            Crear Reunión
                        </button>
                    </div>
                </form>
            </div>

            <div className="card">
                <div className="card-header toolbar">
                    <h2>Historial y Agenda de Reuniones ({filtradas.length})</h2>
                    <select
                        className="filter-select"
                        value={filtroEstado}
                        onChange={(e) => setFiltroEstado(e.target.value)}
                    >
                        <option value="">Todos los estados</option>
                        <option value="Programada">Programada</option>
                        <option value="En Curso">En Curso</option>
                        <option value="Finalizada">Finalizada</option>
                        <option value="Cancelada">Cancelada</option>
                    </select>
                </div>

                {cargando ? (
                    <p className="empty-state">Cargando reuniones...</p>
                ) : filtradas.length === 0 ? (
                    <p className="empty-state">No hay reuniones registradas.</p>
                ) : (
                    <div className="table-responsive">
                        <table>
                            <thead>
                                <tr>
                                    <th>Reunión</th>
                                    <th>Fecha y Hora</th>
                                    <th>Lugar</th>
                                    <th>Estado</th>
                                    <th>Acciones</th>
                                </tr>
                            </thead>
                            <tbody>
                                {filtradas.map((r) => (
                                    <tr key={r.id}>
                                        <td>
                                            <strong>{r.titulo}</strong>
                                            {r.descripcion && <div className="muted small-text">{r.descripcion}</div>}
                                        </td>
                                        <td>{new Date(r.fechaHora).toLocaleString()}</td>
                                        <td>{r.lugar}</td>
                                        <td>
                                            <span className={`badge ${badgeClase(r.estado)}`}>{r.estado}</span>
                                        </td>
                                        <td className="actions-cell">
                                            <select
                                                className="inline-select"
                                                value={r.estado}
                                                onChange={(e) => cambiarEstado(r, e.target.value)}
                                            >
                                                <option value="Programada">Programada</option>
                                                <option value="En Curso">En Curso</option>
                                                <option value="Finalizada">Finalizada</option>
                                                <option value="Cancelada">Cancelada</option>
                                            </select>
                                            <button className="btn-danger btn-sm" onClick={() => eliminar(r.id)}>
                                                Eliminar
                                            </button>
                                        </td>
                                    </tr>
                                ))}
                            </tbody>
                        </table>
                    </div>
                )}
            </div>
        </div>
    );
}