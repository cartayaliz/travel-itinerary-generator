import { useState } from "react";
import ReportsSidebar from "../../components/reports/ReportsSidebar";
import RF01 from "../../components/reports/RF01";
import RF02 from "../../components/reports/RF02";
import RF03 from "../../components/reports/RF03";
import RF04 from "../../components/reports/RF04";
import RF05 from "../../components/reports/RF05";
import RF06 from "../../components/reports/RF06";
import "../../components/reports/Reports.css";

function Reports() {
  // Por defecto, mostramos el RF-01
  const [activeTab, setActiveTab] = useState("RF01");

  return (
    <div className="app-layout">
      {/* Menú lateral */}
      <ReportsSidebar activeTab={activeTab} onTabChange={setActiveTab} />

      {/* Contenido principal */}
      <main className="main-content">
        <header className="main-header">
          <h1>Reports & Analytics</h1>
          <p>System generated reports</p>
        </header>

        <div className="reports-content">
          {activeTab === "RF01" && <RF01 />}
          {activeTab === "RF02" && <RF02 />}
          {activeTab === "RF03" && <RF03 />}
          {activeTab === "RF04" && <RF04 />}
          {activeTab === "RF05" && <RF05 />}
          {activeTab === "RF06" && <RF06 />}
        </div>
      </main>
    </div>
  );
}

export default Reports;