import { useEffect, useState } from "react";
import { apiFetch } from "../config/api";
import type { Acuerdo, Residente, Reunion } from "../types/models";

export function AcuerdosSection({ onDataChanged }: { onDataChanged?: () => void }) {
    const [acuerdos, setAcuerdos] = useState<Acuerdo[]>([]);
    const [reuniones, setReuniones] = useState<Reunion[]>([]);
    const [residentes, setResidentes] = useState<Residente[]>([]);
    const [filtroEstado, setFiltroEstado] = useState("");
    const [mensaje, setMensaje] = useState<{ texto: string; error: boolean } | null>(null);

    const [form, setForm] = useState({
        reunionId: "",
        residenteResponsableId: "",
        titulo: "",
        descripcion: "",
        fechaLimite: "",
        estadoSeguimiento: "Pendiente",
    });

    const cargarTodo = async () => {
        const [resAcu, resReu, resRes] = await Promise.all([
            apiFetch<Acuerdo[]>("/Acuerdo"),
            apiFetch<Reunion[]>("/Reunion"),
            apiFetch<Residente[]>("/Residente"),
        ]);

        if (resAcu.success && Array.isArray(resAcu.data)) setAcuerdos(resAcu.data);
        if (resReu.success && Array.isArray(resReu.data)) setReuniones(resReu.data);
        if (resRes.success && Array.isArray(resRes.data)) setResidentes(resRes.data);
    };

    useEffect(() => {
        cargarTodo();
    }, []);

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setMensaje(null);

        const payload = {
            reunionId: Number(form.reunionId),
            residenteResponsableId: form.residenteResponsableId
                ? Number(form.residenteResponsableId)
                : null,
            titulo: form.titulo,
            descripcion: form.descripcion,
            fechaLimite: form.fechaLimite,
            estadoSeguimiento: form.estadoSeguimiento,
        };

        const res = await apiFetch<Acuerdo>("/Acuerdo", {
            method: "POST",
            body: JSON.stringify(payload),
        });

        setMensaje({
            texto: res.success ? "Acuerdo registrado correctamente." : res.message,
            error: !res.success,
        });

        if (res.success) {
            setForm({
                reunionId: "",
                residenteResponsableId: "",
                titulo: "",
                descripcion: "",
                fechaLimite: "",
                estadoSeguimiento: "Pendiente",
            });
            await cargarTodo();
            onDataChanged?.();
        }
    };

    const cambiarEstado = async (acuerdo: Acuerdo, nuevoEstado: string) => {
        const res = await apiFetch<Acuerdo>(`/Acuerdo/${acuerdo.id}`, {
            method: "PUT",
            body: JSON.stringify({ ...acuerdo, estadoSeguimiento: nuevoEstado }),
        });
        if (res.success) {
            await cargarTodo();
            onDataChanged?.();
        }
    };

    const eliminar = async (id: number) => {
        if (!confirm("¿Eliminar este acuerdo?")) return;
        const res = await apiFetch<void>(`/Acuerdo/${id}`, { method: "DELETE" });
        if (res.success) {
            await cargarTodo();
            onDataChanged?.();
        }
    };

    const nombreReunion = (id: number) =>
        reuniones.find((r) => r.id === id)?.titulo || `Reunión #${id}`;
    const nombreResponsable = (id: number | null) => {
        if (!id) return "Sin asignar";
        return residentes.find((r) => r.id === id)?.nombreCompleto || `Residente #${id}`;
    };

    const filtrados = filtroEstado
        ? acuerdos.filter((a) => a.estadoSeguimiento === filtroEstado)
        : acuerdos;

    const badgeClase = (estado: string) => {
        switch (estado) {
            case "Cumplido":
                return "badge-success";
            case "En Proceso":
                return "badge-info";
            case "Vencido":
                return "badge-danger";
            default:
                return "badge-warning";
        }
    };

    return (
        <div className="section-grid">
            <div className="card">
                <div className="card-header">
                    <h2>Registrar Nuevo Acuerdo / Compromiso</h2>
                </div>

                {mensaje && (
                    <div className={`alert ${mensaje.error ? "alert-error" : "alert-success"}`}>
                        {mensaje.texto}
                    </div>
                )}

                <form onSubmit={handleSubmit} className="form-grid">
                    <div className="form-group">
                        <label>Reunión origen *</label>
                        <select
                            required
                            value={form.reunionId}
                            onChange={(e) => setForm({ ...form, reunionId: e.target.value })}
                        >
                            <option value="">-- Selecciona la reunión --</option>
                            {reuniones.map((r) => (
                                <option key={r.id} value={r.id}>
                                    {r.titulo}
                                </option>
                            ))}
                        </select>
                    </div>

                    <div className="form-group">
                        <label>Residente responsable</label>
                        <select
                            value={form.residenteResponsableId}
                            onChange={(e) => setForm({ ...form, residenteResponsableId: e.target.value })}
                        >
                            <option value="">-- Sin asignar / Junta Directiva --</option>
                            {residentes.map((r) => (
                                <option key={r.id} value={r.id}>
                                    {r.nombreCompleto} ({r.unidadVivienda})
                                </option>
                            ))}
                        </select>
                    </div>

                    <div className="form-group">
                        <label>Título del acuerdo *</label>
                        <input
                            required
                            placeholder="Ej. Reparación de luminarias del parqueo"
                            value={form.titulo}
                            onChange={(e) => setForm({ ...form, titulo: e.target.value })}
                        />
                    </div>

                    <div className="form-group">
                        <label>Fecha límite *</label>
                        <input
                            type="date"
                            required
                            value={form.fechaLimite}
                            onChange={(e) => setForm({ ...form, fechaLimite: e.target.value })}
                        />
                    </div>

                    <div className="form-group full-width">
                        <label>Detalle del compromiso *</label>
                        <textarea
                            rows={2}
                            required
                            placeholder="Descripción de acciones a ejecutar y presupuesto aprobado..."
                            value={form.descripcion}
                            onChange={(e) => setForm({ ...form, descripcion: e.target.value })}
                        />
                    </div>

                    <div className="form-actions">
                        <button type="submit" className="btn-primary">
                            Guardar Acuerdo
                        </button>
                    </div>
                </form>
            </div>

            <div className="card">
                <div className="card-header toolbar">
                    <h2>Seguimiento de Acuerdos ({filtrados.length})</h2>
                    <select
                        className="filter-select"
                        value={filtroEstado}
                        onChange={(e) => setFiltroEstado(e.target.value)}
                    >
                        <option value="">Todos los estados</option>
                        <option value="Pendiente">Pendiente</option>
                        <option value="En Proceso">En Proceso</option>
                        <option value="Cumplido">Cumplido</option>
                        <option value="Vencido">Vencido</option>
                    </select>
                </div>

                {filtrados.length === 0 ? (
                    <p className="empty-state">No hay acuerdos registrados.</p>
                ) : (
                    <div className="table-responsive">
                        <table>
                            <thead>
                                <tr>
                                    <th>Acuerdo</th>
                                    <th>Reunión</th>
                                    <th>Responsable</th>
                                    <th>Fecha Límite</th>
                                    <th>Estado</th>
                                    <th>Acciones</th>
                                </tr>
                            </thead>
                            <tbody>
                                {filtrados.map((a) => (
                                    <tr key={a.id}>
                                        <td>
                                            <strong>{a.titulo}</strong>
                                            <div className="muted small-text">{a.descripcion}</div>
                                        </td>
                                        <td>{nombreReunion(a.reunionId)}</td>
                                        <td>{nombreResponsable(a.residenteResponsableId)}</td>
                                        <td>{new Date(a.fechaLimite).toLocaleDateString()}</td>
                                        <td>
                                            <span className={`badge ${badgeClase(a.estadoSeguimiento)}`}>
                                                {a.estadoSeguimiento}
                                            </span>
                                        </td>
                                        <td className="actions-cell">
                                            <select
                                                className="inline-select"
                                                value={a.estadoSeguimiento}
                                                onChange={(e) => cambiarEstado(a, e.target.value)}
                                            >
                                                <option value="Pendiente">Pendiente</option>
                                                <option value="En Proceso">En Proceso</option>
                                                <option value="Cumplido">Cumplido</option>
                                                <option value="Vencido">Vencido</option>
                                            </select>
                                            <button className="btn-danger btn-sm" onClick={() => eliminar(a.id)}>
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