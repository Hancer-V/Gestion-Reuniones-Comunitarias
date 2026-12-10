import { useEffect, useState } from "react";
import { apiFetch } from "../config/api";
import type { Residente } from "../types/models";

export function ResidentesSection({ onDataChanged }: { onDataChanged?: () => void }) {
    const [residentes, setResidentes] = useState<Residente[]>([]);
    const [busqueda, setBusqueda] = useState("");
    const [soloActivos, setSoloActivos] = useState(false);
    const [cargando, setCargando] = useState(false);
    const [editandoId, setEditandoId] = useState<number | null>(null);
    const [mensaje, setMensaje] = useState<{ texto: string; error: boolean } | null>(null);

    const [form, setForm] = useState({
        nombreCompleto: "",
        documentoIdentidad: "",
        telefono: "",
        correo: "",
        unidadVivienda: "",
        activo: true,
    });

    const cargar = async () => {
        setCargando(true);
        const res = await apiFetch<Residente[]>("/Residente");
        if (res.success && Array.isArray(res.data)) {
            setResidentes(res.data);
        } else if (!res.success) {
            setMensaje({ texto: res.message, error: true });
        }
        setCargando(false);
    };

    useEffect(() => {
        cargar();
    }, []);

    const limpiarForm = () => {
        setEditandoId(null);
        setForm({
            nombreCompleto: "",
            documentoIdentidad: "",
            telefono: "",
            correo: "",
            unidadVivienda: "",
            activo: true,
        });
    };

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setMensaje(null);

        const endpoint = editandoId ? `/Residente/${editandoId}` : "/Residente";
        const method = editandoId ? "PUT" : "POST";
        const payload = editandoId ? { id: editandoId, ...form } : form;

        const res = await apiFetch<Residente>(endpoint, {
            method,
            body: JSON.stringify(payload),
        });

        setMensaje({
            texto: res.success
                ? editandoId
                    ? "Residente actualizado correctamente."
                    : "Residente registrado correctamente."
                : res.message,
            error: !res.success,
        });

        if (res.success) {
            limpiarForm();
            await cargar();
            onDataChanged?.();
        }
    };

    const iniciarEdicion = (r: Residente) => {
        setEditandoId(r.id);
        setForm({
            nombreCompleto: r.nombreCompleto,
            documentoIdentidad: r.documentoIdentidad,
            telefono: r.telefono,
            correo: r.correo,
            unidadVivienda: r.unidadVivienda,
            activo: r.activo,
        });
        window.scrollTo({ top: 0, behavior: "smooth" });
    };

    const eliminar = async (id: number) => {
        if (!confirm("¿Seguro que deseas eliminar este residente?")) return;
        const res = await apiFetch<void>(`/Residente/${id}`, { method: "DELETE" });
        setMensaje({
            texto: res.success ? "Residente eliminado." : res.message,
            error: !res.success,
        });
        if (res.success) {
            await cargar();
            onDataChanged?.();
        }
    };

    const filtrados = residentes.filter((r) => {
        if (soloActivos && !r.activo) return false;
        const q = busqueda.toLowerCase();
        return (
            r.nombreCompleto.toLowerCase().includes(q) ||
            r.unidadVivienda.toLowerCase().includes(q) ||
            r.documentoIdentidad.toLowerCase().includes(q) ||
            r.correo.toLowerCase().includes(q)
        );
    });

    return (
        <div className="section-grid">
            <div className="card">
                <div className="card-header">
                    <h2>{editandoId ? `Editar Residente #${editandoId}` : "Registrar Nuevo Residente"}</h2>
                    {editandoId && (
                        <button type="button" className="btn-secondary btn-sm" onClick={limpiarForm}>
                            Cancelar edición
                        </button>
                    )}
                </div>

                {mensaje && (
                    <div className={`alert ${mensaje.error ? "alert-error" : "alert-success"}`}>
                        {mensaje.texto}
                    </div>
                )}

                <form onSubmit={handleSubmit} className="form-grid">
                    <div className="form-group">
                        <label>Nombre completo *</label>
                        <input
                            required
                            placeholder="Ej. Carlos Mendoza"
                            value={form.nombreCompleto}
                            onChange={(e) => setForm({ ...form, nombreCompleto: e.target.value })}
                        />
                    </div>
                    <div className="form-group">
                        <label>Documento de identidad *</label>
                        <input
                            required
                            placeholder="Ej. 001-1234567-8"
                            value={form.documentoIdentidad}
                            onChange={(e) => setForm({ ...form, documentoIdentidad: e.target.value })}
                        />
                    </div>
                    <div className="form-group">
                        <label>Unidad / Vivienda *</label>
                        <input
                            required
                            placeholder="Ej. Torre B - Apto 302"
                            value={form.unidadVivienda}
                            onChange={(e) => setForm({ ...form, unidadVivienda: e.target.value })}
                        />
                    </div>
                    <div className="form-group">
                        <label>Teléfono</label>
                        <input
                            placeholder="Ej. 809-555-0101"
                            value={form.telefono}
                            onChange={(e) => setForm({ ...form, telefono: e.target.value })}
                        />
                    </div>
                    <div className="form-group">
                        <label>Correo electrónico *</label>
                        <input
                            type="email"
                            required
                            placeholder="vecino@correo.com"
                            value={form.correo}
                            onChange={(e) => setForm({ ...form, correo: e.target.value })}
                        />
                    </div>
                    <div className="form-group checkbox-group">
                        <label>
                            <input
                                type="checkbox"
                                checked={form.activo}
                                onChange={(e) => setForm({ ...form, activo: e.target.checked })}
                            />
                            Residente activo en la comunidad
                        </label>
                    </div>
                    <div className="form-actions">
                        <button type="submit" className="btn-primary">
                            {editandoId ? "Guardar Cambios" : "Registrar Residente"}
                        </button>
                    </div>
                </form>
            </div>

            <div className="card">
                <div className="card-header toolbar">
                    <h2>Padrón de Residentes ({filtrados.length})</h2>
                    <div className="toolbar-controls">
                        <input
                            className="search-input"
                            placeholder="Buscar por nombre, unidad o cédula..."
                            value={busqueda}
                            onChange={(e) => setBusqueda(e.target.value)}
                        />
                        <label className="inline-check">
                            <input
                                type="checkbox"
                                checked={soloActivos}
                                onChange={(e) => setSoloActivos(e.target.checked)}
                            />
                            Solo activos
                        </label>
                    </div>
                </div>

                {cargando ? (
                    <p className="empty-state">Cargando residentes...</p>
                ) : filtrados.length === 0 ? (
                    <p className="empty-state">No hay residentes registrados con ese criterio.</p>
                ) : (
                    <div className="table-responsive">
                        <table>
                            <thead>
                                <tr>
                                    <th>Nombre</th>
                                    <th>Vivienda</th>
                                    <th>Documento</th>
                                    <th>Contacto</th>
                                    <th>Estado</th>
                                    <th>Acciones</th>
                                </tr>
                            </thead>
                            <tbody>
                                {filtrados.map((r) => (
                                    <tr key={r.id}>
                                        <td>
                                            <strong>{r.nombreCompleto}</strong>
                                        </td>
                                        <td>{r.unidadVivienda}</td>
                                        <td>{r.documentoIdentidad}</td>
                                        <td>
                                            <div>{r.correo}</div>
                                            <small className="muted">{r.telefono}</small>
                                        </td>
                                        <td>
                                            <span className={`badge ${r.activo ? "badge-success" : "badge-neutral"}`}>
                                                {r.activo ? "Activo" : "Inactivo"}
                                            </span>
                                        </td>
                                        <td className="actions-cell">
                                            <button className="btn-secondary btn-sm" onClick={() => iniciarEdicion(r)}>
                                                Editar
                                            </button>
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