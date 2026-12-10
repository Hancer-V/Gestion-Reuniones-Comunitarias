import { useEffect, useState } from "react";
import "./App.css";
import { apiFetch } from "./config/api";
import type { Acuerdo, Asistencia, Residente, Reunion } from "./types/models";
import { ResidentesSection } from "./components/ResidentesSection";
import { ReunionesSection } from "./components/ReunionesSection";
import { AsistenciasSection } from "./components/AsistenciasSection";
import { AcuerdosSection } from "./components/AcuerdosSection";

type Tab = "residentes" | "reuniones" | "asistencias" | "acuerdos";

export function App() {
    const [tab, setTab] = useState<Tab>("residentes");
    const [apiOnline, setApiOnline] = useState<boolean | null>(null);
    const [stats, setStats] = useState({
        residentesActivos: 0,
        totalResidentes: 0,
        reunionesProgramadas: 0,
        totalReuniones: 0,
        acuerdosPendientes: 0,
        totalAcuerdos: 0,
        asistenciasConfirmadas: 0,
    });

    const cargarResumen = async () => {
        const [resR, resM, resA, resS] = await Promise.all([
            apiFetch<Residente[]>("/Residente"),
            apiFetch<Reunion[]>("/Reunion"),
            apiFetch<Acuerdo[]>("/Acuerdo"),
            apiFetch<Asistencia[]>("/Asistencia"),
        ]);

        setApiOnline(resR.success || resM.success);

        const listaR = Array.isArray(resR.data) ? resR.data : [];
        const listaM = Array.isArray(resM.data) ? resM.data : [];
        const listaA = Array.isArray(resA.data) ? resA.data : [];
        const listaS = Array.isArray(resS.data) ? resS.data : [];

        setStats({
            residentesActivos: listaR.filter((x) => x.activo).length,
            totalResidentes: listaR.length,
            reunionesProgramadas: listaM.filter((x) => x.estado === "Programada").length,
            totalReuniones: listaM.length,
            acuerdosPendientes: listaA.filter((x) => x.estadoSeguimiento !== "Cumplido").length,
            totalAcuerdos: listaA.length,
            asistenciasConfirmadas: listaS.filter((x) => x.asistio).length,
        });
    };

    useEffect(() => {
        cargarResumen();
    }, []);

    return (
        <div className="app-shell">
            <header className="topbar">
                <div className="topbar-inner">
                    <div>
                        <span className="eyebrow">JUNTA DE VECINOS • PANEL ADMINISTRATIVO</span>
                        <h1>Gestión de Reuniones Comunitarias</h1>
                    </div>
                    <div className="status-pill">
                        <span className={`dot ${apiOnline ? "dot-online" : "dot-offline"}`} />
                        {apiOnline === null
                            ? "Verificando API..."
                            : apiOnline
                                ? "Conectado a SQL Server"
                                : "API Desconectada"}
                    </div>
                </div>
            </header>

            <main className="main-container">
                <section className="kpi-grid">
                    <div className="kpi-card">
                        <span className="kpi-label">Residentes Activos</span>
                        <strong className="kpi-value">
                            {stats.residentesActivos} <small>/ {stats.totalResidentes}</small>
                        </strong>
                    </div>
                    <div className="kpi-card">
                        <span className="kpi-label">Reuniones Programadas</span>
                        <strong className="kpi-value">
                            {stats.reunionesProgramadas} <small>/ {stats.totalReuniones}</small>
                        </strong>
                    </div>
                    <div className="kpi-card">
                        <span className="kpi-label">Acuerdos por Cumplir</span>
                        <strong className="kpi-value">
                            {stats.acuerdosPendientes} <small>/ {stats.totalAcuerdos}</small>
                        </strong>
                    </div>
                    <div className="kpi-card">
                        <span className="kpi-label">Asistencias Registradas</span>
                        <strong className="kpi-value">{stats.asistenciasConfirmadas}</strong>
                    </div>
                </section>

                <nav className="tabs-nav">
                    <button
                        className={`tab-btn ${tab === "residentes" ? "active" : ""}`}
                        onClick={() => setTab("residentes")}
                    >
                        Residentes ({stats.totalResidentes})
                    </button>
                    <button
                        className={`tab-btn ${tab === "reuniones" ? "active" : ""}`}
                        onClick={() => setTab("reuniones")}
                    >
                        Reuniones ({stats.totalReuniones})
                    </button>
                    <button
                        className={`tab-btn ${tab === "asistencias" ? "active" : ""}`}
                        onClick={() => setTab("asistencias")}
                    >
                        Asistencias
                    </button>
                    <button
                        className={`tab-btn ${tab === "acuerdos" ? "active" : ""}`}
                        onClick={() => setTab("acuerdos")}
                    >
                        Acuerdos ({stats.totalAcuerdos})
                    </button>
                </nav>

                {tab === "residentes" && <ResidentesSection onDataChanged={cargarResumen} />}
                {tab === "reuniones" && <ReunionesSection onDataChanged={cargarResumen} />}
                {tab === "asistencias" && <AsistenciasSection onDataChanged={cargarResumen} />}
                {tab === "acuerdos" && <AcuerdosSection onDataChanged={cargarResumen} />}
            </main>
        </div>
    );
}

export default App;