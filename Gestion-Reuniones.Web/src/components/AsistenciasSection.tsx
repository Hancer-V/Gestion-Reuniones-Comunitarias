import { useEffect, useState } from "react";
import { apiFetch } from "../config/api";
import type { Asistencia, Residente, Reunion } from "../types/models";

export function AsistenciasSection({ onDataChanged }: { onDataChanged?: () => void }) {
    const [asistencias, setAsistencias] = useState<Asistencia[]>([]);
    const [reuniones, setReuniones] = useState<Reunion[]>([]);
    const [residentes, setResidentes] = useState<Residente[]>([]);
    const [filtroReunion, setFiltroReunion] = useState<string>("");
    const [mensaje, setMensaje] = useState<{ texto: string; error: boolean } | null>(null);

    const [form, setForm] = useState({
        reunionId: "",
        residenteId: "",
        asistio: true,
        horaLlegada: "",
        observaciones: "",
    });

    const cargarTodo = async () => {
        const [resAsis, resReu, resRes] = await Promise.all([
            apiFetch<Asistencia[]>("/Asistencia"),
            apiFetch<Reunion[]>("/Reunion"),
            apiFetch<Residente[]>("/Residente"),
        ]);

        if (resAsis.success && Array.isArray(resAsis.data)) setAsistencias(resAsis.data);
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
            residenteId: Number(form.residenteId),
            asistio: form.asistio,
            horaLlegada: form.asistio && form.horaLlegada ? form.horaLlegada : null,
            observaciones: form.observaciones,
        };

        const res = await apiFetch<Asistencia>("/Asistencia", {
            method: "POST",
            body: JSON.stringify(payload),
        });

        setMensaje({
            texto: res.success ? "Asistencia registrada." : res.message,
            error: !res.success,
        });

        if (res.success) {
            setForm({ ...form, residenteId: "", observaciones: "" });
            await cargarTodo();
            onDataChanged?.();
        }
    };

    const eliminar = async (id: number) => {
        const res = await apiFetch<void>(`/Asistencia/${id}`, { method: "DELETE" });
        if (res.success) {
            await cargarTodo();
            onDataChanged?.();
        }
    };

    const nombreReunion = (id: number) =>
        reuniones.find((r) => r.id === id)?.titulo || `Reunión #${id}`;
    const nombreResidente = (id: number) => {
        const r = residentes.find((x) => x.id === id);
        return r ? `${r.nombreCompleto} (${r.unidadVivienda})` : `Residente #${id}`;
    };

    const filtradas = filtroReunion
        ? asistencias.filter((a) => a.reunionId === Number(filtroReunion))
        : asistencias;

    return (
        <div className="section-grid">
            <div className="card">
                <div className="card-header">
                    <h2>Registrar Control de Asistencia</h2>
                </div>

                {mensaje && (
                    <div className={`alert ${mensaje.error ? "alert-error" : "alert-success"}`}>
                        {mensaje.texto}
                    </div>
                )}

                <form onSubmit={handleSubmit} className="form-grid">
                    <div className="form-group">
                        <label>Reunión *</label>
                        <select
                            required
                            value={form.reunionId}
                            onChange={(e) => setForm({ ...form, reunionId: e.target.value })}
                        >
                            <option value="">-- Selecciona una reunión --</option>
                            {reuniones.map((r) => (
                                <option key={r.id} value={r.id}>
                                    {r.titulo} ({new Date(r.fechaHora).toLocaleDateString()})
                                </option>
                            ))}
                        </select>
                    </div>

                    <div className="form-group">
                        <label>Residente *</label>
                        <select
                            required
                            value={form.residenteId}
                            onChange={(e) => setForm({ ...form, residenteId: e.target.value })}
                        >
                            <option value="">-- Selecciona un residente --</option>
                            {residentes.map((r) => (
                                <option key={r.id} value={r.id}>
                                    {r.nombreCompleto} — {r.unidadVivienda}
                                </option>
                            ))}
                        </select>
                    </div>

                    <div className="form-group checkbox-group">
                        <label>
                            <input
                                type="checkbox"
                                checked={form.asistio}
                                onChange={(e) => setForm({ ...form, asistio: e.target.checked })}
                            />
                            Presente en la reunión
                        </label>
                    </div>

                    {form.asistio && (
                        <div className="form-group">
                            <label>Hora de llegada</label>
                            <input
                                type="datetime-local"
                                value={form.horaLlegada}
                                onChange={(e) => setForm({ ...form, horaLlegada: e.target.value })}
                            />
                        </div>
                    )}

                    <div className="form-group full-width">
                        <label>Observaciones</label>
                        <input
                            placeholder="Ej. Puntual, representado por poder, excusa médica..."
                            value={form.observaciones}
                            onChange={(e) => setForm({ ...form, observaciones: e.target.value })}
                        />
                    </div>

                    <div className="form-actions">
                        <button type="submit" className="btn-primary">
                            Guardar Asistencia
                        </button>
                    </div>
                </form>
            </div>

            <div className="card">
                <div className="card-header toolbar">
                    <h2>Registro de Quórum ({filtradas.length})</h2>
                    <select
                        className="filter-select"
                        value={filtroReunion}
                        onChange={(e) => setFiltroReunion(e.target.value)}
                    >
                        <option value="">Todas las reuniones</option>
                        {reuniones.map((r) => (
                            <option key={r.id} value={r.id}>
                                {r.titulo}
                            </option>
                        ))}
                    </select>
                </div>

                {filtradas.length === 0 ? (
                    <p className="empty-state">No hay registros de asistencia todavía.</p>
                ) : (
                    <div className="table-responsive">
                        <table>
                            <thead>
                                <tr>
                                    <th>Reunión</th>
                                    <th>Residente</th>
                                    <th>Estado</th>
                                    <th>Hora Llegada</th>
                                    <th>Observaciones</th>
                                    <th>Acciones</th>
                                </tr>
                            </thead>
                            <tbody>
                                {filtradas.map((a) => (
                                    <tr key={a.id}>
                                        <td>{nombreReunion(a.reunionId)}</td>
                                        <td>
                                            <strong>{nombreResidente(a.residenteId)}</strong>
                                        </td>
                                        <td>
                                            <span className={`badge ${a.asistio ? "badge-success" : "badge-danger"}`}>
                                                {a.asistio ? "Asistió" : "Ausente"}
                                            </span>
                                        </td>
                                        <td>{a.horaLlegada ? new Date(a.horaLlegada).toLocaleTimeString() : "—"}</td>
                                        <td>{a.observaciones || "—"}</td>
                                        <td>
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