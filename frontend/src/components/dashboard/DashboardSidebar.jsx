
/**
 * Renderiza un menú lateral configurable para los dashboards.
 * La navegación y el control de la pestaña activa pertenecen al consumidor.
 */
function DashboardSidebar({ title, items = [], footer = null }) {
    return (
        <aside className="dashboard-sidebar">
            <h2 className="dashboard-sidebar__title">
                {title}
            </h2>

            <nav aria-label={title}>
                <ul className="dashboard-sidebar__list">
                    {items.map((item) => (
                        <li key={item.id}>
                            <button
                                type="button"
                                className={`dashboard-sidebar__item ${item.active ? "is-active" : ""
                                    }`}
                                onClick={item.onClick}
                                aria-pressed={Boolean(item.active)}
                            >
                                {item.label}
                            </button>
                        </li>
                    ))}
                </ul>
            </nav>

            {footer && (
                <div className="dashboard-sidebar__footer">
                    {footer}
                </div>
            )}
        </aside>
    );
}

export default DashboardSidebar;
