
import "../../styles/DashboardLayout.css";

/**
 * Proporciona la estructura visual compartida por los dashboards.
 * Recibe el menú lateral y el contenido específico de cada panel.
 */
function DashboardLayout({ sidebar, children }) {
    return (
        <div className="dashboard-layout">
            {sidebar}

            <main className="dashboard-main">
                {children}
            </main>
        </div>
    );
}

export default DashboardLayout;
