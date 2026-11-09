import RF01 from "../components/reports/RF01";
import RF02 from "../components/reports/RF02";
import RF03 from "../components/reports/RF03";
import RF04 from "../components/reports/RF04";
<<<<<<< HEAD
<<<<<<< HEAD
import RF05 from "../components/reports/RF05";
import RF06 from "../components/reports/RF06";
<<<<<<< HEAD
=======
>>>>>>> aed8804 (feat: agregar RF-04 de satisfacción y esfuerzo fı́sico)
=======
import RF05 from "../components/reports/RF05";
>>>>>>> caf3906 (feat: agregar RF-05 con gráficos estadísticos)
=======
>>>>>>> d6c4cfc (feat: agregar RF-06 y refactorizar navegacion del guia)
import "./Reports.css";

{/* ejemplos temp */}
function Reports() {
  
  return (
    <div className="reports-layout">
      <header className="reports-header">
        <h1>Reports & Analytics</h1>
        <p>System generated reports</p>
      </header>

      <main className="reports-content">
        <RF01/>
        <RF02/>
        <RF03/>
        <RF04/>
<<<<<<< HEAD
<<<<<<< HEAD
        <RF05/>
        <RF06/>
<<<<<<< HEAD
=======
>>>>>>> aed8804 (feat: agregar RF-04 de satisfacción y esfuerzo fı́sico)
=======
        <RF05/>
>>>>>>> caf3906 (feat: agregar RF-05 con gráficos estadísticos)
=======
>>>>>>> d6c4cfc (feat: agregar RF-06 y refactorizar navegacion del guia)
      </main>
    </div>
  );
}

export default Reports;